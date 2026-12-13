import math

from uk_air_model import fuselage
from uk_geo import prism_xy, prism_xz


def supersonic(model):
    length, radius = model.spec["length"], model.spec["radius"]
    fuselage(
        model,
        [
            (-0.5, 0.081, 1.46, 0.19),
            (-0.32, 1, 1, 1),
            (0.245, 1, 1, 1),
            (0.34, 0.85, 1.01, 0.89),
            (0.499, 0.055, 0.64, 0.061),
        ],
    )
    tail = [
        (-0.46 * length, radius),
        (-0.48 * length, radius * 4.91),
        (-0.439 * length, radius * 4.91),
        (-0.226 * length, radius),
    ]
    model.add(prism_xz(tail, -0.18, 0.18), "canvas")
    model.panel((length * 0.354, 0, radius * 1.688), (1.93, radius * 1.29, 0.31), "glass", rot=(0, 0.24, 0))
    for side in (-1, 1):
        tip = side * model.spec["span"] / 2
        outline = [(0.24, 0), (0.012, 0.29), (-0.21, 1), (-0.29, 1), (-0.327, 0)]
        model.add(prism_xy([(pos * length, lat * tip) for pos, lat in outline], radius * 0.64, radius * 0.86))
        model.panel((-length * 0.228, 0.374 * tip, radius * 0.316), (length * 0.252, 3.12, 1.68), "steel_bare")
        if model.want(1):
            for offset in (-0.78, 0.78):
                lat = 0.374 * tip + offset
                model.rod(
                    (-length * 0.374, lat, radius * 0.316),
                    (-length * 0.348, lat, radius * 0.316),
                    0.758,
                    "rubber",
                    tip=0.783,
                )
            model.panel((-length * 0.25, tip * 0.975, 0.77 * radius), (4.8, 0.65, 0.429), "canvas", True)
        if model.want(2):
            for index in range(26):
                model.panel(((index - 12) * 1.16, side * radius * 0.969, radius * 1.26), (0.49, 0.12, 0.381), "glass")


def vertical(model):
    length, radius = model.spec["length"], model.spec["radius"]
    drone = model.name == "air_drone"
    fuselage(
        model,
        [
            (-0.5, 0.16, 1.22, 0.18),
            (-0.28, 1, 1, 1),
            (0.23, 1, 1, 1),
            (0.435, 0.63, 0.84, 0.71),
            (0.5, 0.115, 0.791, 0.126),
        ],
    )
    mat = "canvas" if drone else "glass"
    model.panel(
        (length * 0.335, 0, 1.641 * radius), (length * 0.184, 1.421 * radius, 0.33 * radius), mat, drone, (0, 0.323, 0)
    )
    if model.want(1):
        for side in (-1, 1):
            model.panel((0, side * radius * 0.964, 1.25 * radius), (0.442 * length, radius * 0.14, 0.569 * radius), mat)
            model.panel(
                (-0.213 * length, side * radius * 0.97, 1.095 * radius), (0.087 * length, radius * 0.15, 0.72 * radius)
            )
    model.panel((0, 0, 2 * radius), (0.113 * length, 0.6 * radius, 0.074 * radius), "paint", True)
    arm = 0.302 * model.spec["span"]
    for offset in (-0.312, 0.27):
        model.panel((offset * length, 0, 1.31 * radius), (0.111 * length, arm * 2, 0.23 * radius), "metal_dark")
    for offset, side in [(-0.312, -1), (-0.312, 1), (0.27, -1), (0.27, 1)]:
        position = offset * length, arm * side, 1.87 * radius
        model.rod((position[0], position[1], radius), position, 0.219 * radius, "canvas", True)
        if model.want(2):
            model.rod((position[0], position[1], 1.672 * radius), position, 0.254 * radius, "steel_bare")
    for index, (offset, side) in enumerate([(-0.312, -1), (-0.312, 1), (0.27, -1), (0.27, 1)]):
        position = offset * length, arm * side, 1.874 * radius
        model.part("prop" if index == 0 else f"prop_{index + 1}", position)
        model.panel(
            position,
            (0.375 * model.spec["span"], 0.124 * radius, 0.051 * radius),
            "rubber",
            rot=(0, 0, 0.477 + index * 0.633),
        )
        if model.want(1):
            model.panel(
                position,
                (0.375 * model.spec["span"], 0.124 * radius, 0.051 * radius),
                "rubber",
                rot=(0, 0, 0.477 + math.pi / 2 + index * 0.633),
            )
        if model.want(2):
            model.rod(
                position, (position[0], position[1], 2.01 * radius), 0.179 * radius, "metal_dark", tip=0.135 * radius
            )
