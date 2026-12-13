import math

from uk_air_model import fuselage
from uk_geo import prism_xz


def propeller(model, name, pivot, span, count):
    model.part(name, pivot)
    pos, lat, alt = pivot
    main = name == "rotor_main"
    tail = name == "rotor_tail"
    axis = (0, 0, 1) if main else (0, 1, 0) if tail else (1, 0, 0)
    end = tuple(start + normal * span * 0.061 for start, normal in zip(pivot, axis))
    model.rod(pivot, end, span * 0.061, "metal_dark", True)
    for index in range(count):
        angle = math.tau * index / count + 0.34
        along = math.cos(angle) * span * 0.51
        across = math.sin(angle) * span * 0.51
        width = span * (0.052 if main else 0.119)
        if main:
            center, size, rotation = (pos + along, lat + across, alt), (span, width, 0.07), (0, 0, angle)
        elif tail:
            center, size, rotation = (pos + along, lat, alt + across), (span, 0.06, width), (0, -angle, 0)
        else:
            center, size, rotation = (pos, lat + along, alt + across), (0.055, span, width), (angle, 0, 0)
        model.panel(center, size, "metal_dark", rot=rotation)
        if main and model.want(1):
            model.panel(
                (pos + along * 1.87, lat + across * 1.87, alt), (0.57, width, 0.082), "steel_bare", rot=rotation
            )
        if main and model.want(2):
            model.rod((pos, lat, alt + 0.14), (pos + along * 0.42, lat + across * 0.42, alt), 0.081, "steel_bare", True)


def helicopter(model):
    radius, length = model.spec["radius"], model.spec["length"]
    attack = model.name == "heli_attack"
    profile = [
        (-0.5, 0.11, 2.04, 0.21),
        (-0.13, 0.37, 1.71, 0.43),
        (0.02, 0.89, 1.22, 1.04),
        (0.29, 1, 1.16, 1.16),
        (0.434, 0.76, 1.06, 0.89),
        (0.5, 0.21, 0.84, 0.26),
    ]
    fuselage(model, profile)
    top = 2.83 * radius
    mast = 0.128 * length
    profile = [
        (-0.48 * length, radius * 1.89),
        (-0.4 * length, radius * 1.89),
        (-0.48 * length, radius * 3.55),
        (-0.52 * length, radius * 3.55),
    ]
    model.add(prism_xz(profile, -0.1, 0.1))
    model.rod((mast, 0, 2 * radius), (mast, 0, top), 0.19, "metal_dark", True)
    if model.want(1):
        fuselage(model, [(0.287, 0.89, 1.72, 0.62), (0.379, 0.9, 1.57, 0.71), (0.47, 0.51, 1.21, 0.39)], "glass")
        model.panel((-0.42 * length, 0, 2.1 * radius), (0.78, 3.1, 0.13))
    for side in (-1, 1):
        lat = side * radius
        if not model.want(1):
            model.panel((0.13 * length, lat * 0.61, 2.19 * radius), (2.86, 0.63, 0.42))
        if model.want(1):
            model.rod(
                (-0.026 * length, lat * 0.61, 2 * radius), (0.223 * length, lat * 0.61, 2 * radius), 0.38 * radius
            )
            model.panel((0.128 * length, lat * 0.61, 2.37 * radius), (1.35, 0.58, 0.07), team=True)
            model.panel((0.062 * length, lat * 0.95, 1.12 * radius), (1.21, 0.26, 1.3), team=True)
        if attack:
            model.panel((0.158 * length, 1.53 * lat, 1.13 * radius), (1.22, 2.55, 0.16))
        if model.want(2):
            detail(model, side)
    propeller(model, "rotor_main", (mast, 0, top), 0.5 * model.spec["span"], model.spec["blades"])
    propeller(model, "rotor_tail", (-0.482 * length, 0.13, 3.09 * radius), 1.31, 4)


def detail(model, side):
    radius, length = model.spec["radius"], model.spec["length"]
    lat = side * radius
    for pos in (0.12, 0.187, 0.254):
        model.panel((pos * length, lat * 0.93, 1.49 * radius), (0.78, 0.19, 0.64), "glass")
    for pos in (-0.037, 0.22):
        model.rod(
            (pos * length, lat * 0.61, 2 * radius),
            ((pos + 0.017) * length, lat * 0.61, 2 * radius),
            0.306 * radius,
            "metal_dark",
        )
    for index in range(9):
        model.panel((index * 0.093, lat * 0.89, 2.21 * radius), (0.045, 0.093, 0.19), "metal_dark")
    model.panel((0.185 * length, lat, 1.02 * radius), (0.38, 0.093, 0.09), "metal_dark")
    model.rod((0.35 * length, 0.67 * lat, 2.13 * radius), (0.42 * length, 0.7 * lat, 1.24 * radius), 0.062)
