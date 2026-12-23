import random

import uk_region_east
import uk_region_south
import uk_region_west
from uk_region_kit import mark
from uk_shapes import solid

TIERS = {
    "small": (19, ("shop", "hall", "home"), ("home", "home", "shop")),
    "medium": (30, ("tall", "home", "park"), ("shop", "hall", "tall"), ("home", "tall", "home")),
    "large": (
        46,
        ("home", "shop", "tall"),
        ("tall", "hall", "shop"),
        ("park", "crown", "tall"),
        ("shop", "tall", "home"),
    ),
}
REGIONS = {
    "americas": uk_region_west.americas,
    "europe": uk_region_west.europe,
    "future": uk_region_west.future,
    "east_asia": uk_region_east.east_asia,
    "nusantara": uk_region_east.nusantara,
    "mena": uk_region_south.mena,
    "south": uk_region_south.south,
}


def build(model):
    region, tier = model.name.removeprefix("city_").rsplit("_", 1)
    scale, *rows = TIERS[tier]
    road = 0.17 * scale
    model.grain = scale * (0.4, 0.24, 0.15)[min(model.level["detail"], 2)]
    model.floor = 0.9 if model.want(1) else 0.4
    model.sparse = not model.want(1) and model.thrift > 1
    solid(model, (0, 0, 0), (scale * 3.06, scale * (len(rows) + 0.06), 0.4), "metal_dark")
    if model.want(1):
        lanes(model, scale, len(rows))
    for index, row in enumerate(rows):
        for column, role in enumerate(row):
            rng = random.Random(model.spec["seed"] + index * 10 + column)
            spot = ((column - 1) * scale, (index - (len(rows) - 1) / 2) * scale, 0.4)
            room = scale - road
            pad = "sensor" if role in ("park", "hall") and region != "mena" else "steel_bare"
            if model.want(1):
                solid(model, spot, (room, room, 0.5), pad)
            else:
                mark(model, (spot[0], spot[1], 0.36), (room, room), pad)
            REGIONS[region](model, role, (spot[0], spot[1], model.floor), room, tier, rng)


def lanes(model, scale, rows):
    for side in (-0.5, 0.5):
        for index in range(rows * 4):
            north = (index + 0.5) * scale / 4 - rows * scale / 2
            mark(model, (side * scale, north, 0.4), (scale * 0.014, scale * 0.11), "paint")
    for line in range(1, rows):
        for index in range(12):
            east = (index + 0.5) * scale / 4 - 1.5 * scale
            mark(model, (east, (line - rows / 2) * scale, 0.4), (scale * 0.11, scale * 0.014), "paint")
