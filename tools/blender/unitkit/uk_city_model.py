import random

from uk_geo import loft
from uk_sample_green import tree
from uk_sample_model import city


def build(model):
    if model.name == "city_europe_medium":
        city(model)
        return
    tier = model.spec["tier"]
    scale = {"small": 19, "medium": 30, "large": 46}[tier]
    rows = {"small": 2, "medium": 3, "large": 4}[tier]
    rng = random.Random(model.spec["seed"])
    model.panel((0, 0, 0.116), (scale * 3.1, scale * rows, 0.232), "metal_dark")
    for row in range(rows):
        for col in range(3):
            pos = (col - 1) * scale
            lat = (row - (rows - 1) * 0.5) * scale
            central = col == 1 and abs(lat) < scale * 0.61
            block = dimensions(model, (pos, lat, scale), central, rng)
            building(model, block, central and tier != "small")
            if row == (rows - 1) // 2 or (row == rows // 2 and col == 1):
                landmark(model, block)
    if model.want(1):
        streets(model, rows, scale)
    if model.want(2):
        for side in (-1, 1):
            tree(
                model,
                (side * 0.5 * scale, 0.5 * scale, scale * 0.361),
                False,
                random.Random(side),
            )


def dimensions(model, location, central, rng):
    pos, lat, scale = location
    density = model.spec["density"]
    room = scale * density
    width = room * rng.uniform(0.571, 0.813)
    depth = room * rng.uniform(0.607, 0.813)
    height = rng.uniform(0.38, 0.73) * scale
    if central:
        height *= 1.37 if lat > 0 else 1.95
    if model.spec["tier"] == "large":
        height *= 2.35 if central else 1.87
    high = height * model.spec["rise"]
    offset = scale * 0.046
    form = model.spec["form"]
    wide, deep = form["aspect"]
    shift = form["shift"] * scale * (1 if lat > 0 else -1)
    retreat = form["setback"] * (0.5 if central else -0.5)
    east = pos + rng.uniform(-offset, offset) + shift
    north = lat + rng.uniform(-offset, offset)
    return east, north, width * wide, depth * deep, high * (1 + retreat)


def landmark(model, block):
    pos, lat, width, depth, height = block
    edge = min(width, depth)
    crown = model.spec["form"]["crown"]
    if crown == "cupola":
        model.add(dome(pos, lat, height, edge), "steel_bare")
    elif crown == "step":
        model.panel(
            (pos, lat, height + edge * 0.14),
            (width * 0.63, depth * 0.66, edge * 0.26),
            "metal_dark",
        )
    elif crown == "deck":
        model.panel(
            (pos, lat, height + edge * 0.13),
            (width * 0.79, depth * 0.37, edge * 0.18),
            "glass",
        )
    elif crown == "peak":
        model.add(dome(pos, lat, height, edge, True), "glass")
    elif crown == "eaves":
        model.panel(
            (pos, lat, height + edge * 0.14),
            (width * 1.13, depth * 0.67, edge * 0.052),
            "glass",
        )
    else:
        rise = 0.56 if model.spec["roof"] == "steep" else 0.273
        model.panel(
            (pos, lat, height + edge * rise),
            (width * 0.88, depth * 0.088, edge * 0.087),
            "rubber",
        )


def dome(pos, lat, height, edge, pointed=False):
    corners = [
        (1, 0),
        (0.5, 0.866),
        (-0.5, 0.866),
        (-1, 0),
        (-0.5, -0.866),
        (0.5, -0.866),
    ]
    profile = [(0.32, 0), (0.035, 0.92)] if pointed else [(0.34, 0), (0.21, 0.32)]
    return loft(
        [
            [
                (
                    pos + east * radius * edge,
                    lat + north * radius * edge,
                    height + alt * edge,
                )
                for east, north in corners
            ]
            for radius, alt in profile
        ]
    )


def streets(model, rows, scale):
    for side in (-1, 1):
        model.panel(
            (side * 0.5 * scale, 0, 0.24), (0.126, rows * scale, 0.05), "steel_bare"
        )
        if rows > 2 or side > 0:
            model.panel(
                (0, side * (rows * 0.5 - 1) * scale, 0.24),
                (3 * scale, 0.127, 0.05),
                "steel_bare",
            )
    if model.want(2):
        for index in range(-4, 5):
            for side in (-1, 1):
                model.panel(
                    ((side * 0.5 + 0.069) * scale, index * 0.193 * scale, 0.89),
                    (1.891, 3.99, 1.319),
                    "glass",
                )


def building(model, block, tower):
    pos, lat, width, depth, height = block
    model.panel((pos, lat, height * 0.5), (width, depth, height))
    style = model.spec["roof"]
    if tower and style in ("flat", "parapet", "spire"):
        style = "spire"
    roof(model, block, style)
    if model.want(1):
        windows(model, block, tower)
        model.panel(
            (pos, lat - depth * 0.5, 1.453), (width * 0.221, 0.38, 2.864), "rubber"
        )
    if model.want(2):
        model.panel(
            (pos, lat - depth * 0.5, 2.927), (width * 0.278, 1.19, 0.34), "canvas", True
        )
        model.panel(
            (pos, lat, height - 0.31),
            (width + 0.384, depth + 0.384, 0.475),
            "steel_bare",
        )
        features(model, block, style)


def roof(model, block, style):
    pos, lat, width, depth, height = block
    edge = min(width, depth)
    ridge = {
        "flat": (0.94, 0.94, 0.047),
        "hip": (0.56, 0.054, 0.273),
        "swept": (0.707, 0.047, 0.219),
        "terrace": (0.982, 0.982, 0.046),
        "steep": (0.413, 0.051, 0.56),
        "parapet": (0.992, 0.992, 0.095),
        "spire": (0.619, 0.612, 0.158),
    }
    along, across, rise = ridge[style]
    rings = [(1.064, 1.064, height - 0.069), (along, across, height + edge * rise)]
    if style == "swept" and model.want(1):
        rings.insert(1, (0.946, 0.562, height + 0.041 * edge))
    if style == "spire" and model.want(1):
        rings.append((0.514, 0.512, height + edge * 0.414))
    corners = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
    model.add(
        loft(
            [
                [
                    (
                        pos + width * run * east * 0.5,
                        lat + depth * span * north * 0.5,
                        level,
                    )
                    for east, north in corners
                ]
                for run, span, level in rings
            ]
        ),
        "canvas",
    )


def windows(model, block, tower):
    pos, lat, width, depth, height = block
    rows = min(5, max(1, round(height / 4))) if model.want(2) else 1
    tall = height / rows * (0.695 if tower else 0.398)
    for row in range(rows):
        base = height * (row + 0.575) / rows
        for side in (-1, 1):
            model.panel(
                (pos, lat + side * depth * 0.5, base),
                (width * 0.788, 0.187, tall),
                "glass",
            )
            model.panel(
                (pos + side * width * 0.5, lat, base),
                (0.189, depth * 0.716, tall),
                "glass",
            )


def features(model, block, style):
    pos, lat, width, depth, height = block
    edge = min(width, depth)
    if style == "terrace":
        model.rod(
            (pos, lat, height),
            (pos, lat, height + 0.177 * edge),
            edge * 0.186,
            "steel_bare",
            True,
            edge * 0.071,
        )
    elif style == "spire":
        model.rod(
            (pos, lat, height + 0.367 * edge),
            (pos, lat, height + 0.93 * edge),
            edge * 0.054,
            "steel_bare",
            True,
            edge * 0.015,
        )
    elif style == "parapet":
        model.panel(
            (pos, lat, height + 0.103 * edge),
            (width * 0.84, depth * 0.818, 0.047 * edge),
            "steel_bare",
        )
    elif style == "flat":
        model.panel(
            (pos, lat, height + 0.065 * edge),
            (width * 0.512, depth * 0.436, 0.12 * edge),
            "metal_dark",
        )
    else:
        rise = {"swept": 0.219, "steep": 0.56, "hip": 0.273}[style]
        model.panel(
            (pos, lat, height + edge * rise),
            (width * 0.799, 0.051 * depth, 0.06 * edge),
            "rubber",
        )
