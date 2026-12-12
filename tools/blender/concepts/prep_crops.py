import argparse
import json
import sys
from pathlib import Path

import numpy as np

REPO = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO / "tools" / "map"))

from hd_map.config import CORE, DEFAULT_OUT  # noqa: E402
from hd_map_preview import read_region  # noqa: E402

MAP_DIR = REPO / "unity" / "Assets" / "Resources" / "Map"
LEVEL = 3
LEVEL_W = 64 * CORE
LEVEL_H = LEVEL_W // 2

REGIONS = {
    "westeurope": (15980, 2200, 1060, 760),
    "java": (25600, 8690, 820, 560),
}

LAYERS = (("hc", 4), ("lc0", 4), ("lc1", 4), ("tint", 3), ("relief", 4), ("occl", 3), ("id", 3), ("ink", 4))


def region_cities(box):
    x0, y0, width, height = box
    cities = json.loads((MAP_DIR / "world_cities.json").read_text(encoding="utf-8"))["cities"]
    found = []
    for city in cities:
        px = city["uvX"] * LEVEL_W - x0
        py = (1.0 - city["uvY"]) * LEVEL_H - y0
        if 0 <= px < width and 0 <= py < height:
            found.append({"name": city["name"], "x": px, "y": py, "tier": city["tier"], "capital": city["capital"]})
    return found


def region_countries(ids):
    table = json.loads((MAP_DIR / "world_id_table.json").read_text(encoding="utf-8"))["countries"]
    names = {entry["index"]: entry["name"] for entry in table}
    found = []
    for index in np.unique(ids):
        if index == 0 or index not in names:
            continue
        ys, xs = np.nonzero(ids == index)
        if len(xs) < 400:
            continue
        found.append({"index": int(index), "name": names[index], "x": float(np.median(xs)), "y": float(np.median(ys)), "px": int(len(xs))})
    return found


def build_region(out_dir, name, box):
    x0, y0, width, height = box
    arrays = {layer: read_region(DEFAULT_OUT, LEVEL, layer, x0, y0, width, height, chans) for layer, chans in LAYERS}
    ids = arrays["id"][..., 0].astype(np.int32) + arrays["id"][..., 1].astype(np.int32) * 256
    np.savez_compressed(out_dir / f"{name}.npz", **arrays)
    meta = {"box": box, "kmPerPx": 35600.0 / LEVEL_W, "cities": region_cities(box), "countries": region_countries(ids)}
    (out_dir / f"{name}.json").write_text(json.dumps(meta, indent=1), encoding="utf-8")
    return meta


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", required=True)
    args = parser.parse_args()
    out_dir = Path(args.out)
    out_dir.mkdir(parents=True, exist_ok=True)
    for name, box in REGIONS.items():
        meta = build_region(out_dir, name, box)
        print(name, len(meta["cities"]), [entry["name"] for entry in meta["countries"]])


if __name__ == "__main__":
    main()
