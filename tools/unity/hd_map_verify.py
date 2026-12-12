import argparse
import sys
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))

from hd_map.config import DEFAULT_OUT  # noqa: E402
from hd_map.pipeline import LAYER_ORDER  # noqa: E402

OVERLAP = 4


def read(out, level, layer, gx, gy):
    path = Path(out) / "tiles" / f"L{level}" / layer / f"{gx}_{gy}.png"
    return np.asarray(Image.open(path)).astype(np.int16) if path.exists() else None


def seam_stats(out, level, limit):
    stats = {name: [0, 0.0, 0] for name in LAYER_ORDER}
    hc_dir = Path(out) / "tiles" / f"L{level}" / "hc"
    coords = sorted(tuple(int(x) for x in p.stem.split("_")) for p in hc_dir.glob("*.png"))
    present = set(coords)
    pairs = [(c, (c[0] + 1, c[1]), "x") for c in coords if (c[0] + 1, c[1]) in present]
    pairs += [(c, (c[0], c[1] + 1), "y") for c in coords if (c[0], c[1] + 1) in present]
    for a, b, axis in pairs[:limit]:
        for name in LAYER_ORDER:
            ta, tb = read(out, level, name, *a), read(out, level, name, *b)
            if axis == "x":
                diff = np.abs(ta[:, -OVERLAP:] - tb[:, :OVERLAP])
            else:
                diff = np.abs(ta[-OVERLAP:] - tb[:OVERLAP])
            s = stats[name]
            s[0] = max(s[0], int(diff.max()))
            s[1] += float(diff.mean())
            s[2] += 1
    return {n: {"max_abs_diff": s[0], "mean_abs_diff": round(s[1] / max(s[2], 1), 4), "pairs": s[2]} for n, s in stats.items()}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default=str(DEFAULT_OUT))
    parser.add_argument("--level", type=int, default=3)
    parser.add_argument("--limit", type=int, default=150)
    args = parser.parse_args()
    for layer, s in seam_stats(args.out, args.level, args.limit).items():
        print(layer, s)


if __name__ == "__main__":
    main()
