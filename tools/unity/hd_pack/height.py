import json
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

CELLS = 64
CORE = 508
GUTTER = 2
HEIGHT_OFFSET = -10800.0
HEIGHT_STEP = 0.3
BASE_TILES_U = 16
BASE_TILES_V = 8


def decode(hc):
    return (hc[..., 0].astype(np.float32) * 256.0 + hc[..., 1]) * HEIGHT_STEP + HEIGHT_OFFSET


def encode(meters):
    return np.clip(np.round((meters - HEIGHT_OFFSET) / HEIGHT_STEP), 0, 65535).astype(np.uint16)


def load_base(root):
    return decode(np.asarray(Image.open(Path(root) / "tiles" / "L0" / "hc" / "0_0.png")))


def sample(grid, xs, ys):
    return ndimage.map_coordinates(grid, [ys, xs], order=1, mode="nearest").astype(np.float32)


def base_grid(base, cols, rows):
    gx, gz = np.meshgrid(np.arange(cols, dtype=np.float32), np.arange(rows, dtype=np.float32))
    xs = gx / (cols - 1) * base.shape[1] - 0.5
    ys = (rows - 1 - gz) / (rows - 1) * base.shape[0] - 0.5
    return sample(base, xs, ys)


def tile_heights(root, level, tile_u, tile_v):
    path = Path(root) / "tiles" / f"L{level}" / "hc" / f"{tile_u}_{tile_v}.png"
    tile = decode(np.asarray(Image.open(path)))
    local = np.arange(CELLS + 1, dtype=np.float32) * (CORE / CELLS) + GUTTER - 0.5
    xs, ys = np.meshgrid(local, local)
    return sample(tile, xs, ys)


def level_grid(root, base, level, tiles):
    tiles_u = BASE_TILES_U << (level - 1)
    tiles_v = BASE_TILES_V << (level - 1)
    cols = tiles_u * CELLS + 1
    rows = tiles_v * CELLS + 1
    grid = base_grid(base, cols, rows)
    for tile_u, tile_v in tiles:
        block = tile_heights(root, level, tile_u, tile_v)
        south = (tiles_v - 1 - tile_v) * CELLS
        grid[south : south + CELLS + 1, tile_u * CELLS : tile_u * CELLS + CELLS + 1] = block[::-1]
    return grid


def write_levels(root, levels):
    manifest = json.loads((Path(root) / "hd_tiles_manifest.json").read_text(encoding="utf-8"))
    base = load_base(root)
    written = {}
    for level, target in levels.items():
        tiles = [(t["tileU"], t["tileV"]) for t in manifest["tiles"] if t["level"] == level]
        grid = level_grid(root, base, level, tiles)
        path = Path(target)
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(encode(grid).tobytes())
        written[level] = (grid.shape, path.stat().st_size)
    return written


def write_depth(root, settings_path, destination, width, height):
    settings = json.loads(Path(settings_path).read_text(encoding="utf-8"))
    base = load_base(root)
    small = ndimage.zoom(base, (height / base.shape[0], width / base.shape[1]), order=1)
    depth = np.clip(-small / settings["seaDepthRangeM"], 0.0, 1.0)
    Image.fromarray(np.round(np.sqrt(depth) * 255.0).astype(np.uint8), "L").save(destination)
