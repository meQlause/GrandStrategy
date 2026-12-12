import argparse
import colorsys
import json
import random
from pathlib import Path

import numpy as np
from PIL import Image

REPO = Path(__file__).resolve().parents[2]
ID_PNG = REPO / "unity" / "Assets" / "Resources" / "Map" / "world_z0_id.png"
ID_TABLE = REPO / "unity" / "Assets" / "Resources" / "Map" / "world_id_table.json"
OUT_DATA = REPO / "data" / "world2000" / "country_colors.json"
OUT_UNITY = REPO / "unity" / "Assets" / "Resources" / "Map" / "country_colors.json"

HUES = [0, 14, 28, 42, 56, 78, 116, 160, 262, 282, 302, 322, 342, 200]
TONES = [(0.50, 0.64), (0.42, 0.54), (0.56, 0.74), (0.34, 0.60)]
NEAR_SHIFTS = [3, 6, 10]
TOUCH_WEIGHT = 1.0
NEAR_WEIGHT = 0.35
USAGE_PENALTY = 1.2


def load_ids():
    pixels = np.asarray(Image.open(ID_PNG).convert("RGB")).astype(np.int32)
    return pixels[..., 0] + (pixels[..., 1] << 8)


def shifted_views(ids, dy, dx):
    height, width = ids.shape
    rows_a = slice(0, height - dy)
    rows_b = slice(dy, height)
    cols_a = slice(max(0, -dx), width - max(0, dx))
    cols_b = slice(max(0, dx), width - max(0, -dx))
    return ids[rows_a, cols_a], ids[rows_b, cols_b]


def pair_counts(ids, shift):
    counts = {}
    for dy, dx in ((0, shift), (shift, 0), (shift, shift), (shift, -shift)):
        a, b = shifted_views(ids, dy, dx)
        mask = (a != b) & (a > 0) & (b > 0)
        keys = np.unique(np.stack([np.minimum(a[mask], b[mask]), np.maximum(a[mask], b[mask])], axis=1), axis=0)
        for low, high in keys:
            counts[(int(low), int(high))] = 1
    return counts


def build_graph(ids):
    graph = {}
    touch = pair_counts(ids, 1)
    for low, high in touch:
        graph.setdefault(low, {})[high] = TOUCH_WEIGHT
        graph.setdefault(high, {})[low] = TOUCH_WEIGHT
    for shift in NEAR_SHIFTS:
        for (low, high) in pair_counts(ids, shift):
            if high not in graph.get(low, {}):
                graph.setdefault(low, {})[high] = NEAR_WEIGHT
                graph.setdefault(high, {})[low] = NEAR_WEIGHT
    return graph


def to_lab(rgb):
    lin = [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in rgb]
    x = 0.4124 * lin[0] + 0.3576 * lin[1] + 0.1805 * lin[2]
    y = 0.2126 * lin[0] + 0.7152 * lin[1] + 0.0722 * lin[2]
    z = 0.0193 * lin[0] + 0.1192 * lin[1] + 0.9505 * lin[2]
    f = [t ** (1 / 3) if t > 0.008856 else 7.787 * t + 16 / 116 for t in (x / 0.9505, y, z / 1.089)]
    return (116 * f[1] - 16, 500 * (f[0] - f[1]), 200 * (f[1] - f[2]))


def candidates():
    result = []
    for hue in HUES:
        for sat, light in TONES:
            rgb = colorsys.hls_to_rgb(hue / 360.0, light, sat)
            result.append((rgb, to_lab(rgb)))
    return result


def lab_distance(first, second):
    return sum((a - b) ** 2 for a, b in zip(first, second)) ** 0.5


def assign(graph, indices, seed):
    rng = random.Random(seed)
    pool = candidates()
    usage = [0] * len(pool)
    chosen = {}
    order = sorted(indices, key=lambda i: (-len(graph.get(i, {})), rng.random()))
    for index in order:
        best, best_score = 0, -1e9
        for slot, (_, lab) in enumerate(pool):
            gaps = [lab_distance(lab, pool[chosen[n]][1]) / w for n, w in graph.get(index, {}).items() if n in chosen]
            score = (min(gaps) if gaps else 60.0) - USAGE_PENALTY * usage[slot] + rng.random() * 0.5
            if score > best_score:
                best, best_score = slot, score
        chosen[index] = best
        usage[best] += 1
    return {index: pool[slot][0] for index, slot in chosen.items()}


def hex_of(rgb):
    return "#" + "".join(f"{round(c * 255):02x}" for c in rgb)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--seed", type=int, default=2000)
    args = parser.parse_args()
    table = json.loads(ID_TABLE.read_text("utf-8"))["countries"]
    graph = build_graph(load_ids())
    colors = assign(graph, [c["index"] for c in table], args.seed)
    payload = {
        "seed": args.seed,
        "countries": [{"id": c["id"], "index": c["index"], "color": hex_of(colors[c["index"]])} for c in table],
    }
    text = json.dumps(payload, indent=1)
    OUT_DATA.write_text(text, "utf-8")
    OUT_UNITY.write_text(text, "utf-8")
    worst = min(
        (lab_distance(to_lab(colors[a]), to_lab(colors[b])), a, b)
        for a, nb in graph.items() for b, w in nb.items() if w == TOUCH_WEIGHT and a < b
    )
    print(len(table), "countries; closest touching pair (dE, a, b):", worst)


main()
