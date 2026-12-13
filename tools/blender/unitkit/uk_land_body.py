import math

from uk_geo import loft, prism_xz
from uk_tank_gear import gear
from uk_tank_hull import hull


def armored(model):
    if model.name == "apc_wheeled":
        profile = [(-3.5, 0.55), (2.8, 0.55), (3.7, 1.25), (2, 2.06), (-3.6, 2.06)]
        model.add(prism_xz(profile, -1.16, 1.16))
        wheels(model, model.spec["axles"], 1.26, 0.58)
        for side in (-1, 1):
            model.panel((-0.35, side * 1.27, 1.56), (6.4, 0.49, 0.74))
            model.panel((-1.9, side * 1.526, 1.55), (0.76, 0.03, 0.4), team=True)
        roof = 2.06
        armor_details(model)
    else:
        hull(model)
        for side in (-1, 1):
            gear(model, side)
        roof = 1.92 if model.name == "ifv" else 1.56
        profile = [(-3.6, 1.39), (2.84, 1.39), (1.67, roof), (-3.36, roof)]
        model.add(prism_xz(profile, -1.51, 1.51))
    if model.want(1):
        deck(model, roof)
    return roof


def deck(model, roof):
    for side in (-1, 1):
        model.panel((-3, side * 0.52, roof + 0.025), (0.61, 0.96, 0.06))
        model.panel((1.31, side * 0.67, roof + 0.02), (0.59, 0.89, 0.05), "metal_dark")
        if model.want(2):
            for index in range(9):
                model.panel((1.06 + index * 0.063, side * 0.67, roof + 0.06), (0.035, 0.83, 0.04))
            for offset in (-0.31, 0.31):
                model.panel((-3.28, side * 0.52 + offset, roof + 0.07), (0.12, 0.15, 0.08), "metal_dark")


def wheels(model, axles, width, radius):
    for side in (-1, 1):
        inner = side * (width - 0.21)
        outer = side * (width + 0.21)
        for axle in axles:
            model.rod((axle, inner, radius), (axle, outer, radius), radius, "rubber")
            if model.want(1):
                rim = outer + side * 0.025
                model.rod((axle, outer, radius), (axle, rim, radius), radius * 0.61)
            if model.want(2):
                hub = rim + side * 0.05
                model.rod((axle, rim, radius), (axle, hub, radius), radius * 0.24, "metal_dark", True)
                for offset in (-0.21, 0.21):
                    model.panel((axle + offset, rim, radius), (0.06, 0.06, 0.06), "steel_bare")
                    model.panel((axle, rim, radius + offset), (0.06, 0.06, 0.06), "steel_bare")
                for index in range(10):
                    angle = index * 0.62832
                    pos = axle + math.cos(angle) * radius * 0.98
                    alt = radius + math.sin(angle) * radius * 0.98
                    model.panel((pos, side * width, alt), (0.038, 0.41, 0.08), "rubber", rot=(0, -angle, 0))


def cab(model, center, length, width, roof):
    nose = center + length / 2
    tail = nose - length
    profile = [(tail, 0.99), (nose, 0.99), (nose, roof - 0.83), (nose - 0.38, roof), (tail, roof)]
    model.add(prism_xz(profile, -width, width))
    model.panel((nose - 0.19, 0, roof - 0.39), (0.08, width * 1.84, 0.68), "glass", rot=(0, -0.43, 0))
    model.panel((center - 0.2, 0, roof + 0.02), (0.73, 1.06, 0.05), team=True)
    if model.want(1):
        model.panel((nose - 0.19, 0, roof - 0.39), (0.11, 0.08, 0.8), rot=(0, -0.43, 0))
        model.panel((nose, 0, roof - 1.04), (0.05, width, 0.3), "metal_dark")
        for side in (-1, 1):
            doors(model, center, side * width, roof)
            model.panel((nose, side * width * 0.78, roof - 1), (0.08, 0.26, 0.15), "steel_bare")
    if model.want(2):
        for index in range(6):
            model.panel((nose + 0.03, 0, roof - 0.91 - index * 0.05), (0.035, width, 0.02))


def doors(model, center, flank, roof):
    model.panel((center, flank, roof - 0.42), (1.14, 0.05, 0.61), "glass")
    model.panel((center, flank, roof - 1), (0.63, 0.055, 0.35), team=True)
    if model.want(2):
        model.panel((center - 0.48, flank, roof - 0.9), (0.19, 0.09, 0.05), "metal_dark")
        model.panel((center + 0.7, flank * 1.12, roof - 0.42), (0.09, 0.22, 0.34), "metal_dark")
        model.panel((center + 0.7, flank * 1.06, roof - 0.23), (0.04, 0.32, 0.04))
        model.panel((center, flank, 0.99), (1.2, 0.24, 0.06), "metal_dark")


def truck(model):
    scout = model.name == "recon_light"
    length = model.spec["length"]
    half = length / 2
    width = 1 if scout else 1.23
    model.panel((0, 0, 0.81), (length, width * 1.48, 0.48), "metal_dark")
    model.panel((0, 0, 1.19), (length, width * 2, 0.24))
    wheels(model, model.spec["axles"], width - 0.14, 0.48 if scout else 0.56)
    cab(model, -0.31 if scout else half - 1.16, 2.27, width, 2.28 if scout else 2.96)
    for side in (-1, 1):
        model.panel((half, side * width * 0.69, 0.84), (0.21, width * 0.67, 0.24))
        if model.want(2):
            model.panel((-half, side * width * 0.67, 0.94), (0.1, 0.3, 0.16), "sensor")
    if scout:
        model.panel((1.52, 0, 1.45), (1.55, 1.94, 0.36))
        model.panel((-1.82, 0, 1.57), (1.09, 1.94, 0.62), "canvas")
        if model.want(2):
            for index in range(9):
                model.panel((1.26 + index * 0.074, 0, 1.637), (0.041, 0.84, 0.032), "metal_dark")
            for side in (-1, 1):
                model.panel((-0.37, side, 1.9), (0.075, 0.08, 0.74))
                model.panel((-0.37, side * 0.78, 2.31), (1.65, 0.045, 0.07), "metal_dark")
        if model.want(1):
            model.rod((-0.8, 0.75, 2.26), (-0.8, 0.75, 3.31), 0.023, "metal_dark", True)
            model.rod((-2.29, 0, 1.54), (-2.58, 0, 1.54), 0.45, "rubber")
    elif model.name == "truck_logistics":
        cargo(model, half)


def cargo(model, half):
    model.panel((-1.25, 0, 1.68), (5.7, 2.46, 0.79))
    profile = [(-1.21, 2), (1.21, 2), (1.21, 3), (0.89, 3.31), (-0.89, 3.31), (-1.21, 3)]

    model.add(loft([[(pos, lat, alt) for lat, alt in profile] for pos in (-half, half - 2.5)]), "canvas")
    if model.want(1):
        for index in range(7):
            pos = -half + 0.12 + index * 0.91
            model.panel((pos, 0, 3.31), (0.068, 1.8, 0.04))
            for side in (-1, 1):
                model.panel((pos, 1.21 * side, 2.2), (0.07, 0.08, 1.63))
                model.panel((pos, 1.05 * side, 3.15), (0.07, 0.48, 0.05), rot=(-0.77 * side, 0, 0))


def armor_details(model):
    if not model.want(1):
        return
    for side in (-1, 1):
        model.panel((2.97, side * 1.36, 1.61), (0.26, 0.32, 0.2), "metal_dark")
        model.panel((3.107, side * 1.36, 1.61), (0.032, 0.22, 0.109), "steel_bare")
        model.panel((2.336, side * 0.651, 1.925), (0.211, 0.479, 0.119), "metal_dark", rot=(0, 0.44, 0))
        model.panel((2.413, side * 0.651, 1.928), (0.119, 0.378, 0.086), "sensor", rot=(0, 0.44, 0))
        if model.want(2):
            for index in range(7):
                pos = -3.32 + 0.924 * index
                model.panel((pos, side * 1.523, 1.58), (0.019, 0.026, 0.66), "metal_dark")
                model.panel((pos + 0.35, side * 1.41, 1.949), (0.298, 0.062, 0.048), "metal_dark")
            model.panel((3.441, side * 0.866, 1.411), (0.21, 0.24, 0.13), "metal_dark", rot=(0, 0.44, 0))
            model.rod((-2.62, side * 1.064, 2.061), (-0.507, side * 1.064, 2.061), 0.062, "canvas")
