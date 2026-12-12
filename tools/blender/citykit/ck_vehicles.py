import math

import numpy as np

from ck_parts import Part, box, frustum, merge, shift
from ck_shapes import nose_cone, rotated, tint, tube_x


def car(pal, col, rng):
    paint = pal["car_paints"][rng.integers(len(pal["car_paints"]))] if col is None else col
    return merge([box((0, 0, 0.0004), 0.006, 0.0026, 0.0014, paint),
                  box((-0.0004, 0, 0.0018), 0.0034, 0.0022, 0.0011, pal["glass_dark"])])


def truck(pal, rng):
    cab = box((0.0042, 0, 0.0004), 0.0026, 0.003, 0.0026, pal["car_paints"][rng.integers(len(pal["car_paints"]))])
    load = box((-0.0014, 0, 0.0004), 0.0082, 0.0032, 0.0032, pal["container_colors"][rng.integers(4)])
    return merge([cab, load])


def bus(pal):
    return merge([box((0, 0, 0.0004), 0.012, 0.003, 0.0032, pal["bus"]),
                  box((0, 0, 0.0021), 0.0118, 0.0031, 0.0009, pal["glass_dark"])])


def rail_car(length, body, stripe, pal, height=0.0042):
    shell = box((0, 0, 0.0008), length, 0.0034, height, body)
    band = box((0, 0, 0.0008 + height * 0.55), length * 1.002, 0.00345, height * 0.22, pal["glass_dark"])
    line = box((0, 0, 0.0008 + height * 0.18), length * 1.002, 0.00346, height * 0.1, stripe)
    return merge([shell, band, line])


def streamlined(length, body, stripe, pal, nose):
    mid = rail_car(length - nose, body, stripe, pal, 0.0038)
    tip = nose_cone((length / 2 - nose / 2 - nose * 0.5, 0, 0.0027), 0.0019, nose, 10, body)
    tip.v[:, 2] = 0.0008 + (tip.v[:, 2] - 0.0008) * 0.85
    return merge([shift(mid, (-nose / 2, 0, 0)), tip])


def train(pal, kind, cars):
    spec = pal["trains"][kind]
    body, stripe = pal[spec["body"]], pal[spec["stripe"]]
    length, gap = spec["car_length"], spec["car_length"] * 1.04
    parts = []
    for k in range(cars):
        x = -k * gap
        if spec["streamlined"] and k in (0, cars - 1):
            head = streamlined(length, body, stripe, pal, length * 0.45)
            parts.append(shift(head if k == 0 else rotated(head, "z", math.pi), (x, 0, 0)))
        else:
            parts.append(shift(rail_car(length, body, stripe, pal), (x, 0, 0)))
    return merge(parts)


def freight_train(pal, rng, wagons):
    loco = merge([box((0, 0, 0.0008), 0.016, 0.0034, 0.0046, pal["loco"]),
                  box((0.006, 0, 0.0054), 0.004, 0.003, 0.001, pal["glass_dark"])])
    parts = [loco]
    for k in range(wagons):
        x = -0.017 * (k + 1)
        kind = rng.integers(3)
        if kind == 0:
            parts.append(box((x, 0, 0.0008), 0.0155, 0.0034, 0.0036, pal["container_colors"][rng.integers(4)]))
        elif kind == 1:
            parts.append(tube_x((x, 0, 0.0028), 0.0018, 0.015, 10, pal["tank_wagon"]))
        else:
            parts.append(box((x, 0, 0.0008), 0.0155, 0.0034, 0.0026, pal["ore_wagon"]))
    return merge(parts)


def vac_pod(pal):
    return merge([tube_x((0, 0, 0.0022), 0.0018, 0.014, 12, pal["steel_light"]),
                  nose_cone((0.007, 0, 0.0022), 0.0018, 0.004, 12, pal["steel_light"]),
                  rotated(nose_cone((0.007, 0, 0.0022), 0.0018, 0.004, 12, pal["steel_light"]), "z", math.pi)])
