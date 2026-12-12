import json
import multiprocessing as mp
import time
from pathlib import Path

import numpy as np
from PIL import Image

from . import sources
from .config import (
    AO_RADIUS_PX, BORDER_RANGE_PX, COAST_RANGE_PX, COAST_WIDE_PX, CORE, EXAGGERATION, GROUP_NAMES,
    GUTTER, HEIGHT_OFFSET_M, HEIGHT_STEP_M, IGBP_TO_GROUPS, LAKE_RANGE_PX, RIVER_RANGE_PX, TILE,
)
from .grid import all_specs, level_tiles, make_spec
from .tile_builder import RIVER_MAX_RANK, Context, compute_tile
from .vectors import build_vector_set
from .world_camera import WorldCamera

LAYER_ORDER = ["lc0", "lc1", "tint", "relief", "occl", "hc", "id", "ink"]
_ctx = None
_out = None


def ensure_inputs(out):
    work = sources.work_dir(out)
    sources.prep_etopo(work)
    sources.prep_hybmap(work)
    sources.prep_bluemarble(work)
    sources.prep_ghsl(work)
    pkl = work / "vectors.pkl"
    if not pkl.exists():
        sources.save_pickle(pkl, build_vector_set(WorldCamera()))
    return work


def init_worker(out):
    global _ctx, _out
    work = Path(out) / "work"
    _out = Path(out)
    _ctx = Context(WorldCamera(), sources.load_pickle(work / "vectors.pkl"), sources.load_rasters(work))


def save_layer(path, arr):
    path.parent.mkdir(parents=True, exist_ok=True)
    channels = arr.shape[0]
    img = np.moveaxis(arr, 0, -1)
    if channels == 2:
        img = np.concatenate([img, np.zeros_like(img[..., :1])], axis=-1)
    mode = "RGBA" if img.shape[-1] == 4 else "RGB"
    Image.fromarray(np.ascontiguousarray(img), mode).save(path, compress_level=6)
    return path.stat().st_size


def run_tile(args):
    level, gx, gy, force = args
    spec = make_spec(level, gx, gy)
    tile_dir = _out / "tiles" / f"L{level}"
    marker = tile_dir / "hc" / f"{gx}_{gy}.png"
    if marker.exists() and not force:
        return level, gx, gy, "exists"
    layers = compute_tile(spec, _ctx)
    if layers is None:
        return level, gx, gy, "skipped"
    for name, arr in layers.items():
        save_layer(tile_dir / name / f"{gx}_{gy}.png", arr)
    return level, gx, gy, "built"


def level_meta(level):
    tiles_u, tiles_v = level_tiles(level)
    spec = make_spec(level, 0, 0)
    width_px = spec.out_w if level == 0 else tiles_u * CORE
    return {
        "level": level, "tilesU": tiles_u, "tilesV": tiles_v,
        "tilePx": spec.out_w if level == 0 else TILE, "tilePxH": spec.out_h if level == 0 else TILE,
        "gutterPx": spec.gutter, "corePx": spec.out_w if level == 0 else CORE,
        "levelWidthPx": width_px,
        "riverMaxScalerank": RIVER_MAX_RANK.get(level, 99),
    }


def manifest_entry(level, gx, gy, out):
    spec = make_spec(level, gx, gy)
    u0, v0, u1, v1 = spec.core_uv_rect()
    tile_dir = out / "tiles" / f"L{level}"
    sizes = {n: (tile_dir / n / f"{gx}_{gy}.png").stat().st_size for n in LAYER_ORDER}
    return {
        "id": spec.tile_id, "level": level, "gridU": 16, "gridV": 16, "tileU": gx, "tileV": gy,
        "centerUvX": round((u0 + u1) / 2, 6), "centerUvY": round(1.0 - (v0 + v1) / 2, 6),
        "uvMinX": round(u0, 7), "uvMaxX": round(u1, 7), "vTopDown": [round(v0, 7), round(v1, 7)],
        "uvRectUnity": [round(u0, 7), round(1.0 - v1, 7), round(u1 - u0, 7), round(v1 - v0, 7)],
        "layers": LAYER_ORDER, "bytes": sizes,
    }


def write_manifest(out, levels):
    tiles, metas = [], []
    for level in levels:
        metas.append(level_meta(level))
        for spec in all_specs(level):
            if (out / "tiles" / f"L{level}" / "hc" / f"{spec.gx}_{spec.gy}.png").exists():
                tiles.append(manifest_entry(level, spec.gx, spec.gy, out))
    manifest = {"meta": manifest_meta(), "levels": metas, "tiles": tiles}
    (out / "hd_tiles_manifest.json").write_text(json.dumps(manifest, indent=1), encoding="utf-8")
    return manifest


def manifest_meta():
    return {
        "projection": "world_z0 view (EqualEarth + blender camera), UV 0..1 of whole map plane; image row 0 = north (v top-down); uvRectUnity uses v-up",
        "layout": "tiles/L{level}/{layer}/{tileU}_{tileV}.png ; level 0 = single 4096x2048 image, no gutter; level>=1 = 512 px tiles with 2 px gutter on each side (core 508 px)",
        "layers": {
            "lc0": "RGBA weights: broadleaf_forest, needleleaf_forest, cropland, grass_savanna",
            "lc1": "RGBA weights: shrub_steppe, desert_bare, snow_ice, wetland",
            "tint": "RGB sRGB regional colour tint (Blue Marble NG, Aug 2004), land only, coast-filled",
            "relief": "RGBA: R sun hillshade, G Swiss multi-directional hillshade, B/A normal east/north (0.5+0.5*n, exaggerated)",
            "occl": "RGB: R sky-view/ambient occlusion (1=open), G slope (real slope/0.5, clamped), B unused",
            "hc": "RGBA: R/G height uint16 hi/lo, B signed coast distance, A sea distance to coast",
            "id": "RGB point-sampled: R/G country index (lo/hi, 0=none), B urban class code (GHSL SMOD)",
            "ink": "RGBA: R signed country border distance, G river distance, B signed lake distance, A built-up density",
        },
        "encodings": {
            "height": {"offsetM": HEIGHT_OFFSET_M, "stepM": HEIGHT_STEP_M, "formula": "h = (R*256+G)*stepM + offsetM"},
            "coastFine": {"rangePx": COAST_RANGE_PX, "formula": "dist_px = (B/255*2-1)*rangePx ; positive = land"},
            "coastWide": {"rangePx": COAST_WIDE_PX, "formula": "sea_dist_px = A/255*rangePx"},
            "border": {"rangePx": BORDER_RANGE_PX, "formula": "signed_px = (R/255*2-1)*rangePx; sign = side by lower country index"},
            "river": {"rangePx": RIVER_RANGE_PX, "formula": "dist_px = G/255*rangePx"},
            "lake": {"rangePx": LAKE_RANGE_PX, "formula": "signed_px = (B/255*2-1)*rangePx ; positive = inside lake"},
            "urbanClass": {"codes": {"30 urban centre": 255, "23 dense cluster": 200, "22 semi-dense": 160, "21 suburban": 120, "13 rural cluster": 80, "12 low density": 50, "11 very low": 30}},
            "exaggeration": EXAGGERATION, "aoRadiusPx": AO_RADIUS_PX,
        },
        "groups": GROUP_NAMES,
        "igbpToGroups": {str(k): {GROUP_NAMES[g]: w for g, w in v.items()} for k, v in IGBP_TO_GROUPS.items()},
    }


def run_levels(out, levels, workers, force, limit=None):
    out = Path(out)
    ensure_inputs(out)
    stats = {}
    for level in levels:
        specs = all_specs(level)[: limit or None]
        jobs = [(level, s.gx, s.gy, force) for s in specs]
        start = time.time()
        if level == 0 or workers <= 1:
            init_worker(out)
            results = [run_tile(j) for j in jobs]
        else:
            with mp.Pool(workers, initializer=init_worker, initargs=(str(out),)) as pool:
                results = list(pool.imap_unordered(run_tile, jobs, chunksize=2))
        counts = {}
        for r in results:
            counts[r[3]] = counts.get(r[3], 0) + 1
        stats[level] = {"counts": counts, "seconds": round(time.time() - start, 1)}
        print(f"level {level}: {counts} in {stats[level]['seconds']} s", flush=True)
    manifest = write_manifest(out, sorted(set(levels) | set(range(0, max(levels) + 1))))
    (out / "run_stats.json").write_text(json.dumps(stats, indent=1), encoding="utf-8")
    return manifest
