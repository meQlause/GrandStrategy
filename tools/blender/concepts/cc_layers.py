import json
from pathlib import Path

import numpy as np

from cc_np import F32, blur, nearest, resize

HEIGHT_OFFSET_M = -10800.0
HEIGHT_STEP_M = 0.3
RANGE_PX = 8.0
SEA_WIDE_PX = 48.0


def signed(channel):
    return (channel.astype(F32) / 255.0 * 2.0 - 1.0) * RANGE_PX


def load_kit(kit_dir, region):
    arrays = dict(np.load(Path(kit_dir) / f"{region}.npz"))
    meta = json.loads((Path(kit_dir) / f"{region}.json").read_text(encoding="utf-8"))
    return arrays, meta


def base_fields(arrays):
    hc = arrays["hc"]
    built = arrays["ink"][..., 3].astype(F32) / 255.0
    return {
        "height": (hc[..., 0].astype(F32) * 256.0 + hc[..., 1]) * HEIGHT_STEP_M + HEIGHT_OFFSET_M,
        "coast": signed(hc[..., 2]),
        "sea_dist": hc[..., 3].astype(F32) / 255.0 * SEA_WIDE_PX,
        "border": signed(arrays["ink"][..., 0]),
        "river": arrays["ink"][..., 1].astype(F32) / 255.0 * RANGE_PX,
        "lake": signed(arrays["ink"][..., 2]),
        "built": built,
        "influence": np.clip(blur(built, 6) * 6.0, 0.0, 1.0),
    }


def land_cover(arrays):
    lc0 = arrays["lc0"].astype(F32) / 255.0
    lc1 = arrays["lc1"].astype(F32) / 255.0
    return {
        "broadleaf": lc0[..., 0], "needle": lc0[..., 1], "crop": lc0[..., 2], "grass": lc0[..., 3],
        "shrub": lc1[..., 0], "bare": lc1[..., 1], "snow": lc1[..., 2], "wetland": lc1[..., 3],
    }


def relief_fields(arrays):
    relief = arrays["relief"].astype(F32)
    occl = arrays["occl"].astype(F32) / 255.0
    return {"swiss": relief[..., 1] / 180.0 - 1.0, "sun": relief[..., 0] / 164.0 - 1.0,
            "ao": occl[..., 0], "slope": occl[..., 1], "tint": arrays["tint"].astype(F32) / 255.0}


def country_ids(arrays):
    ids = arrays["id"]
    return ids[..., 0].astype(np.int32) + ids[..., 1].astype(np.int32) * 256


def upscale(fields, scale):
    height, width = next(iter(fields.values())).shape[:2]
    return {key: resize(value, height * scale, width * scale) for key, value in fields.items()}


def build(kit_dir, region, scale):
    arrays, meta = load_kit(kit_dir, region)
    base = base_fields(arrays)
    merged = {**base, **land_cover(arrays), **relief_fields(arrays)}
    big = upscale(merged, scale)
    ids = country_ids(arrays)
    big["ids"] = nearest(ids, ids.shape[0] * scale, ids.shape[1] * scale)
    big["urban"] = resize(arrays["id"][..., 2].astype(F32) / 255.0, ids.shape[0] * scale, ids.shape[1] * scale)
    return {"base": base, "big": big, "meta": meta, "scale": scale, "ids": ids}


def adjacency(ids):
    pairs = set()
    for a, b in ((ids[:, 1:], ids[:, :-1]), (ids[1:], ids[:-1])):
        diff = (a != b) & (a > 0) & (b > 0)
        for left, right in zip(a[diff].tolist(), b[diff].tolist()):
            pairs.add((min(left, right), max(left, right)))
    return pairs


def colour_countries(ids, palette_size):
    found = sorted(int(i) for i in np.unique(ids) if i > 0)
    pairs = adjacency(ids)
    colours = {}
    for index in found:
        taken = {colours[o] for o in colours if (min(o, index), max(o, index)) in pairs}
        colours[index] = next(c for c in range(palette_size) if c not in taken)
    return colours
