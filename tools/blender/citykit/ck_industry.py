import math

import numpy as np

from ck_energy import chimney, lathe, turbine_hall
from ck_parts import box, frustum, mat, merge, shift, warehouse
from ck_shapes import rotated, tint, tube_x

SHED = {"ground_shade": 0.7}


def yard(pal, size):
    return box((0, 0, 0), size[0], size[1], 0.0005, pal["concrete_light"])


def factory(pal, rng):
    parts = [yard(pal, (0.1, 0.07))]
    for k, x in enumerate((-0.025, 0.02)):
        shed = warehouse((0.04, 0.03, 0.009 + 0.003 * k), pal["industrial_wall"], pal["roof_metal"], SHED)
        parts.append(shift(shed, (x, 0.005, 0.0005)))
    parts += [shift(chimney(pal, 0.02, 0.0012), (0.042, -0.025 + 0.008 * k, 0.0005)) for k in range(2)]
    trucks = [box((x, -0.028, 0.0005), 0.004, 0.0016, 0.0016, pal["car_paints"][k % len(pal["car_paints"])]) for k, x in
              enumerate(np.linspace(-0.04, 0.0, 5))]
    return merge(parts + trucks)


def chip_fab(pal, rng):
    parts = [yard(pal, (0.12, 0.08))]
    clean = mat(box((-0.01, 0.0, 0.0005), 0.07, 0.045, 0.012, pal["fab_white"]), "facade")
    roof = [box((-0.045 + 0.01 * k, 0.0, 0.0125), 0.006, 0.04, 0.002, pal["steel_light"]) for k in range(8)]
    office = mat(box((0.04, 0.0, 0.0005), 0.018, 0.03, 0.01, pal["glass_light"]), "glass")
    tanks = [frustum((x, -0.032, 0.0005), 0.0025, 0.0025, 0.008, 12, pal["tank_white"]) for x in np.linspace(-0.04, 0.02, 5)]
    return merge(parts + [clean, office] + roof + tanks)


def column(pal, h, r):
    body = mat(frustum((0, 0, 0), r, r, h, 12, pal["steel_light"]), "paint")
    rings = [frustum((0, 0, h * f), r * 1.25, r * 1.25, 0.0005, 12, pal["deck_pipe"], cap=False) for f in (0.25, 0.5, 0.75)]
    return merge([body] + rings)


def refinery(pal, rng):
    parts = [yard(pal, (0.16, 0.12))]
    parts += [shift(column(pal, 0.03 + 0.008 * (k % 2), 0.0018), (-0.05 + 0.012 * k, 0.02, 0.0005)) for k in range(6)]
    parts += [frustum((x, y, 0.0005), 0.008, 0.008, 0.007, 18, pal["tank_white"]) for x in (0.02, 0.045) for y in (-0.03, 0.0, 0.03)]
    pipes = [box((0, y, 0.004), 0.12, 0.0008, 0.0008, pal["deck_pipe"]) for y in (-0.005, 0.0, 0.005)]
    flare = shift(chimney(pal, 0.04, 0.0008), (-0.065, -0.045, 0.0005))
    return merge(parts + pipes + [flare])


def steel_mill(pal, rng):
    parts = [yard(pal, (0.16, 0.1))]
    parts.append(shift(turbine_hall(pal, 0.1, 0.025, 0.013), (0.01, 0.02, 0.0005)))
    for k, x in enumerate((-0.05, -0.035)):
        furnace = mat(lathe([(0.006, 0), (0.007, 0.012), (0.004, 0.024), (0.002, 0.03)], 14, pal["rust"]), "paint")
        parts.append(shift(furnace, (x, -0.025, 0.0005)))
    parts += [shift(chimney(pal, 0.045, 0.0018), (0.05 + 0.01 * k, -0.03, 0.0005)) for k in range(3)]
    parts.append(shift(tube_x((0, 0, 0.012), 0.0006, 0.04, 6, pal["steel_light"]), (-0.02, -0.025, 0.0005)))
    parts += [frustum((x, -0.012, 0.0005), 0.007, 0.002, 0.006, 10, pal["ore"]) for x in (0.0, 0.02, 0.04)]
    return merge(parts)


def open_pit(pal, rng, radius=0.07, depth=0.016, steps=7):
    terraces = []
    for k in range(steps):
        r0 = radius * (1 - k / steps)
        r1 = radius * (1 - (k + 0.6) / steps)
        z = -depth * k / steps
        tone = tint(pal["pit_ground"], 1.0 - 0.06 * k)
        terraces.append(frustum((0, 0, z - depth / steps), r1, r0, depth / steps, 40, tone, cap=False, power=2.4))
        terraces.append(frustum((0, 0, z - depth / steps), r1 * 0.999, r1, 0.0, 40, tone, cap=False, power=2.4))
    floor = frustum((0, 0, -depth), radius / steps * 0.9, radius / steps * 0.9, 0.0001, 40, pal["pit_water"], power=2.4)
    road = box((radius * 0.5, 0, -depth * 0.5), radius, 0.003, 0.0004, pal["dry_ground"])
    trucks = [box((radius * (0.3 + 0.12 * k), 0.0, -depth * (0.7 - 0.1 * k)), 0.003, 0.002, 0.0018, pal["stripe_yellow"]) for k in range(4)]
    plant = shift(warehouse((0.03, 0.02, 0.008), pal["industrial_wall"], pal["roof_metal"], SHED), (radius * 1.2, 0.03, 0))
    return merge(terraces + [floor, road, plant] + trucks)


def mine_headframe(pal, rng):
    parts = [yard(pal, (0.07, 0.05))]
    legs = [rotated(box((0, 0, 0), 0.0008, 0.0008, 0.025, pal["stripe_red"]), "y", s * 0.15) for s in (-1, 1)]
    parts += [shift(l, (x, 0, 0.0005)) for l, x in zip(legs, (-0.004, 0.004))]
    parts.append(tube_x((0, 0, 0.026), 0.002, 0.003, 12, pal["steel_light"]))
    parts.append(shift(warehouse((0.025, 0.015, 0.007), pal["industrial_wall"], pal["roof_metal"], SHED), (0.02, -0.01, 0.0005)))
    parts += [frustum((x, 0.015, 0.0005), 0.006, 0.0015, 0.007, 10, pal["coal"]) for x in (-0.02, -0.006)]
    return merge(parts)
