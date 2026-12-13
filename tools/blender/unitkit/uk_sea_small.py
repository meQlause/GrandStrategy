import math

from uk_geo import loft
from uk_sea_parts import block, deck_boxes, dimensions, hull


def landing_craft(model):
    length, beam, deck = dimensions(model)
    hull(model, [(-0.5, 0.44), (-0.43, 0.5), (0.39, 0.5), (0.5, 0.445)], beam, deck)
    model.panel((0.46 * length, 0, deck + 0.63), (0.28, 0.86 * beam, 1.66), rot=(0, 0.4, 0))
    model.panel((0.466 * length, 0, deck + 0.63), (0.1, 0.49 * beam, 0.88), team=True, rot=(0, 0.4, 0))
    block(model, (-0.35 * length, 0, deck), (6.4, 6.8, 2.1), 0.92)
    model.panel((-10, 0, deck + 2.52), (5.1, 5.7, 0.88), "glass")
    model.panel((-10, 0, deck + 3.02), (5.6, 6.4, 0.18))
    model.panel((-9, 0, deck + 3.14), (2.38, 4.9, 0.09), team=True)
    model.rod((-11.7, 0, deck + 3), (-11.7, 0, deck + 6), 0.14, "metal_dark")
    for side in (-1, 1):
        model.panel((2.98, side * 3.37, deck + 0.62), (20.56, 0.98, 1.42))
        model.panel((3, side * 3.87, deck + 0.53), (4.7, 0.05, 0.87), team=True)
        if model.want(1):
            craft_detail(model, side)


def craft_detail(model, side):
    deck = model.spec["deck"]
    model.panel((3, side * 2.43, deck + 0.02), (19, 0.14, 0.06), "steel_bare")
    for index in range(-3, 4):
        pos = 3 + index * 2.68
        model.panel((pos, side * 2.86, deck + 0.62), (0.21, 0.22, 1.39), "metal_dark")
        model.panel((-10 + index * 0.76, side * 2.87, deck + 2.52), (0.12, 0.11, 0.94))
        if model.want(2):
            model.rod((pos, side * 3.88, deck + 0.31), (pos, side * 3.88, deck + 0.67), 0.34, "rubber")
            deck_boxes(model, (pos, side * 3.4, deck + 1.33), (1, 0.69, 0.17))
            model.panel((-10 + 2.56 * side, index * 0.88, deck + 2.52), (0.13, 0.13, 0.94))
    if model.want(2):
        for index in range(-6, 7):
            model.panel((3 + index * 1.51, side * 1.15, deck + 0.01), (0.084, 2.24, 0.056), "canvas")


def submarine(model):
    length, beam, deck = dimensions(model)
    stations = [
        (-0.5, 0.042),
        (-0.45, 0.15),
        (-0.3, 0.412),
        (-0.18, 0.49),
        (0.278, 0.5),
        (0.425, 0.437),
        (0.47, 0.316),
        (0.493, 0.169),
        (0.5, 0.037),
    ]
    count = model.seg() * 2
    angles = [index * math.pi / count for index in range(count + 1)]
    model.add(
        loft(
            [
                [(pos * length, span * beam * math.cos(angle), span * 2 * deck * math.sin(angle)) for angle in angles]
                for pos, span in stations
            ]
        ),
        "metal_dark",
    )
    block(model, (0.112 * length, 0, deck - 0.31), (13, 3.72, 6.48), 0.67)
    model.panel((12, 0, deck + 6.21), (6.6, 2.16, 0.14), team=True)
    model.panel((-45, 0, 1.45), (4, 11, 0.39), "metal_dark")
    block(model, (-45, 0, 1.43), (5.96, 1.18, 4.46), 0.49)
    for side in (-1, 1):
        model.panel((12, side * 1.51, deck + 3.13), (6.9, 0.13, 2.64), team=True, rot=(side * 0.095, 0, 0))
    if model.want(1):
        sub_detail(model)


def sub_detail(model):
    deck = model.spec["deck"]
    for index in range(3):
        pos = 8.74 + 1.13 * index
        model.rod((pos, 0, deck + 6), (pos, 0, deck + 9 + index), 0.21, "steel_bare")
    for pos in [-12, 0, 23, 29]:
        model.rod((pos, 0, deck - 0.41), (pos, 0, deck + 0.13), 1.16, "paint")
        if model.want(2):
            model.rod((pos, 0, deck + 0.11), (pos, 0, deck + 0.19), 0.92, "metal_dark")
            for index in range(12):
                angle = math.tau * index / 12
                model.panel((pos + math.cos(angle), math.sin(angle), deck + 0.16), (0.087, 0.087, 0.093), "steel_bare")
    if model.want(2):
        for side in (-1, 1):
            for index in range(-8, 14):
                model.panel((index * 2, 5.82 * side, 1.08), (0.86, 0.36, 0.31), "rubber")
