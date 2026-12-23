import math

from uk_geo import loft
from uk_region_kit import bands, cars, cottage, dormers, fins, grove, lawn, mark, ring_block, steeple, trim, vents
from uk_shapes import between, dome, hip, ring, sheet, solid, turned


def rise(tier, small, medium, large):
    return {"small": small, "medium": medium, "large": large}[tier]


def americas(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park":
        lawn(model, spot, (room, room), rng, 9, room * 0.3)
        sheet(model, (east + room * 0.1, north - room * 0.12, base + 0.14), (room * 0.34, room * 0.26), "glass", 0.4)
    elif role == "hall" and tier == "small":
        diner(model, spot, room, rng)
    elif role in ("hall", "crown"):
        deco(model, spot, room, rise(tier, 1, 62, 138) * (0.8 if role == "hall" and tier == "large" else 1))
    elif role == "tall":
        block(model, spot, room, rise(tier, 14, 34, 74) * rng.uniform(0.82, 1.18), rng)
    elif role == "home" and tier != "large":
        for side in (-1, 1):
            place = (east + side * room * 0.25, north + room * 0.18, base)
            cottage(model, place, (room * 0.4, room * 0.32, room * 0.22), "canvas", 0 if side < 0 else math.pi / 2, 0.4)
        lawn(model, (east, north - room * 0.32, base + 0.1), (room * 0.96, room * 0.3), rng, 3, room * 0.34)
    else:
        mall(model, spot, room, tier, rng)


def deco(model, spot, room, height):
    east, north, base = spot
    level = base
    for width, share in ((0.86, 0.16), (0.62, 0.38), (0.45, 0.26), (0.29, 0.1)):
        size = (room * width, room * width, height * share)
        solid(model, (east, north, level), size)
        if share > 0.12:
            bands(model, (east, north, level), size, max(3, int(height * share / 4.4)), 3, "glass", 0.5)
            fins(model, (east, north, level), size, 4, "paint", room * 0.03)
        level += height * share
        if model.want(1) and model.thrift < 3:
            solid(model, (east, north, level), (size[0] * 1.04, size[1] * 1.04, 0.8), "canvas")
    hip(model, (east, north, level), (room * 0.27, room * 0.27, height * 0.17), "canvas", 0, 0)
    solid(model, (east, north, level + height * 0.1), (room * 0.035, room * 0.035, height * 0.22), "steel_bare", 0, 0.3)


def block(model, spot, room, height, rng):
    east, north, base = spot
    glassy = rng.random() < 0.5
    size = (room * 0.58, room * 0.46, height)
    solid(model, (east, north, base), (room * 0.86, room * 0.74, height * 0.16), "canvas")
    place = (east + rng.choice((-1, 1)) * room * 0.08, north, base + height * 0.16)
    if glassy:
        solid(model, place, size, "glass")
        bands(model, place, size, int(height / 4.4), 4, "paint", 0.34)
    else:
        solid(model, place, size)
        bands(model, place, size, int(height / 4.4), 4, "glass", 0.52)
        fins(model, place, size, 5)
    solid(model, (place[0], place[1], place[2] + height), (size[0] * 0.5, size[1] * 0.56, height * 0.06), "metal_dark")


def mall(model, spot, room, tier, rng):
    east, north, base = spot
    high = rise(tier, 6, 9, 13)
    main = (room * 0.92, room * 0.44, high)
    solid(model, (east, north + room * 0.23, base), main, "canvas" if rng.random() < 0.5 else "paint")
    if model.want(1):
        solid(
            model, (east, north + room * 0.23, base + high), (main[0] + 0.6, main[1] + 0.6, high * 0.09), "steel_bare"
        )
    else:
        mark(model, (east, north + room * 0.23, base + high), main[:2], "steel_bare")
    vents(model, (east, north + room * 0.23, base + high * 1.09), main, rng)
    trim(model, (east, north + room * 0.23, base + 0.6), (main[0] + 0.2, main[1] + 0.2, high * 0.4), "glass")
    if model.want(1):
        solid(model, (east, north, base + high * 0.55), (main[0] * 0.92, room * 0.06, 0.6), "canvas", 0, 1, True)
    mark(model, (east, north - room * 0.25, base), (room * 0.9, room * 0.42), "metal_dark")
    columns = int(room * 0.8 / 3)
    cars(model, (east, north - room * 0.25, base + 0.12), (columns, 2 if room > 20 else 1), rng)


def diner(model, spot, room, rng):
    east, north, base = spot
    lawn(model, (east, north - room * 0.25, base), (room * 0.9, room * 0.42), rng, 3, room * 0.34)
    cottage(
        model,
        (east - room * 0.12, north + room * 0.2, base),
        (room * 0.55, room * 0.3, room * 0.28),
        "metal_dark",
        0,
        0.7,
    )
    steeple(model, (east + room * 0.24, north + room * 0.2, base), room * 0.17, room * 0.62, "metal_dark")
    tower_tank(model, (east + room * 0.3, north - room * 0.24, base), room)


def tower_tank(model, spot, room):
    east, north, base = spot
    size = room * 0.13
    if model.want(1):
        for pos, lat in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            between(
                model,
                (east + pos * size, north + lat * size, base),
                (east + pos * size * 0.7, north + lat * size * 0.7, base + room * 0.5),
                (0.5, 0.5),
                "metal_dark",
            )
    else:
        solid(model, spot, (size, size, room * 0.5), "metal_dark")
    turned(
        model,
        (east, north, base + room * 0.46),
        [(size * 0.8, 0), (size * 1.3, room * 0.06), (size * 1.3, room * 0.22), (0, room * 0.34)],
        "canvas",
    )


def europe(model, role, spot, room, tier, rng):
    east, north, base = spot
    high = rise(tier, 6.4, 10.5, 15) * rng.uniform(0.9, 1.12)
    if role == "park":
        lawn(model, spot, (room, room), rng, 8, room * 0.32)
        turned(model, (east, north, base), [(room * 0.13, 0), (room * 0.13, 0.9)], "steel_bare")
        turned(model, (east, north, base + 0.9), [(room * 0.11, 0), (room * 0.11, 0.1)], "glass")
    elif role == "hall":
        cathedral(model, spot, room, tier)
    elif role == "crown":
        half = room * 0.24
        for side in (-1, 1):
            size = (room * 0.36, room * 0.4, 64 + side * 12)
            place = (east + side * half, north + side * room * 0.16, base)
            solid(model, place, size, "glass")
            bands(model, place, size, 14, 5, "paint", 0.36)
            solid(model, (place[0], place[1], base + size[2]), (size[0] * 0.7, size[1] * 0.7, 5), "metal_dark")
        lawn(model, (east - half, north + room * 0.3, base + 0.1), (room * 0.44, room * 0.34), rng, 4, 13)
    elif role == "home" and tier == "small":
        for index in range(3):
            place = (east + (index - 1) * room * 0.32, north + room * 0.14, base)
            shade = "metal_dark" if index == 1 else "canvas"
            cottage(model, place, (room * 0.46, room * 0.28, high * (0.9 + 0.12 * index)), shade, math.pi / 2, 0.85)
        lawn(model, (east, north - room * 0.34, base + 0.1), (room * 0.94, room * 0.26), rng, 3, room * 0.32)
    else:
        wing = room * 0.25
        size = (room * 0.95, room * 0.95, high, wing)
        ring_block(model, spot, size, "metal_dark" if role == "tall" else "canvas", 0.62)
        dormers(model, spot, size, 5 if room > 20 else 3)
        if model.want(1):
            grove(model, [(east - room * 0.08, north), (east + room * 0.1, north + room * 0.06)], room * 0.27, rng)
            solid(model, (east + room * 0.3, north - room * 0.36, base + high), (1.6, 1.6, wing * 0.8), "steel_bare")
        if role == "tall" and not model.sparse:
            for side in (-1, 1):
                corner = (east + side * room * 0.38, north - room * 0.38, base)
                turned(model, corner, [(wing * 0.52, 0), (wing * 0.52, high * 1.12)], "paint")
                turned(
                    model, (corner[0], corner[1], base + high * 1.12), [(wing * 0.6, 0), (0, wing * 1.2)], "metal_dark"
                )


def cathedral(model, spot, room, tier):
    east, north, base = spot
    high = room * rise(tier, 0.36, 0.4, 0.42)
    nave = (room * 0.8, room * 0.26, high)
    cottage(model, (east + room * 0.04, north, base), nave, "canvas", 0, 1.0)
    cottage(
        model, (east + room * 0.12, north, base), (room * 0.6, room * 0.24, high * 0.98), "canvas", math.pi / 2, 1.0
    )
    if not model.sparse:
        turned(
            model,
            (east + room * 0.42, north, base),
            [(room * 0.13, 0), (room * 0.13, high * 0.8), (0, high * 1.3)],
            "paint",
        )
    lanes = (0,) if tier == "small" else (-1, 1)
    for side in lanes:
        steeple(model, (east - room * 0.36, north + side * room * 0.12, base), room * 0.16, high * 1.75, "metal_dark")
    if tier != "small" and not model.sparse:
        dome(model, (east + room * 0.12, north, base + high * 1.3), room * 0.12, "metal_dark", 1.2)
    if model.want(2):
        for index in range(-3, 5):
            for side in (-1, 1):
                place = (east + index * room * 0.09, north + side * room * 0.15, base)
                solid(model, place, (room * 0.025, room * 0.07, high * 0.8), "steel_bare")


def future(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park" or (role == "home" and tier == "large"):
        lawn(model, spot, (room, room), rng, 6, room * 0.24)
        if not model.sparse:
            turned(model, spot, [(room * 0.3, 0), (room * 0.3, room * 0.05)], "paint")
        dome(model, (east, north, base + room * 0.05), room * 0.28, "glass", 0.72)
        if model.want(1) and model.thrift < 3:
            ring(model, (east, north, base + room * 0.06), room * 0.29, room * 0.014, "paint")
    elif role in ("hall", "crown"):
        height = rise(tier, 24, 66, 150) * (0.62 if role == "hall" and tier == "large" else 1)
        twist(model, spot, room * 0.34, height, 1.3)
        level = height * 0.42
        ring(
            model,
            (east, north, base + level),
            room * 0.4,
            room * 0.05,
            "paint",
            max(6, 24 - 4 * model.thrift) if model.want(2) else 12 - model.thrift if model.want(1) else 5,
        )
        if model.want(1) and model.thrift < 4:
            for index in range(3):
                angle = math.tau * index / 3
                between(
                    model,
                    (east, north, base + level),
                    (east + room * 0.4 * math.cos(angle), north + room * 0.4 * math.sin(angle), base + level),
                    (room * 0.05, room * 0.04),
                    "paint",
                )
    elif role == "tall":
        height = rise(tier, 16, 40, 88) * rng.uniform(0.85, 1.2)
        for side in (-1, 1) if not model.sparse else (1,):
            place = (east + side * room * 0.24, north + side * room * 0.1, base)
            leaf(model, place, room * 0.19, height * (1 if side > 0 else 0.72))
        level = base + height * 0.5
        if not model.sparse:
            between(
                model,
                (east - room * 0.24, north - room * 0.1, level),
                (east + room * 0.24, north + room * 0.1, level),
                (room * 0.09, room * 0.07),
                "canvas",
            )
        lawn(model, (east + room * 0.24, north - room * 0.3, base + 0.1), (room * 0.4, room * 0.3), rng, 3, room * 0.24)
    else:
        terraces(model, spot, room, rise(tier, 9, 17, 30), rng)


def twist(model, spot, radius, height, turn):
    east, north, base = spot
    steps = 14 if model.want(2) else 7 if model.want(1) else 3
    rings = []
    for index in range(steps + 1):
        ratio = index / steps
        wide = radius * (1 - 0.5 * ratio)
        ring_points = []
        for corner in range(8):
            angle = turn * ratio + math.pi * (corner // 2) / 2 + (0.32 if corner % 2 else -0.32) + math.pi / 4
            ring_points.append((east + wide * math.cos(angle), north + wide * math.sin(angle), base + height * ratio))
        rings.append(ring_points)
    verts, faces = loft(rings, cap=False)
    model.add((verts, faces[0::2]), "paint")
    model.add((verts, faces[1::2]), "glass")
    solid(model, (east, north, base + height * 0.98), (radius * 0.5, radius * 0.5, height * 0.16), "canvas", turn, 0.05)


def leaf(model, spot, radius, height):
    east, north, base = spot
    profile = (
        [(0.86, 0), (1, 0.3), (0.94, 0.66), (0.5, 0.94), (0, 1)]
        if model.want(1) and model.thrift < 4
        else [(0.9, 0), (1, 0.6), (0, 1)]
    )
    turned(model, spot, [(run * radius, high * height) for run, high in profile], "glass", None, 0.62)
    count = 7 - model.thrift if model.want(2) else 2 if model.want(1) and model.thrift < 3 else 0
    for index in range(count):
        ratio = 0.1 + 0.62 * index / count
        wide = radius * 1.07 * (1 - abs(ratio - 0.35) * 0.18)
        turned(model, (east, north, base + ratio * height), [(wide, 0), (wide, height * 0.03)], "paint", None, 0.62)


def terraces(model, spot, room, height, rng):
    east, north, base = spot
    count = 4 - model.thrift // 4 if model.want(1) else 2 if model.sparse else 3
    level = base
    for index in range(count):
        width = room * (0.88 - 0.62 * index / count)
        center = (east + room * 0.09 * index, north + room * 0.07 * index)
        size = (width, width * 0.82, height / count)
        solid(model, (*center, level), size, "glass")
        trim(
            model,
            (*center, level),
            (size[0] + 0.2, size[1] + 0.2, height / count * (0.34 if model.want(1) else 0.55)),
            "paint",
        )
        level += height / count
        if model.want(1) and model.thrift < 3:
            solid(model, (*center, level), (size[0] + 0.8, size[1] + 0.8, 0.7), "paint")
            mark(model, (*center, level + 0.7), (size[0] - 0.8, size[1] - 0.8), "sensor")
        else:
            mark(model, (*center, level), (size[0] - 1.4, size[1] - 1.4), "sensor")
        if model.want(1):
            edge = (center[0] - size[0] * 0.4, center[1] - size[1] * 0.36)
            grove(model, [edge], room * 0.16, rng)
