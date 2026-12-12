import json
import zlib

import numpy as np

from ck_city import city
from ck_forest import forest_tile


def srgb_to_linear(code):
    code = code.lstrip("#")
    c = np.array([int(code[i:i + 2], 16) / 255 for i in (0, 2, 4)])
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def convert(value):
    if isinstance(value, str):
        return srgb_to_linear(value)
    if isinstance(value, list):
        return [convert(v) for v in value]
    return {k: convert(v) for k, v in value.items()}


def load(path):
    with open(path, encoding="utf-8") as handle:
        return json.load(handle)


def region_style(cfg, name):
    style = {**cfg["base_style"], **cfg["regions"][name]}
    pal = convert({**cfg["palette"], **style.get("palette_override", {})})
    return style, pal


def seed_of(cfg, name):
    return (cfg["seed"] * 7919 + zlib.crc32(name.encode())) % (2 ** 32)


LODS = ("high", "low")


def city_assets(cfg):
    for region in cfg["regions"]:
        base_style, pal = region_style(cfg, region)
        for size, spec in cfg["sizes"].items():
            name = f"city_{region}_{size}"
            full = {**spec, "landmarks": base_style["landmarks"][size]}
            lods = [city(full, {**base_style, "detail": d}, pal, seed_of(cfg, name)) for d in LODS]
            yield name, lods, spec["radius"]


def forest_assets(cfg):
    pal = convert(cfg["palette"])
    for name, spec in cfg["forests"].items():
        for variant in range(spec["variants"]):
            tile = f"{name}_v{variant}"
            lods = [forest_tile(spec, pal["trees"], seed_of(cfg, tile), d) for d in LODS]
            yield tile, lods, spec["tile"] / 2


def all_assets(cfg):
    yield from city_assets(cfg)
    yield from forest_assets(cfg)
