import argparse
import sys
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))

from hd_map.config import CORE, DEFAULT_OUT, GUTTER, REPO  # noqa: E402
from hd_map.grid import level_tiles  # noqa: E402
from hd_map.world_camera import WorldCamera  # noqa: E402

GROUP_COLORS = np.array(
    [
        [20, 120, 40], [10, 70, 70], [230, 210, 70], [170, 200, 80],
        [190, 130, 90], [235, 200, 150], [245, 250, 255], [60, 130, 200],
    ],
    dtype=np.float32,
)


def load_layer(out, level, layer, gx, gy):
    path = Path(out) / "tiles" / f"L{level}" / layer / f"{gx}_{gy}.png"
    if not path.exists():
        return None
    arr = np.asarray(Image.open(path))
    if arr.ndim == 2:
        arr = arr[..., None]
    return arr


def read_region(out, level, layer, x0, y0, width, height, channels):
    result = np.zeros((height, width, channels), dtype=np.uint8)
    if level == 0:
        arr = load_layer(out, 0, layer, 0, 0)
        part = arr[y0 : y0 + height, x0 : x0 + width, :channels]
        result[: part.shape[0], : part.shape[1]] = part
        return result
    for gy in range(y0 // CORE, (y0 + height - 1) // CORE + 1):
        for gx in range(x0 // CORE, (x0 + width - 1) // CORE + 1):
            arr = load_layer(out, level, layer, gx, gy)
            if arr is None:
                continue
            core = arr[GUTTER : GUTTER + CORE, GUTTER : GUTTER + CORE, :channels]
            tx0, ty0 = gx * CORE, gy * CORE
            sx0, sy0 = max(x0, tx0), max(y0, ty0)
            sx1, sy1 = min(x0 + width, tx0 + CORE), min(y0 + height, ty0 + CORE)
            result[sy0 - y0 : sy1 - y0, sx0 - x0 : sx1 - x0] = core[sy0 - ty0 : sy1 - ty0, sx0 - tx0 : sx1 - tx0]
    return result


def downsample(img, width):
    h, w = img.shape[:2]
    return Image.fromarray(img).resize((width, int(h * width / w)), Image.LANCZOS)


def lc_false_colour(lc0, lc1):
    weights = np.concatenate([lc0, lc1], axis=-1).astype(np.float32) / 255.0
    return np.clip(weights @ GROUP_COLORS, 0, 255).astype(np.uint8)


def shade_image(relief, occl):
    sun = relief[..., 0].astype(np.float32) / 255.0
    swiss = relief[..., 1].astype(np.float32) / 255.0
    ao = occl[..., 0].astype(np.float32) / 255.0
    return sun, swiss, ao


def overlay_lines(coast, ink, base):
    img = base.astype(np.float32)
    coast_line = np.abs(coast.astype(np.float32) / 255.0 * 2 - 1) * 8 < 1.0
    border = np.abs(ink[..., 0].astype(np.float32) / 255.0 * 2 - 1) * 8 < 0.8
    river = ink[..., 1].astype(np.float32) / 255.0 * 8 < 0.7
    lake = np.abs(ink[..., 2].astype(np.float32) / 255.0 * 2 - 1) * 8 < 0.8
    img[coast_line] = (0, 0, 0)
    img[border] = (255, 0, 0)
    img[river] = (0, 90, 255)
    img[lake] = (0, 200, 255)
    return img.astype(np.uint8)


def world_previews(out, prev):
    w, h = 4096, 2048
    lc = lc_false_colour(read_region(out, 0, "lc0", 0, 0, w, h, 4), read_region(out, 0, "lc1", 0, 0, w, h, 4))
    hc = read_region(out, 0, "hc", 0, 0, w, h, 4)
    land = (hc[..., 2] > 127)[..., None]
    downsample(np.where(land, lc, 0).astype(np.uint8), 2048).save(prev / "a_landcover_world.png")
    sun, swiss, ao = shade_image(read_region(out, 0, "relief", 0, 0, w, h, 4), read_region(out, 0, "occl", 0, 0, w, h, 3))
    for name, shade in (("sun", sun), ("swiss", swiss)):
        gray = np.clip(shade * (0.4 + 0.6 * ao) * 255, 0, 255).astype(np.uint8)
        downsample(np.stack([gray] * 3, -1), 2048).save(prev / f"b_hillshade_ao_{name}_world.png")
    ink = read_region(out, 0, "ink", 0, 0, w, h, 4)
    base = np.where(land, 230, 120).astype(np.uint8).repeat(3, axis=-1)
    downsample(overlay_lines(hc[..., 2], ink, base), 2048).save(prev / "c_coast_borders_rivers_world.png")
    tint = read_region(out, 0, "tint", 0, 0, w, h, 3)
    downsample(np.where(land, tint, 25).astype(np.uint8), 2048).save(prev / "e_tint_world.png")


def closeups(out, prev, level):
    camera = WorldCamera()
    tiles_u, _ = level_tiles(level)
    for name, lon, lat, w, h in (("java", 110.5, -7.3, 1700, 900), ("westeurope", 5.0, 48.0, 1800, 1300)):
        u, v = camera.project(np.array(lon), np.array(lat))
        x0 = int(u * tiles_u * CORE) - w // 2
        y0 = int(v * tiles_u * CORE / 2) - h // 2
        get = lambda layer, c: read_region(out, level, layer, x0, y0, w, h, c)
        hc = get("hc", 4)
        land = (hc[..., 2] > 127)[..., None]
        lc = np.where(land, lc_false_colour(get("lc0", 4), get("lc1", 4)), 0).astype(np.uint8)
        Image.fromarray(lc).save(prev / f"d_{name}_landcover.png")
        sun, swiss, ao = shade_image(get("relief", 4), get("occl", 3))
        gray = np.clip(sun * (0.4 + 0.6 * ao) * 255, 0, 255).astype(np.uint8)
        Image.fromarray(np.stack([gray] * 3, -1)).save(prev / f"d_{name}_hillshade_sun.png")
        gray = np.clip(swiss * (0.4 + 0.6 * ao) * 255, 0, 255).astype(np.uint8)
        Image.fromarray(np.stack([gray] * 3, -1)).save(prev / f"d_{name}_hillshade_swiss.png")
        base = np.where(land, 230, 120).astype(np.uint8).repeat(3, axis=-1)
        Image.fromarray(overlay_lines(hc[..., 2], get("ink", 4), base)).save(prev / f"d_{name}_borders.png")
        tint = get("tint", 3)
        Image.fromarray(np.where(land, tint, 25).astype(np.uint8)).save(prev / f"d_{name}_tint.png")


def alignment(out, prev):
    old_id = np.asarray(Image.open(REPO / "unity/Assets/Resources/Map/world_z0_id.png").convert("RGB"), dtype=np.int32)
    old = old_id[..., 0] + old_id[..., 1] * 256
    new_id = read_region(out, 0, "id", 0, 0, 4096, 2048, 3).astype(np.int32)
    new = (new_id[..., 0] + new_id[..., 1] * 256)[::2, ::2]
    old_land, new_land = old > 0, new > 0
    both = old_land & new_land
    stats = {
        "land_iou": float((old_land & new_land).sum() / (old_land | new_land).sum()),
        "id_agree_on_common_land": float((old[both] == new[both]).mean()),
        "old_only_land_px": int((old_land & ~new_land).sum()),
        "new_only_land_px": int((~old_land & new_land).sum()),
    }
    img = np.zeros(old.shape + (3,), dtype=np.uint8)
    img[old_land & ~new_land] = (255, 0, 0)
    img[~old_land & new_land] = (0, 160, 255)
    img[both] = (60, 60, 60)
    img[both & (old != new)] = (255, 255, 0)
    Image.fromarray(img).save(prev / "f_alignment_vs_old_id.png")
    print(stats)
    return stats


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default=str(DEFAULT_OUT))
    parser.add_argument("--level", type=int, default=3)
    args = parser.parse_args()
    prev = Path(args.out) / "previews"
    prev.mkdir(parents=True, exist_ok=True)
    world_previews(args.out, prev)
    alignment(args.out, prev)
    closeups(args.out, prev, args.level)


if __name__ == "__main__":
    main()
