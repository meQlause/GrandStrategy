import argparse
import json
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

DATA = Path(r"C:\Users\Ardial\GrandStrategy_data")
ASSETS = Path(__file__).resolve().parents[2] / "unity" / "Assets" / "Resources" / "Map"
CORE = 508
GUTTER = 2
BASE_TILES_U = 16
BASE_TILES_V = 8
CANVAS_W = BASE_TILES_U * CORE
CANVAS_H = BASE_TILES_V * CORE
TILE_RANGE_PX = 8.0
TRUST = 0.94


def decode(plane, range_px):
    return (plane.astype(np.float32) / 255.0 * 2.0 - 1.0) * range_px


def base_field(root):
    image = np.asarray(Image.open(Path(root) / "tiles" / "L0" / "hc" / "0_0.png"))
    sdf = decode(image[..., 2], TILE_RANGE_PX)
    scale = CANVAS_W / sdf.shape[1]
    zoomed = ndimage.zoom(sdf, (CANVAS_H / sdf.shape[0], CANVAS_W / sdf.shape[1]), order=1)
    return zoomed * scale


def paste_tiles(root, manifest, canvas, trusted, level):
    factor = 1 << (level - 1)
    block = CORE // factor
    for tile in manifest["tiles"]:
        if tile["level"] != level:
            continue
        path = Path(root) / "tiles" / f"L{level}" / "hc" / f"{tile['tileU']}_{tile['tileV']}.png"
        core = np.asarray(Image.open(path))[GUTTER : GUTTER + CORE, GUTTER : GUTTER + CORE, 2]
        sdf = decode(core, TILE_RANGE_PX)
        ok = (np.abs(sdf) < TILE_RANGE_PX * TRUST).astype(np.float32)
        small = sdf.reshape(block, factor, block, factor).mean(axis=(1, 3)) / factor
        small_ok = ok.reshape(block, factor, block, factor).min(axis=(1, 3)) > 0.5
        y0 = tile["tileV"] * block
        x0 = tile["tileU"] * block
        canvas[y0 : y0 + block, x0 : x0 + block] = small
        trusted[y0 : y0 + block, x0 : x0 + block] = small_ok


def extend(canvas, trusted):
    land = canvas > 0
    inside = ndimage.distance_transform_edt(land) - 0.5
    outside = ndimage.distance_transform_edt(~land) - 0.5
    far = np.where(land, inside, -outside).astype(np.float32)
    return np.where(trusted, canvas, far)


def main():
    parser = argparse.ArgumentParser(description="Build the wide-range world coast signed distance texture")
    parser.add_argument("--hd", default=str(DATA / "hd_map"))
    parser.add_argument("--out", default=str(ASSETS / "world_coast_sdf.png"))
    parser.add_argument("--settings", default=str(ASSETS / "terrain_hd.json"))
    parser.add_argument("--width", type=int, default=4096)
    args = parser.parse_args()
    settings = json.loads(Path(args.settings).read_text(encoding="utf-8"))
    range_units = float(settings["coastSdfRangeUnits"])
    manifest = json.loads((Path(args.hd) / "hd_tiles_manifest.json").read_text(encoding="utf-8"))
    canvas = base_field(args.hd)
    trusted = np.zeros(canvas.shape, dtype=bool)
    for level in (1, 2, 3):
        paste_tiles(args.hd, manifest, canvas, trusted, level)
    field = extend(canvas, trusted)
    units = field * (200.0 / CANVAS_W)
    height = args.width // 2
    small = ndimage.zoom(units, (height / units.shape[0], args.width / units.shape[1]), order=1)
    encoded = np.clip(np.round((0.5 + 0.5 * small / range_units) * 255.0), 0, 255).astype(np.uint8)
    Image.fromarray(encoded, "L").save(args.out)
    print("coast sdf", encoded.shape, "range", range_units, "land share", float((small > 0).mean()))


if __name__ == "__main__":
    main()
