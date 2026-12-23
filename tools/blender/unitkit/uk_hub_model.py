import math

from uk_hub_airport import airport_hub, paving
from uk_hub_regional import airport_regional, harbour_fishing, port_oil
from uk_props import lorry
from uk_shapes import gable, solid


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
    colors = ("canvas", "glass", "paint", "rubber", "sensor")
    for column in range(6):
        for row in range(2):
            east = column * 50 - 125
            north = row * 42 - 22
            seed = column * 3 + row * 2
            if model.want(2):
                stacks(model, east, north, column + row * 3)
            elif model.want(1):
                for lane in (-1, 1):
                    for half in (-1, 1):
                        height = 5.2 + 2.6 * ((seed + lane + half) % 4)
                        shade = colors[(seed + lane + half * 2) % 5]
                        solid(model, (east + half * 10, north + lane * 7, 3), (19, 12.4, height), shade)
            else:
                height = 7 + 2.6 * (seed % 3)
                solid(model, (east, north, 3), (40, 27, height), colors[seed % 5])


def stacks(model, east, north, seed):
    colors = ("paint", "canvas", "rubber", "glass", "sensor")
    for column in range(3):
        for row in range(6):
            value = (seed * 31 + column * 7 + row * 13) % 23
            height = 2.6 * (2 + value % 4)
            spot = (east + (column - 1) * 13.2, north + (row - 2.5) * 4.9, 3)
            solid(model, spot, (12.4, 4, height), colors[value % len(colors)])


def stacker(model, east, north):
    for side in (-1, 1):
        for post in (-1, 1) if model.want(1) else (0,):
            solid(model, (east + post * 5, north + side * 17.5, 3), (2 if post else 8, 2, 20), "canvas")
    for post in (-1, 1) if model.want(1) else (0,):
        solid(model, (east + post * 5, north, 22), (2.4 if post else 8, 38, 2.6), "canvas")
    if model.want(1):
        solid(model, (east, north + 6, 19), (9, 7, 4), "paint")


def port_container(model):
    solid(model, (0, 0, 0), (model.spec["length"], model.spec["width"], 3), "steel_bare")
    if not model.want(1):
        solid(model, (0, -72, 3), (308, 24, 13), "paint")
        gable(model, (0, -72, 16), (310, 26, 5), "metal_dark")
    for east in (-108, 0, 108) if model.want(1) else ():
        solid(model, (east, -72, 3), (92, 24, 13), "paint")
        gable(model, (east, -72, 16), (94, 26, 5), "metal_dark")
        if model.want(1):
            for index in range(-4, 5) if model.want(2) else (0,):
                run = 6 if model.want(2) else 80
                solid(model, (east + index * 9.4, -59.8, 3), (run, 1, 8), "glass")
    paving(model, (-156, 156, 42, 88), "metal_dark", False, 3.3)
    paving(model, (-156, 156, -4, 2), "metal_dark", False, 3.3)
    paving(model, (-156, 156, -56, -46), "metal_dark", False, 3.3)
    if model.want(2):
        for east in range(-150, 151, 20):
            model.panel((east, 90.5, 1.5), (4, 1, 3), "metal_dark")
    if model.want(1):
        for index in range(8 if model.want(2) else 4):
            lorry(
                model,
                (-136 + index * (36 if model.want(2) else 72), -51, 3.4),
                16,
                0,
                ("canvas", "glass", "sensor")[index % 3],
            )
        for north in (54, 82):
            paving(model, (-156, 156, north - 1, north + 1), "steel_bare", False, 3.7)
    yard(model)
    for east, north in (
        ((-125, -22), (25, -22), (-25, 20), (125, 20))
        if model.want(2)
        else ((-125, -22), (125, 20))[: 2 * model.want(1)]
    ):
        stacker(model, east, north)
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
