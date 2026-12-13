import math

from uk_hub_airport import airport_hub
from uk_hub_regional import airport_regional, harbour_fishing, port_oil


def crane(model, east, suffix):
    model.part("gantry_crane" + suffix, (east, 68, 3))
    for side in (-1, 1):
        offset = east + side * 10
        for north in (54, 82):
            model.panel((offset, north, 25), (3, 3, 44), "canvas")
            if model.want(1):
                model.panel((offset, north, 5), (11, 4, 4), "metal_dark")
        if model.want(1):
            model.panel((offset, 68, 23), (2, 31, 3), "canvas")
            model.panel((offset, 82, 61), (2.8, 3, 28), "canvas")
            for north in (29, 131):
                cable = ((82 + north) / 2, math.hypot(north - 82, 26), math.atan2(-26, north - 82))
                model.panel((offset, cable[0], 62), (0.9, cable[1], 0.9), "metal_dark", rot=(cable[2], 0, 0))
    model.panel((east, 81, 47), (23, 110, 4), "canvas")
    if model.want(1):
        model.panel((east, 39, 53), (16, 18, 8), "paint")
        model.panel((east, 39, 57.2), (9, 10, 0.6), "steel_bare", True)
    if model.want(2):
        truss(model, east)
    trolley(model, east, suffix)


def truss(model, east):
    for side in (-1, 1):
        offset = east + side * 10
        model.panel((offset, 81, 54), (1, 110, 1), "canvas")
        for index in range(18):
            angle = (-1 if index % 2 else 1) * 0.72
            model.panel((offset, 30 + index * 6, 51.5), (1, 8, 0.9), "canvas", rot=(angle, 0, 0))
        for north in (54, 82):
            model.panel((east, north, 25), (22, 2, 2), "canvas")
            model.panel((east, north, 35), (28, 1.2, 1.4), "canvas", rot=(0, side * 0.79, 0))


def trolley(model, east, suffix):
    north = 108 if not suffix else 68
    model.part("trolley" + suffix, (east, north, 45))
    model.panel((east, north, 43), (17, 8, 4), "metal_dark")
    if model.want(1):
        model.panel((east + 8, north, 40), (4, 5, 5), "glass")
    model.part("spreader" + suffix, (east, north, 22))
    model.panel((east, north, 21), (13, 3, 2), "paint")
    for side in (-1, 1):
        model.panel((east + side * 5, north, 31.5), (0.48, 0.48, 19), "metal_dark")


def yard(model):
    colors = ("canvas", "glass", "paint", "rubber", "steel_bare")
    for column in range(6):
        for row in range(2):
            east = column * 49 - 122.5
            north = row * 40 - 28
            colour = colors[(column * 3 + row) % len(colors)]
            if not model.want(1):
                if column % 2 == 0:
                    model.panel((east + 24.5, north, 7), (87, 21, 8), colour)
            elif not model.want(2):
                for lane in (-6, 6):
                    material = colour if lane < 0 else colors[(column + row) % len(colors)]
                    height = 7.8 if lane < 0 else 10.4
                    model.panel((east, north + lane, 3 + height / 2), (38, 10, height), material)
            else:
                stacks(model, east, north, column + row * 3)


def stacks(model, east, north, seed):
    colors = ("paint", "canvas", "rubber", "glass", "steel_bare")
    for column in range(3):
        for row in range(6):
            value = (seed * 31 + column * 7 + row * 13) % 23
            if value < 2:
                continue
            height = 2.6 * (2 + value % 4)
            center = (east + (column - 1) * 12.9, north + (row - 2.5) * 3.4, 3 + height / 2)
            model.panel(center, (12.2, 2.5, height), colors[value % len(colors)])


def port_container(model):
    model.panel((0, 0, 1.5), (model.spec["length"], model.spec["width"], 3), "steel_bare")
    for east in (-108, 0, 108):
        model.panel((east, -70, 10), (92, 26, 14), "paint")
        model.panel((east, -70, 18), (94, 28, 2), "canvas")
        if model.want(1):
            model.panel((east, -57, 10), (82, 1, 8), "metal_dark")
    if model.want(1):
        for east in range(-150, 151, 20):
            model.panel((east, 90.5, 1.5), (4, 1, 3), "metal_dark")
    yard(model)
    crane(model, -72, "")
    crane(model, 72, "_2")


def build(model):
    {
        "airport_hub": airport_hub,
        "port_container": port_container,
        "airport_regional": airport_regional,
        "harbour_fishing": harbour_fishing,
        "port_oil": port_oil,
    }[model.name](model)
