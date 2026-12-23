import math

from uk_hub_airport import control, hangar, paving, roof, runway
from uk_props import aircraft, boat, lorry
from uk_shapes import between, gable, heap, sheet, solid, turned, wrap


def airport_regional(model):
    end = model.spec["length"] / 2
    axis = model.spec["width"] / 2
    paving(model, (-end, end, -axis, axis), "sensor")
    runway(model, end - 20, 44 - axis, 36)
    paving(model, (50 - end, end - 50, 124 - axis, 152 - axis), "metal_dark", False, 1.8)
    for east in (70 - end, -230, 230, end - 70):
        paving(model, (east - 16, east + 16, 60 - axis, 130 - axis), "metal_dark", False, 1.4)
    paving(model, (-470, 520, 148 - axis, axis - 6), "steel_bare", False, 1.6)
    solid(model, (20, 146, 0), (340, 58, 24), "glass")
    roof(model, (20, 146, 24), (366, 76), 13)
    if model.want(2):
        for index in range(-8, 9):
            solid(model, (20 + index * 20, 117, 0), (3.4, 4, 24), "paint")
    hangar(model, -370, 116, 0.95)
    control(model, (300, 142, 0), 1.15)
    stands = (-110, -10, 90, 190) if model.want(1) else (-90, 40, 170)
    for index, east in enumerate(stands):
        aircraft(model, (east, 70, 2), 78, math.pi / 2, "canvas" if index % 2 else "glass")
        if model.want(1):
            model.panel((east + 18, 110, 9), (6, 24, 6), "paint")
    aircraft(model, (-470, 44 - axis, 3), 86, 0)
    aircraft(model, (-300, 18, 2), 58, 0.6, "glass")
    if model.want(1):
        for index in range(3):
            turned(model, (400 + index * 38, 150, 1.6), [(14, 0), (14, 17), (0, 22)], "paint")
        sheet(model, (440, 90, 1.9), (130, 56), "metal_dark")
    if model.want(2):
        for row in range(3):
            for column in range(9):
                shade = ("paint", "canvas", "glass")[(row * 2 + column) % 3]
                solid(model, (386 + column * 13, 72 + row * 18, 1.9), (6, 11, 4.4), shade)


def quay(model, material="steel_bare"):
    solid(model, (0, 0, 0), (model.spec["length"], model.spec["width"], 3), material)


def port_oil(model):
    quay(model)
    for side in (-1, 1):
        for lane, east in enumerate((45, 104)):
            for north in (-36, 24):
                sheet(model, (side * east, north, 3.3), (55, 55), "rubber")
                tank(model, (side * east, north, 3.3), 22 - lane * 3, lane)
    lines = (-6, -2, 2, 6) if model.want(2) else (-5, 0, 5) if model.want(1) else (0,)
    for lane in lines:
        width = 2 if model.want(1) else 9
        solid(model, (lane, 34, 5), (width, 160 if lane else 178, 2), "canvas")
    solid(model, (0, 116, 4), (196, 4, 2.4), "canvas")
    solid(model, (0, 88, 0), (20, 44, 2.6), "steel_bare")
    solid(model, (0, 120, 0), (188, 17, 3), "steel_bare")
    for side in (-1, 1):
        for east in (26, 52) if model.want(1) else (40,):
            arm(model, side * east)
        for east in (102, 134):
            solid(model, (side * east, 121, 0), (13, 13, 7), "metal_dark")
        between(model, (side * 104, 121, 4), (side * 130, 121, 4), (4, 1), "steel_bare")
    solid(model, (0, -50, 3), (24, 22, 11), "paint")
    solid(model, (0, -50, 14), (26, 24, 1.6), "canvas")
    if model.want(1):
        wrap(model, (0, -50, 7), (24.8, 22.8, 3.6), "glass")
        for index in range(2):
            lorry(model, (-9 + index * 18, -26, 3), 14, math.pi / 2, "canvas")


def arm(model, east):
    model.rod((east, 122, 3), (east, 122, 26), 2, "paint", True)
    between(model, (east, 122, 25), (east, 138, 34), (2, 2), "paint")
    between(model, (east, 138, 34), (east, 144, 14), (1.7, 1.7), "glass")


def tank(model, spot, radius, lane):
    count = None if model.want(1) else 7
    turned(model, spot, [(radius, 0), (radius, 19), (0, 22.6)], "paint", count)
    if model.want(1):
        turned(model, (*spot[:2], spot[2] + 14), [(radius + 0.4, 0), (radius + 0.4, 3)], "glass" if lane else "canvas")
    if model.want(2):
        turned(model, (*spot[:2], spot[2] + 21.6), [(2.6, 0), (2.6, 2.4)], "metal_dark")
        for index in range(7):
            angle = -1.9 + index * 0.2
            step = (
                spot[0] + (radius + 0.6) * math.cos(angle),
                spot[1] + (radius + 0.6) * math.sin(angle),
                5 + index * 2.6,
            )
            solid(model, step, (3.4, 2, 1), "metal_dark", angle + math.pi / 2)


def harbour_fishing(model):
    length, width = model.spec["length"], model.spec["width"]
    solid(model, (0, -20, 0), (length, width - 40, 2.4), "steel_bare")
    for index, east in enumerate((-44, -14)):
        solid(model, (east, -26, 2.4), (25, 16, 7), "paint")
        gable(model, (east, -26, 9.4), (27, 19, 6), "canvas" if index else "glass")
        if model.want(1):
            solid(model, (east, -17.8, 2.4), (15, 0.8, 5), "metal_dark")
    solid(model, (14, -25, 2.4), (22, 15, 11), "paint")
    solid(model, (14, -25, 13.4), (24, 17, 1.2), "canvas")
    turned(model, (31, -26, 2.4), [(4.4, 0), (4.4, 14), (0, 18)], "paint")
    lighthouse(model, (52, -10, 2.4))
    for east in (-46, -12, 22):
        solid(model, (east, 18.8, 1.2), (5, 38, 1.6), "rubber")
        if model.want(1):
            for north in (6, 16, 26, 36):
                for side in (-1, 1):
                    solid(model, (east + side * 2.4, north, 0), (1, 1, 3.6), "metal_dark")
    fleet = [(-37, 10, "glass"), (-37, 27, "canvas"), (-21, 19, "metal_dark"), (-3, 10, "canvas"), (-3, 28, "glass")]
    fleet += [(13, 20, "canvas"), (31, 12, "glass"), (31, 29, "metal_dark")]
    for index, (east, north, hull) in enumerate(fleet if model.want(1) else fleet[::2]):
        boat(model, (east, north, 0), 17, math.pi / 2, hull)
    solid(model, (55, 32, 0), (8, 50, 3.4), "metal_dark")
    if model.want(1):
        for index in range(6):
            heap(model, (-52 + index * 9, -6, 2.4), (6, 4, 2), "canvas" if index % 2 else "glass")
        lorry(model, (18, -8, 2.4), 10, 0, "paint")
    if model.want(2):
        for index in range(14):
            shade = ("canvas", "glass", "paint")[index % 3]
            solid(model, (2 + index % 5 * 2.6, -12 + index // 5 * 2.6, 2.4), (2, 2, 1.8), shade)


def lighthouse(model, spot):
    east, north, base = spot
    count = 5 if model.want(1) else 3
    for index in range(count):
        low, top = 22 * index / count, 22 * (index + 1) / count
        wide = (3.4 - low * 0.06, 3.4 - top * 0.06)
        turned(model, (east, north, base), [(wide[0], low), (wide[1], top)], "paint" if index % 2 else "canvas")
    turned(model, (east, north, base + 22), [(1.7, 0), (1.7, 3)], "glass")
    turned(model, (east, north, base + 25), [(2.6, 0), (0, 2.8)], "canvas")
