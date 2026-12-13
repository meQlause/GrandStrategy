import math

import uk_energy_parts
from uk_geo import lathe
from uk_hub_regional import shed


def plant(model):
    model.panel((0, 0, 1), (224, 152, 2), "steel_bare")
    shed(model, (-56, -34, 2), (86, 52, 28))
    shed(model, (47, -39, 2), (96, 42, 16))
    if model.want(1):
        for east in range(-85, 86, 17):
            model.panel((east, 2, 6), (1.2, 8, 8), "metal_dark")
        for north in (0, 4):
            model.rod((-92, north, 11), (92, north, 11), 1.35, "canvas", True)
    if model.want(2):
        for east in range(-80, 81, 16):
            for north in (-12, 15):
                model.rod((east, 2, 11), (east, north, 11), 0.8, "metal_dark", True)
                model.rod((east, north, 11), (east, north, 2), 0.8, "metal_dark", True)


def thermal(model):
    plant(model)
    coal = model.name == "energy_coal"
    for east in (-75, -25, 25, 75):
        height = 95 if coal else 38
        if coal and east > 0:
            model.panel((east, 40, 19), (39, 44, 34), "rubber")
        else:
            model.panel((east, 40, 11), (38, 43, 18), "paint")
            model.rod((east, 40, 20), (east, 40, height), 9, "steel_bare", tip=5)
            if model.want(1):
                model.rod((east, 40, height), (east, 40, height + 0.5), 4.3, "metal_dark")
                for step in (5, 13):
                    model.rod(
                        (east, 40, height - step),
                        (east, 40, height - step + 4),
                        5.4 + step * 4 / (height - 20),
                        "canvas",
                    )
            if model.want(2):
                for side in (-1, 1):
                    for index in range(-3, 4):
                        model.panel((east + side * 15, 40 + index * 5, 21), (6, 4, 2), "metal_dark")


def fusion(model):
    plant(model)
    for east in (-52, 52):
        profile = [(0, 29), (23, 29), (34, 21), (35, 8), (22, 5)]
        model.add(lathe((east, 38, 2), (0, 0, 1), profile, model.seg() * 2), "paint")
        if model.want(1):
            model.rod((east, 38, 20), (east, 38, 23), 30, "glass")
        if model.want(2):
            for index in range(24):
                angle = index * math.tau / 24
                center = (east + 26 * math.cos(angle), 38 + 26 * math.sin(angle), 30)
                model.panel(center, (14, 2, 3), "canvas", rot=(0, 0.95, angle))


def geothermal(model):
    plant(model)
    for east in (-78, -26, 26, 78):
        for north in (24, 55):
            model.rod((east, north, 2), (east, north, 14), 13, "paint", tip=10)
            if model.want(1):
                model.rod((east, north, 14), (east, north, 16), 9, "metal_dark")
            if model.want(2):
                for index in range(5):
                    angle = index * math.tau / 5
                    model.panel(
                        (east + 4 * math.cos(angle), north + 4 * math.sin(angle), 16.5),
                        (8, 2, 1.2),
                        "steel_bare",
                        rot=(0, 0, angle),
                    )


def solar(model):
    model.panel((0, 0, 0.25), (180, 128, 0.5), "sensor")
    for east in (-59, 0, 59):
        for index in range(9):
            north = index * 13 - 52
            model.panel((east, north, 2.7), (53, 9, 0.6), "glass", rot=(0.32, 0, 0))
            if model.want(1):
                model.panel((east, north, 1.4), (48, 1, 2), "metal_dark")
                model.panel((east, north, 3.02), (53, 0.19, 0.18), "steel_bare", rot=(0.32, 0, 0))
            if model.want(2):
                for offset in range(-24, 25, 4):
                    model.panel((east + offset, north, 3), (0.14, 9, 0.17), "steel_bare", rot=(0.32, 0, 0))


def dam(model):
    for index in range(-6, 7):
        angle = index * 0.092
        east, north = math.sin(angle) * 280, (math.cos(angle) - 0.9) * 280
        model.panel((east, north, 43), (27, 22, 86), "steel_bare", rot=(0, 0, -angle))
        model.panel((east, north, 86.5), (26, 12, 1), "metal_dark", rot=(0, 0, -angle))
        if model.want(1):
            center = (east - 18 * math.sin(angle), north - 18 * math.cos(angle), 40)
            model.panel(center, (18, 4, 82), "glass", rot=(-0.21, 0, -angle))
            model.panel((east, north, 90), (8, 15, 8), "paint", rot=(0, 0, -angle))
        if model.want(2):
            for step in range(8):
                offset = 10 + step * 2.1
                center = (east - offset * math.sin(angle), north - offset * math.cos(angle), 78 - step * 10)
                model.panel(center, (19, 5, 2), "steel_bare", rot=(0, 0, -angle))


def hvdc(model):
    for side in (-1, 1):
        model.panel((0, side * 3, 24), (2, 2, 49), "metal_dark", rot=(side * 0.08, 0, 0))
    for height in (34, 46):
        model.panel((0, 0, height), (2, 28, 1.5), "steel_bare")
        for side in (-1, 1):
            count = (4, 10, 24, 36)[model.level["detail"]]
            for index in range(count):
                left = 180 * index / count
                right = 180 * (index + 1) / count

                def rise(pos, top=height):
                    return top - 12 * math.sin(math.pi * pos / 180)

                start = (left, side * 12, rise(left))
                end = (right, side * 12, rise(right))
                model.rod(start, end, 0.29, "metal_dark", True)
    if model.want(2):
        for index in range(10):
            for side in (-1, 1):
                model.panel((0, 0, 2.4 + index * 4.8), (1, 10 - index * 0.6, 0.8), "steel_bare", rot=(side * 0.6, 0, 0))


def build(model):
    builders = {
        "energy_coal": thermal,
        "energy_gas": thermal,
        "energy_geothermal": geothermal,
        "energy_fusion": fusion,
        "energy_dam": dam,
        "energy_solar": solar,
        "net_hvdc": hvdc,
    }
    if model.name == "energy_nuclear":
        from uk_sample_model import plant as nuclear

        nuclear(model)
    else:
        builders.get(model.name, uk_energy_parts.build)(model)

