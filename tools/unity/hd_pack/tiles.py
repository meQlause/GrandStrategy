import json
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image

PACKED_LAYERS = 5


def load(root, level, layer, u, v):
    return np.asarray(Image.open(root / "tiles" / f"L{level}" / layer / f"{u}_{v}.png"))


def pack_planes(root, level, u, v):
    lc0 = load(root, level, "lc0", u, v)
    lc1 = load(root, level, "lc1", u, v)
    tint = load(root, level, "tint", u, v)
    relief = load(root, level, "relief", u, v)
    occl = load(root, level, "occl", u, v)
    hc = load(root, level, "hc", u, v)
    ink = load(root, level, "ink", u, v)
    shade = np.dstack([tint[..., :3], occl[..., 0]])
    terrain = np.dstack([relief[..., 2], relief[..., 3], occl[..., 1], hc[..., 2]])
    return [lc0, lc1, shade, terrain, ink]


def pack_one(job):
    root, out, level, u, v = job
    folder = Path(out) / f"L{level}"
    folder.mkdir(parents=True, exist_ok=True)
    for index, plane in enumerate(pack_planes(Path(root), level, u, v)):
        Image.fromarray(np.ascontiguousarray(plane), "RGBA").save(folder / f"{u}_{v}_{index}.png", compress_level=3)
    return level, u, v


def tile_jobs(manifest, root, out, levels):
    return [
        (str(root), str(out), t["level"], t["tileU"], t["tileV"]) for t in manifest["tiles"] if t["level"] in levels
    ]


def pack_tiles(root, out, levels, workers):
    manifest = json.loads((Path(root) / "hd_tiles_manifest.json").read_text(encoding="utf-8"))
    jobs = tile_jobs(manifest, root, out, levels)
    with ProcessPoolExecutor(workers) as pool:
        done = sum(1 for _ in pool.map(pack_one, jobs, chunksize=4))
    index = {
        str(level): [[j[3], j[4]] for j in jobs if j[2] == level] for level in levels
    }
    (Path(out) / "tile_index.json").write_text(json.dumps(index), encoding="utf-8")
    return done
