import math

from uk_region_kit import bands, cottage, grove, lawn, mark, pagoda_roof, panes, trim, vents
from uk_region_west import rise
from uk_shapes import ball, between, hip, sheet, solid, turned, wrap


def east_asia(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park":
        lawn(model, spot, (room, room), rng, 7, room * 0.28)
        sheet(model, (east, north - room * 0.2, base + 0.14), (room * 0.5, room * 0.28), "glass", 0.3)
        if model.want(1):
            shrine(model, (east, north + room * 0.2, base), room * 0.3)
    elif role == "hall":
        pagoda(model, (east + room * 0.2, north + room * 0.16, base), room * 0.4, room * rise(tier, 1.0, 1.15, 1.3))
        if not model.sparse:
            shrine(model, (east - room * 0.22, north - room * 0.12, base), room * 0.42)
        if model.want(1):
            for side in (-1, 1):
                solid(model, (east, north + side * room * 0.47, base), (room * 0.94, 0.8, room * 0.09), "rubber")
            grove(
                model,
                [(east - room * 0.3, north + room * 0.3), (east + room * 0.32, north - room * 0.3)],
                room * 0.26,
                rng,
            )
    elif role == "crown":
        spire(model, spot, room)
    elif role == "tall":
        swing = rng.randrange(3)
        height = rise(tier, 18, 46, 92)
        lanes = (-0.3, 0, 0.3) if model.want(1) and model.thrift < 3 else (-0.24, 0.24)
        for index, lane in enumerate(lanes):
            size = (room * 0.8, room * 0.17, height * (0.84 + 0.12 * ((index * 2 + swing) % 3)))
            slab(model, (east, north + lane * room, base), size, index)
        level = base + height * 0.62
        if not model.sparse:
            solid(model, (east + room * 0.22, north, level), (room * 0.12, room * 0.62, room * 0.08), "canvas")
    elif role == "home":
        if tier == "small":
            for side in (-1, 1):
                size = (room * 0.72, room * 0.3, room * 0.2)
                house(model, (east, north + side * room * 0.26, base), size)
            grove(model, [(east + room * 0.38, north)], room * 0.3, rng)
        else:
            height = rise(tier, 8, 20, 40)
            for side in (-1, 1) if not model.sparse else (1,):
                size = (room * 0.26, room * 0.84, height * (1 if side > 0 else 0.8))
                slab(model, (east + side * room * 0.28, north, base), size, side)
            sheet(model, (east, north, base + 0.06), (room * 0.26, room * 0.84), "sensor")
            grove(
                model,
                [(east, north + step * room * 0.26) for step in ((-1, 0, 1) if model.want(1) else (0,))],
                room * 0.24,
                rng,
            )
    else:
        market(model, spot, room, tier, rng)


def slab(model, spot, size, index):
    east, north, base = spot
    solid(model, spot, size, "paint")
    bands(model, spot, size, max(4, int(size[2] / 4)), 4, "glass", 0.46)
    shade = "canvas" if index % 2 else "steel_bare"
    if size[0] > size[1]:
        panes(model, spot, (size[0] * 0.16, size[1] + 0.1, size[2]), shade)
    else:
        panes(model, spot, (size[1] * 0.16, size[0] + 0.1, size[2]), shade, True)
    if model.want(1) and model.thrift < 2:
        solid(model, (east, north, base + size[2]), (size[0] * 1.02, size[1] * 1.06, 1.2), "canvas")
        solid(model, (east, north, base + size[2]), (min(size[0], 6), min(size[1], 6), size[2] * 0.05 + 1.4), shade)
    else:
        sheet(model, (east, north, base + size[2] + 0.08), size[:2], "canvas")
    solid(
        model,
        (east, north, base),
        (
            (size[0] * 0.14, size[1] * 1.12, size[2] * 1.05)
            if size[0] > size[1]
            else (size[0] * 1.12, size[1] * 0.14, size[2] * 1.05)
        ),
        "canvas" if index % 2 else "steel_bare",
    )


def house(model, spot, size):
    solid(model, spot, size)
    pagoda_roof(
        model,
        (spot[0], spot[1], spot[2] + size[2]),
        (size[0] * 1.2, size[1] * 1.46, size[1] * 0.56),
        "canvas",
        0.9,
        0.8,
    )
    if model.want(1):
        trim(
            model, (spot[0], spot[1], spot[2] + size[2] * 0.2), (size[0] + 0.2, size[1] + 0.2, size[2] * 0.55), "rubber"
        )


def shrine(model, spot, room):
    east, north, base = spot
    solid(model, spot, (room * 1.3, room * 1.0, room * 0.14), "steel_bare")
    solid(model, (east, north, base + room * 0.14), (room * 0.92, room * 0.6, room * 0.34), "rubber")
    pagoda_roof(model, (east, north, base + room * 0.46), (room * 1.3, room * 0.98, room * 0.44), "canvas", 1.1, 0.7)
    if model.want(2):
        for index in range(-2, 3):
            for side in (-1, 1):
                solid(
                    model,
                    (east + index * room * 0.24, north + side * room * 0.4, base + room * 0.14),
                    (room * 0.05, room * 0.05, room * 0.36),
                    "paint",
                )


def pagoda(model, spot, room, height):
    east, north, base = spot
    tiers = 5 if model.want(1) else 2 if model.sparse else 3
    step = height * 0.86 / tiers
    for index in range(tiers):
        width = room * (0.74 - 0.38 * index / tiers)
        level = base + index * step
        solid(model, (east, north, level), (width, width, step * 0.62), "rubber")
        if model.want(2):
            trim(model, (east, north, level + step * 0.14), (width + 0.2, width + 0.2, step * 0.26), "paint")
        pagoda_roof(
            model, (east, north, level + step * 0.56), (width * 1.72, width * 1.72, step * 0.5), "canvas", 1.4, 0.4
        )
    solid(
        model, (east, north, base + height * 0.84), (room * 0.06, room * 0.06, height * 0.2), "steel_bare", 0, 0.4, True
    )


def market(model, spot, room, tier, rng):
    east, north, base = spot
    swing = rng.randrange(4)
    levels = rise(tier, 1, 1.5, 2.3)
    for index, (pos, lat) in enumerate(
        ((-0.24, -0.24), (0.24, 0.24), (-0.24, 0.24), (0.24, -0.24))[: 2 if model.sparse else 4]
    ):
        size = (room * 0.42, room * 0.4, (8 + 5 * ((index * 3 + swing) % 4)) * levels)
        place = (east + pos * room, north + lat * room, base)
        solid(model, place, size, "paint" if index % 3 else "steel_bare")
        bands(model, place, size, max(2, int(size[2] / 4)), 2, "glass", 0.5)
        vents(model, (place[0], place[1], base + size[2]), size, rng)
        if index % 2 and model.want(1):
            solid(
                model,
                (place[0] + size[0] * 0.5, place[1] - size[1] * 0.3, base + size[2] * 0.2),
                (room * 0.03, room * 0.09, size[2] * 0.7),
                "rubber",
            )
        if index == 0 and not model.sparse:
            solid(model, (place[0], place[1], base + size[2]), (size[0] * 0.8, size[1] * 0.5, room * 0.12), "rubber")


def spire(model, spot, room):
    east, north, base = spot
    for index in range(3):
        angle = math.tau * index / 3 + 0.3
        start = (east + room * 0.3 * math.cos(angle), north + room * 0.3 * math.sin(angle), base)
        if not model.sparse:
            between(model, start, (east, north, base + 78), (room * 0.09, room * 0.09), "paint")
    ball(model, (east, north, base + 40), room * 0.2, "rubber", None if model.want(1) else 5)
    ball(model, (east, north, base + 88), room * 0.135, "rubber", None if model.want(1) else 5)
    low = 0 if model.sparse else 60
    solid(
        model,
        (east, north, base + low),
        (room * (0.24 if low == 0 else 0.09), room * (0.24 if low == 0 else 0.09), 144 - low),
        "paint",
        0,
        0.08 if low == 0 else 0.2,
    )
    if model.want(1):
        for level, radius in ((40, 0.21), (88, 0.142)):
            turned(model, (east, north, base + level - 1.2), [(room * radius, 0), (room * radius, 2.4)], "glass")
        turned(model, spot, [(room * 0.42, 0), (room * 0.38, 7)], "glass")
        turned(model, (east, north, base + 7), [(room * 0.41, 0), (room * 0.3, 2.4)], "canvas")


def nusantara(model, role, spot, room, tier, rng):
    east, north, base = spot
    if role == "park" or (role == "crown"):
        plaza(model, spot, room, rise(tier, 20, 34, 74) if role == "crown" else rise(tier, 14, 26, 40), rng)
    elif role == "hall":
        mosque(model, spot, room, tier, rng)
    elif role == "tall":
        height = rise(tier, 14, 36, 78) * rng.uniform(0.85, 1.15)
        size = (room * 0.46, room * 0.4, height)
        place = (east - room * 0.12, north + room * 0.1, base)
        solid(model, place, size)
        bands(model, place, size, max(4, int(height / 4.6)), 4, "glass", 0.5)
        if model.want(1) and model.thrift < 4:
            for index in range(5 if model.want(2) else 3):
                level = base + height * (index + 1) / (6 if model.want(2) else 4)
                sheet(model, (place[0], place[1], level), (size[0] * 1.2, size[1] * 1.2), "sensor")
                wrap(model, (place[0], place[1], level - 0.7), (size[0] * 1.2, size[1] * 1.2, 0.7), "paint")
        crown = (size[0] * 1.24, size[1] * 1.3, size[0] * 0.7)
        if model.want(1):
            joglo(model, (place[0], place[1], base + height), crown)
        else:
            hip(model, (place[0], place[1], base + height), crown, "canvas", 0, 0)
        if model.want(1):
            cottage(
                model,
                (east + room * 0.29, north - room * 0.26, base),
                (room * 0.34, room * 0.32, room * 0.2),
                "canvas",
                0,
                0.6,
                "hip",
            )
        grove(
            model,
            [(east + room * 0.34, north + room * 0.3), (east - room * 0.32, north - room * 0.32)],
            room * 0.36,
            rng,
            "palm",
        )
    else:
        kampung(model, spot, room, tier, rng, role)


def joglo(model, spot, size, shade="canvas"):
    east, north, base = spot
    width, depth, high = size
    turned(
        model,
        spot,
        [(width * 0.72, 0), (width * 0.4, high * 0.28), (width * 0.36, high * 0.32), (width * 0.1, high * 0.95)],
        shade,
        4,
        depth / width,
        math.pi / 4,
    )


def kampung(model, spot, room, tier, rng, role):
    east, north, base = spot
    grid = 2 if tier == "small" or not model.want(1) or model.thrift > 3 else 3
    step = room / grid
    high = rise(tier, 4, 5.5, 9)
    for row in range(grid):
        for column in range(grid):
            place = (east + (column - (grid - 1) / 2) * step, north + (row - (grid - 1) / 2) * step, base)
            if (row == column == 1 and grid == 2) or (row > column and model.sparse and model.thrift > 3):
                mark(model, place, (step * 0.9, step * 0.9), "sensor")
                grove(model, [place[:2]], room * 0.34, rng, "palm")
                continue
            if row == column == 1:
                sheet(model, (place[0], place[1], base + 0.06), (step * 0.9, step * 0.9), "sensor")
                grove(model, [(place[0], place[1])], room * 0.34, rng, "palm")
                continue
            size = (step * 0.7, step * 0.62, high * (0.85 + 0.15 * ((row * 5 + column * 2) % 4)))
            shade = "canvas" if (row * 2 + column) % 4 else "rubber"
            solid(model, place, size)
            cover = (size[0] * 1.16, size[1] * 1.2, step * 0.62)
            if model.want(1) and model.thrift < 3:
                joglo(model, (place[0], place[1], base + size[2]), cover, shade)
            else:
                hip(model, (place[0], place[1], base + size[2]), cover, shade, 0, 0)
            trim(
                model,
                (place[0], place[1], base + size[2] * 0.35),
                (size[0] + 0.2, size[1] + 0.2, size[2] * 0.36),
                "glass",
            )
            if model.want(1):
                panes(model, place, (1.6, size[1] + 0.1, size[2] * 0.7), "rubber")


def mosque(model, spot, room, tier, rng):
    east, north, base = spot
    wide = room * 0.56
    solid(model, spot, (room * 0.7, room * 0.7, 0.9), "steel_bare")
    solid(model, (east, north, base + 0.9), (wide, wide, room * 0.17), "paint")
    trim(model, (east, north, base + 1.4), (wide + 0.2, wide + 0.2, room * 0.09), "glass")
    level = base + 0.9 + room * 0.16
    for index in range(3):
        size = wide * (1.24 - 0.36 * index)
        hip(model, (east, north, level), (size, size, room * 0.26), "canvas", 0, 0)
        level += room * 0.15
    solid(
        model, (east, north, level + room * 0.1), (room * 0.035, room * 0.035, room * 0.14), "steel_bare", 0, 0.2, True
    )
    post = (east + room * 0.38, north + room * 0.38, base)
    turned(model, post, [(room * 0.06, 0), (room * 0.05, room * 0.72)], "paint", 8 if model.want(1) else 5)
    hip(model, (post[0], post[1], base + room * 0.72), (room * 0.17, room * 0.17, room * 0.15), "canvas", 0, 0)
    grove(
        model,
        [
            (east - room * 0.4, north + room * 0.36),
            (east - room * 0.4, north - room * 0.38),
            (east + room * 0.4, north - room * 0.38),
        ],
        room * 0.36,
        rng,
        "palm",
    )


def plaza(model, spot, room, height, rng):
    east, north, base = spot
    sheet(model, (east, north, base + 0.05), (room * 0.98, room * 0.98), "sensor")
    for turn in (0, math.pi / 2):
        sheet(model, (east, north, base + 0.12 + turn * 0.05), (room * 0.98, room * 0.1), "steel_bare", turn)
    solid(model, spot, (room * 0.42, room * 0.42, height * 0.05), "steel_bare")
    turned(
        model,
        (east, north, base + height * 0.05),
        [(room * 0.05, 0), (room * 0.16, height * 0.09)],
        "paint",
        4,
        1,
        math.pi / 4,
    )
    solid(model, (east, north, base + height * 0.1), (room * 0.1, room * 0.1, height * 0.76), "paint", 0, 0.45)
    if model.want(1):
        solid(model, (east, north, base + height * 0.85), (room * 0.09, room * 0.09, height * 0.03), "steel_bare")
    turned(
        model,
        (east, north, base + height * 0.88),
        [(room * 0.02, 0), (room * 0.05, height * 0.04), (0, height * 0.13)],
        "canvas",
        6,
    )
    corners = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
    grove(
        model,
        [(east + a * room * 0.36, north + b * room * 0.36) for a, b in (corners if model.want(1) else corners[::2])],
        room * 0.33,
        rng,
        "palm",
    )
