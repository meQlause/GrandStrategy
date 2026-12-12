import numpy as np

from . import landcover, terrain, vectors
from .config import (
    BORDER_RANGE_PX, COAST_RANGE_PX, COAST_WIDE_PX, LAKE_RANGE_PX, MARGIN, RIVER_RANGE_PX,
    SUPERSAMPLE,
)
from .fields import encode_signed, nearest_indices, signed_distance, to_u8, unsigned_distance

RIVER_MAX_RANK = {0: 4, 1: 6, 2: 9}
ID_FILL_PX = 6.0
KEEP_MARGIN_PX = int(COAST_WIDE_PX)


class Context:
    def __init__(self, camera, vector_set, rasters):
        self.camera = camera
        self.vectors = vector_set
        self.rasters = rasters


def crop(spec, arr):
    return arr[..., MARGIN : MARGIN + spec.out_h, MARGIN : MARGIN + spec.out_w]


def has_nearby_land(spec, land_ss):
    land = land_ss.reshape(spec.comp_h, SUPERSAMPLE, spec.comp_w, SUPERSAMPLE).any(axis=(1, 3))
    lo = MARGIN - KEEP_MARGIN_PX
    return bool(land[lo : spec.comp_h - lo, lo : spec.comp_w - lo].any())


def border_field(ids):
    padded = np.pad(ids, 1)
    boundary = np.zeros(ids.shape, dtype=bool)
    other = np.zeros(ids.shape, dtype=np.int32)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        nb = padded[1 + dy : 1 + dy + ids.shape[0], 1 + dx : 1 + dx + ids.shape[1]]
        diff = (ids != nb) & (ids > 0) & (nb > 0)
        other = np.where(diff & (other == 0), nb, other)
        boundary |= diff
    if not boundary.any():
        return np.full(ids.shape, 1e4, dtype=np.float32)
    idx = nearest_indices(boundary)
    dist = np.hypot(np.arange(ids.shape[0])[:, None] - idx[0], np.arange(ids.shape[1])[None, :] - idx[1])
    near_id, near_other = ids[idx[0], idx[1]], other[idx[0], idx[1]]
    same_side = ids == near_id
    line_dist = np.maximum(np.where(same_side, dist + 0.5, dist - 0.5), 0.0)
    lo_id = np.minimum(near_id, near_other)
    sign = np.where((ids <= lo_id) | (line_dist >= BORDER_RANGE_PX), 1.0, -1.0)
    return np.where(ids > 0, sign * line_dist, 1e4).astype(np.float32)


def assign_country_ids(spec, ctx, land):
    ids = vectors.country_ids(ctx.vectors, spec)
    ids[~land] = 0
    valid = ids > 0
    if valid.any() and not valid.all():
        idx = nearest_indices(valid)
        dist = np.hypot(np.arange(ids.shape[0])[:, None] - idx[0], np.arange(ids.shape[1])[None, :] - idx[1])
        fillable = land & ~valid & (dist <= ID_FILL_PX)
        ids = np.where(fillable, ids[idx[0], idx[1]], ids)
    return ids


def compute_tile(spec, ctx):
    land_ss = vectors.polygon_mask(ctx.vectors.land, ctx.vectors.land_tree, spec)
    if not has_nearby_land(spec, land_ss):
        return None
    u, v = spec.uv_grid()
    lon, lat, _, wx, wy = ctx.camera.uv_to_lonlat(u, v)
    coast = signed_distance(land_ss, SUPERSAMPLE)
    land = coast > 0
    layers = {}
    layers.update(material_layers(spec, ctx, lon, lat))
    layers.update(height_layers(spec, ctx, lon, lat, wx, wy, coast))
    layers.update(vector_layers(spec, ctx, coast, land, lon, lat))
    return {name: crop(spec, arr) for name, arr in layers.items()}


def material_layers(spec, ctx, lon, lat):
    weights = landcover.smooth_weights(landcover.group_weights(ctx.rasters, spec, lon, lat), spec)
    packed = to_u8(np.moveaxis(weights, 0, -1))
    tint = np.moveaxis(landcover.tint_colors(ctx.rasters, spec, lon, lat), 0, -1)
    return {
        "lc0": np.moveaxis(packed[..., :4], -1, 0),
        "lc1": np.moveaxis(packed[..., 4:], -1, 0),
        "tint": np.moveaxis(np.clip(np.round(tint), 0, 255).astype(np.uint8), -1, 0),
    }


def height_layers(spec, ctx, lon, lat, wx, wy, coast):
    raw = terrain.sample_height(ctx.rasters, spec, lon, lat)
    sun, swiss, nx, ny, ao, slope = terrain.relief_layers(raw, wx, wy)
    hi, lo = terrain.encode_height(terrain.coast_consistent_height(raw, coast))
    sea = np.maximum(-coast, 0.0) / COAST_WIDE_PX
    return {
        "relief": np.stack([to_u8(sun), to_u8(swiss), to_u8(0.5 + 0.5 * nx), to_u8(0.5 + 0.5 * ny)]),
        "occl": np.stack([to_u8(ao), to_u8(slope)]),
        "hc": np.stack([hi, lo, to_u8(encode_signed(coast, COAST_RANGE_PX)), to_u8(sea)]),
    }


def vector_layers(spec, ctx, coast, land, lon, lat):
    ids = assign_country_ids(spec, ctx, land)
    urban = landcover.urban_class(ctx.rasters, spec, lon, lat)
    urban = np.where(land, urban, 0.0)
    border = border_field(ids)
    max_rank = RIVER_MAX_RANK.get(spec.level, 99)
    river = unsigned_distance(vectors.line_mask(ctx.vectors, spec, max_rank), SUPERSAMPLE)
    lake = signed_distance(vectors.polygon_mask(ctx.vectors.lakes, ctx.vectors.lake_tree, spec), SUPERSAMPLE)
    built = np.where(land, landcover.built_density(ctx.rasters, spec, lon, lat), 0.0)
    return {
        "id": np.stack([(ids & 255).astype(np.uint8), (ids >> 8).astype(np.uint8), np.round(urban).astype(np.uint8)]),
        "ink": np.stack(
            [
                to_u8(encode_signed(border, BORDER_RANGE_PX)),
                to_u8(river / RIVER_RANGE_PX),
                to_u8(encode_signed(lake, LAKE_RANGE_PX)),
                to_u8(built),
            ]
        ),
    }
