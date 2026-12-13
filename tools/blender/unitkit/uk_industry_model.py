import math

from uk_geo import lathe, loft
from uk_hub_regional import shed, tank


def factory(model):
    chip = model.name == "ind_chip_fab"
    for east in (-61, 0, 61):
        shed(model, (east, 18, 3), (52, 85, 23))
        if chip:
            model.panel((east, 18, 27), (48, 80, 2), "steel_bare")
        else:
            model.rod((east, 42, 26), (east, 42, 52), 5, "metal_dark", tip=4)
        if model.want(1):
            for north in (-9, 8, 25):
                model.panel((east, north, 29), (40, 8, 5), "glass")
        if model.want(2):
            equipment(model, east, chip)
    shed(model, (0, -50, 3), (100, 24, 11))
    if chip:
        model.panel((0, -62, 10), (98, 2, 5), "glass")
        model.panel((0, -63, 10), (16, 1, 6), "steel_bare", True)


def equipment(model, east, chip):
    if chip:
        for offset in range(-15, 16, 10):
            for north in (-9, 8, 25):
                model.rod((east + offset, north, 31.5), (east + offset, north, 32.2), 3.5, "metal_dark")
    else:
        for offset in range(-20, 21, 5):
            for side in (-1, 1):
                model.panel((east + offset, 18 + side * 42.5, 14), (1.5, 1.5, 22), "paint")
        for height in (38, 47):
            model.rod((east, 42, height), (east, 42, height + 2), 4.75, "canvas")


def refinery(model):
    for east in (-60, 0, 60):
        tank(model, east, -37)
        for north in (11, 49):
            height = 51 if north == 11 else 72
            model.rod((east, north, 3), (east, north, height), 9, "paint")
            if model.want(1):
                model.rod((east, north, height), (east, north, height + 5), 9, "canvas", tip=3)
                for step in (20, 38):
                    model.rod((east, north, step), (east, north, step + 2), 11, "metal_dark")
            if model.want(2):
                for step in range(8, height, 5):
                    model.rod((east, north, step), (east, north, step + 0.6), 9.5, "steel_bare")
                for side in (-1, 1):
                    model.rod((east + side * 10, north, 3), (east + side * 10, north, height), 0.8, "canvas", True)
    if model.want(1):
        for north in (-9, -5, 32):
            model.rod((-72, north, 10), (72, north, 10), 1.3, "metal_dark", True)


def steel(model):
    shed(model, (0, -37, 3), (167, 48, 26))
    for east in (-62, 0, 62):
        profile = [(0, 13), (27, 19), (47, 11), (59, 9), (64, 4)]
        model.add(lathe((east, 28, 3), (0, 0, 1), profile, model.seg()), "rubber")
        model.rod((east + 21, 48, 3), (east + 21, 48, 85), 5, "metal_dark")
        if model.want(1):
            for height, radius in ((25, 19), (45, 14), (59, 10)):
                model.rod((east, 28, height), (east, 28, height + 2), radius + 1, "steel_bare")
            model.rod((east, 28, 65), (east + 21, 48, 70), 3, "canvas")
        if model.want(2):
            for index in range(16):
                angle = index * math.tau / 16
                model.panel((east + 17 * math.cos(angle), 28 + 17 * math.sin(angle), 14), (2, 2, 22), "metal_dark")
            for height in range(22, 86, 7):
                model.rod((east + 21, 48, height), (east + 21, 48, height + 2), 5.2, "canvas")


def pit(model):
    count = (8, 14, 32, 40)[model.level["detail"]]
    model.rod((0, 0, 0), (0, 0, 1), 39, "glass")
    for step in range(5):
        inner = 32 + step * 12
        height = step * 5 + 1
        profile = [(inner, height - 0.25), (inner + 5, height + 5), (inner + 12, height + 5), (inner + 12, 0)]
        rings = []
        for radius, level in profile:
            ring = []
            for index in range(count):
                angle = index * math.tau / count
                scale = radius * (1 + 0.06 * math.cos(angle * 3) + 0.05 * math.sin(angle * 5))
                ring.append((scale * math.cos(angle), scale * 0.74 * math.sin(angle), level))
            rings.append(ring)
        verts, faces = loft(rings, cap=False)
        for index in range(count):
            other = (index + 1) % count
            faces.append((index, other, 3 * count + other, 3 * count + index))
        model.add((verts, faces), "rubber" if step % 2 else "paint")
    if model.want(1):
        shed(model, (-90, -67, 0), (25, 13, 8))


def shaft(model):
    shed(model, (-58, -4, 3), (53, 100, 14))
    shed(model, (43, 43, 3), (78, 32, 15))
    for east in (-7, 19):
        for side in (-1, 1):
            model.panel((east, -15 + side * 14, 32), (3, 3, 65), "metal_dark", rot=(side * 0.37, 0, 0))
        model.rod((east - 2, -15, 62), (east + 2, -15, 62), 10, "canvas")
        if model.want(1):
            for side in (-1, 1):
                model.rod((east + side * 2, -15, 62), (east + side * 2.4, -15, 62), 8, "metal_dark")
            for height in range(10, 58, 8):
                model.panel((east, -15, height), (3, 53 - height * 0.77, 1), "steel_bare")
        if model.want(2) and east < 0:
            for side in (-1, 1):
                for height in range(12, 55, 5):
                    model.panel((6, -15 + side * (26 - height * 0.38), height), (27, 1, 1), "canvas")
                    model.panel(
                        (6, -15 + side * (26 - height * 0.38), height), (27, 1, 1), "metal_dark", rot=(0, 0.19, 0)
                    )
    model.panel((6, -15, 55), (32, 17, 2), "canvas")


def build(model):
    if model.name == "ind_open_pit":
        pit(model)
        return
    model.panel((0, 0, 1.5), (190, 142, 3), "steel_bare")
    {
        "ind_factory": factory,
        "ind_chip_fab": factory,
        "ind_refinery": refinery,
        "ind_steel_mill": steel,
        "ind_mine_shaft": shaft,
    }[model.name](model)
