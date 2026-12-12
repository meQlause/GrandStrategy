import numpy as np
import shapely
from PIL import Image, ImageDraw

from . import sources
from .config import GEO, SUPERSAMPLE

LAND_SHP = GEO / "naturalearth/ne_10m_land/ne_10m_land.shp"
LAKES_SHP = GEO / "naturalearth/ne_10m_lakes/ne_10m_lakes.shp"
RIVER_SHPS = [
    "ne_10m_rivers_lake_centerlines/ne_10m_rivers_lake_centerlines.shp",
    "ne_10m_rivers_europe/ne_10m_rivers_europe.shp",
    "ne_10m_rivers_north_america/ne_10m_rivers_north_america.shp",
]


def to_uv(camera):
    def convert(xy):
        lon = np.where(xy[:, 0] >= 180.0, 180.0 - 1e-9, xy[:, 0])
        u, v = camera.project(lon, xy[:, 1])
        return np.column_stack([u, v])

    return convert


def project_polygons(camera, geoms):
    convert = to_uv(camera)
    parts = []
    for geom in geoms:
        for poly in getattr(geom, "geoms", [geom]):
            if not poly.is_empty:
                parts.append(shapely.transform(poly, convert))
    parts.sort(key=lambda p: -p.area)
    return parts


def project_lines(camera, shapefiles):
    convert = to_uv(camera)
    lines = []
    for name in shapefiles:
        for rank, coords in sources.read_lines(GEO / "naturalearth" / name, 99):
            lines.append((rank, shapely.linestrings(convert(coords))))
    return lines


def project_countries(camera):
    from build_map_textures import split_antimeridian

    deps, iso_to_idx = sources.load_country_index()
    convert = to_uv(camera)
    out = []
    for idx, ring in sources.load_country_polygons(deps, iso_to_idx):
        for piece in split_antimeridian(ring.tolist()):
            poly = shapely.Polygon(convert(np.asarray(piece)))
            if poly.is_valid and not poly.is_empty:
                out.append((idx, poly))
    return out


class VectorSet:
    def __init__(self, land, lakes, rivers, countries):
        self.land = land
        self.lakes = lakes
        self.rivers = rivers
        self.countries = countries
        self.land_tree = shapely.STRtree(land)
        self.lake_tree = shapely.STRtree(lakes)
        self.river_tree = shapely.STRtree([ln for _, ln in rivers])
        self.country_tree = shapely.STRtree([p for _, p in countries])


def build_vector_set(camera):
    land = project_polygons(camera, sources.read_polygons(LAND_SHP))
    lakes = project_polygons(camera, sources.read_polygons(LAKES_SHP))
    rivers = project_lines(camera, RIVER_SHPS)
    return VectorSet(land, lakes, rivers, project_countries(camera))


def grid_axes(spec, factor):
    u_edge, v_edge = spec.edge_uv()
    xs = u_edge + (np.arange(spec.comp_w * factor) + 0.5) * spec.du / factor
    ys = v_edge + (np.arange(spec.comp_h * factor) + 0.5) * spec.dv / factor
    return xs, ys


def grid_box(spec):
    u_edge, v_edge = spec.edge_uv()
    return u_edge, v_edge, u_edge + spec.comp_w * spec.du, v_edge + spec.comp_h * spec.dv


def fill_polygon(mask, xs, ys, poly, value):
    x0, y0, x1, y1 = poly.bounds
    i0, i1 = np.searchsorted(xs, [x0, x1])
    j0, j1 = np.searchsorted(ys, [y0, y1])
    if i1 <= i0 or j1 <= j0:
        return
    sub_x, sub_y = np.meshgrid(xs[i0:i1], ys[j0:j1])
    shapely.prepare(poly)
    inside = shapely.contains_xy(poly, sub_x.ravel(), sub_y.ravel()).reshape(sub_x.shape)
    region = mask[j0:j1, i0:i1]
    region[inside] = value


def clipped(geoms, tree, box):
    out = []
    for i in sorted(tree.query(shapely.box(*box))):
        piece = shapely.clip_by_rect(geoms[i], *box)
        for part in getattr(piece, "geoms", [piece]):
            if part.geom_type == "Polygon" and not part.is_empty:
                out.append((i, part))
    return out


def polygon_mask(geoms, tree, spec, factor=SUPERSAMPLE):
    xs, ys = grid_axes(spec, factor)
    mask = np.zeros((len(ys), len(xs)), dtype=bool)
    for _, part in clipped(geoms, tree, grid_box(spec)):
        fill_polygon(mask, xs, ys, part, True)
    return mask


def country_ids(vectors, spec):
    xs, ys = grid_axes(spec, 1)
    ids = np.zeros((len(ys), len(xs)), dtype=np.int32)
    geoms = [p for _, p in vectors.countries]
    for i, part in clipped(geoms, vectors.country_tree, grid_box(spec)):
        fill_polygon(ids, xs, ys, part, vectors.countries[i][0])
    return ids


def line_mask(vectors, spec, max_rank, factor=SUPERSAMPLE):
    u_edge, v_edge, u_end, v_end = grid_box(spec)
    size = (spec.comp_w * factor, spec.comp_h * factor)
    img = Image.new("L", size, 0)
    draw = ImageDraw.Draw(img)
    for i in vectors.river_tree.query(shapely.box(u_edge, v_edge, u_end, v_end)):
        rank, line = vectors.rivers[i]
        if rank > max_rank:
            continue
        piece = shapely.clip_by_rect(line, u_edge, v_edge, u_end, v_end)
        for part in getattr(piece, "geoms", [piece]):
            if part.is_empty or part.geom_type != "LineString":
                continue
            xy = shapely.get_coordinates(part)
            px = (xy[:, 0] - u_edge) / (spec.du / factor)
            py = (xy[:, 1] - v_edge) / (spec.dv / factor)
            draw.line(np.column_stack([px, py]).ravel().tolist(), fill=255, width=1)
    return np.asarray(img) > 0
