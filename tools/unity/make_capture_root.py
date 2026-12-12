import argparse
import json
import shutil
from pathlib import Path

DATA = Path(r"C:\Users\Ardial\GrandStrategy_data")
LEVEL = 2
SPOTS = [(0.795, 0.451, 2), (0.5052, 0.8243, 2), (0.572, 0.7, 1), (0.5938, 0.7764, 1), (0.5124, 0.7923, 1)]


def tiles_around(uv_x, uv_y, radius):
    tiles_u, tiles_v = 16 << (LEVEL - 1), 8 << (LEVEL - 1)
    center_u = int(uv_x * tiles_u)
    center_v = int((1.0 - uv_y) * tiles_v)
    return {(center_u + du, center_v + dv) for du in range(-radius, radius + 1) for dv in range(-radius, radius + 1)}


def main():
    parser = argparse.ArgumentParser(description="Copy a small L2 subset for laptop captures")
    parser.add_argument("--baked", default=str(DATA / "unity_pack" / "baked"))
    parser.add_argument("--out", default=str(DATA / "capture_root"))
    args = parser.parse_args()
    wanted = set().union(*(tiles_around(x, y, r) for x, y, r in SPOTS))
    folder = Path(args.baked) / "dxt"
    target = Path(args.out) / "dxt" / f"L{LEVEL}"
    target.mkdir(parents=True, exist_ok=True)
    keys = []
    for tile_u, tile_v in sorted(wanted):
        source = folder / f"L{LEVEL}" / f"{tile_u}_{tile_v}.bin"
        if source.exists():
            shutil.copyfile(source, target / source.name)
            keys.append(LEVEL * 4096 + tile_u * 64 + tile_v)
    (Path(args.out) / "dxt" / "index.json").write_text(json.dumps({"keys": keys}), encoding="utf-8")
    shutil.copyfile(Path(args.baked) / f"heights_L{LEVEL}.bin", Path(args.out) / f"heights_L{LEVEL}.bin")
    print("tiles", len(keys))


main()
