import math

import uk_geo


def hall(model, location, size, marked=False):
    east, north, base = location
    length, width, height = size
    roof = base + height
    ridge = roof + width * 0.12
    model.panel((east, north, base + height / 2), size, "canvas")
    profile = [(east - length * 0.52, roof), (east + length * 0.52, roof), (east, ridge)]
    model.add(uk_geo.prism_xz(profile, north - width * 0.52, north + width * 0.52))
    slope = math.atan2(ridge - roof, length * 0.52)
    if marked:
        center = (east + length * 0.26, north, (ridge + roof) / 2 + 0.16)
        model.panel(center, (length * 0.32, width * 0.58, 0.22), team=True, rot=(0, slope, 0))
    if model.want(1):
        model.panel((east, north - width / 2, base + height * 0.4), (length * 0.64, 0.28, height * 0.8), "metal_dark")
        model.panel((east, north, ridge + 0.04), (0.42, width * 1.05, 0.18), "steel_bare")
        for side in (-1, 1):
            model.panel((east + side * length / 2, north, roof - 1.45), (0.24, width * 0.78, 1), "glass")
    if model.want(2):
        for side in (-1, 1):
            for step in range(-4, 5):
                center = (east + side * length * 0.26, north + step * width * 0.115, (ridge + roof) / 2)
                model.panel(center, (length * 0.52 / math.cos(slope), 0.16, 0.15), rot=(0, side * slope, 0))
            for step in range(-3, 4):
                center = (east + side * length / 2, north + step * width * 0.13, base + height / 2)
                model.panel(center, (0.4, 0.32, height), "paint")
        for step in range(1, 6):
            model.panel(
                (east, north - width / 2 - 0.15, base + height * step * 0.134), (length * 0.64, 0.1, 0.09), "steel_bare"
            )


def cabin(model, location, size, marked=False):
    east, north, base = location
    length, width, height = size
    roof = base + height
    model.panel((east, north, base + height / 2), size)
    model.panel((east, north, roof), (length + 0.5, width + 0.5, 0.42), "metal_dark")
    if marked:
        model.panel((east, north, roof + 0.3), (length * 0.49, width * 0.56, 0.22), team=True)
    if model.want(1):
        model.panel((east, north - width / 2, base + 1.4), (2.2, 0.3, 2.8), "metal_dark")
        for side in (-1, 1):
            model.panel((east, north + side * width / 2, roof - 1.8), (length * 0.87, 0.24, 1.25), "glass")
            model.panel((east + side * length / 2, north, roof - 1.8), (0.24, width * 0.75, 1.25), "glass")
    if model.want(2):
        for side in (-1, 1):
            for step in range(-3, 4):
                model.panel(
                    (east + step * length * 0.12, north + side * width / 2, roof - 1.8), (0.26, 0.45, 1.5), "steel_bare"
                )
            offset = east + side * length * 0.38
            model.panel((offset, north, roof + 0.6), (1.8, 3.4, 0.8), "steel_bare")
            for step in (-0.8, 0.8):
                model.rod((offset, north + step, roof + 1), (offset, north + step, roof + 1.16), 0.6, "rubber", True)


def tower(model, location, height):
    east, north, base = location
    top = base + height
    model.panel((east, north, base + height / 2), (4, 4, height))
    model.rod((east, north, top), (east, north, top + 3), 3.8, "glass", tip=4.7)
    model.panel((east, north, top + 3.2), (9.5, 9.5, 0.45), team=True)
    if model.want(1):
        model.panel((east, north, top), (10, 10, 0.65), "metal_dark")
        model.rod((east, north, top + 3.4), (east, north, top + 7), 0.16, "steel_bare", True)
    if model.want(2):
        for index in range(12):
            angle = index * math.pi / 6
            start = (east + 3.8 * math.cos(angle), north + 3.8 * math.sin(angle), top)
            end = (east + 4.7 * math.cos(angle), north + 4.7 * math.sin(angle), top + 3)
            model.rod(start, end, 0.15, "paint", True)
        for step in range(3, int(height), 3):
            model.panel((east, north, base + step), (4.2, 4.2, 0.45), "glass")


def perimeter(model, size, base):
    length, width = (value / 2 - 1 for value in size)
    for side in (-1, 1):
        model.panel((0, side * width, base + 1), (length * 2, 0.45, 2), "canvas")
        for half in (-1, 1):
            center = (side * length, half * (width + 4) / 2, base + 1)
            model.panel(center, (0.45, width - 4, 2), "canvas")
    if model.want(2):
        for side in (-1, 1):
            for index in range(-9, 10):
                model.panel((index * length / 9, side * width, base + 1.2), (0.65, 0.66, 2.4), "paint")
                if abs(index * width / 9) >= 4:
                    model.panel((side * length, index * width / 9, base + 1.2), (0.65, 0.66, 2.4), "paint")
