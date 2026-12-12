import math

import numpy as np

from ck_air import airliner, turboprop
from ck_parts import box, frustum, merge, shift
from ck_ships import container_ship, fishing_boat, tanker
from ck_shapes import rotated, tint


def gantry_crane(pal, height=0.03):
    legs = [box((x, y, 0), 0.0012, 0.0012, height, pal["crane_blue"]) for x in (-0.006, 0.006) for y in (-0.004, 0.004)]
    boom = box((0, 0.012, height), 0.004, 0.05, 0.0018, pal["crane_blue"])
    cab = box((0, 0.004, height - 0.003), 0.003, 0.003, 0.002, pal["ship_white"])
    return merge(legs + [boom, cab])


def container_yard(pal, rng, size):
    parts = []
    for i in range(int(size[0] / 0.008)):
        for j in range(int(size[1] / 0.004)):
            if rng.uniform() < 0.82:
                h = rng.integers(1, 5)
                col = pal["container_colors"][rng.integers(len(pal["container_colors"]))]
                x, y = -size[0] / 2 + (i + 0.5) * 0.008, -size[1] / 2 + (j + 0.5) * 0.004
                parts.append(box((x, y, 0.0006), 0.0072, 0.0032, 0.0016 * h, col))
    return merge(parts)


def container_port(pal, rng, berths=4):
    width = 0.09 * berths
    quay = box((0, 0, 0), width, 0.16, 0.0006, pal["concrete_light"])
    edge = box((0, 0.081, 0), width, 0.003, 0.0012, pal["quay_edge"])
    yard = shift(container_yard(pal, rng, (width * 0.9, 0.09)), (0, -0.02, 0))
    sheds = [box((x, -0.072, 0.0006), 0.05, 0.012, 0.008, pal["warehouse_grey"]) for x in np.linspace(-width / 2 + 0.04, width / 2 - 0.04, berths)]
    cranes = [shift(gantry_crane(pal), (x, 0.07, 0.0006)) for x in np.linspace(-width / 2 + 0.03, width / 2 - 0.03, berths * 2)]
    ships = [shift(container_ship(pal, rng), (x, 0.1, -0.002)) for x in np.linspace(-width / 2 + 0.05, width / 2 - 0.05, max(1, berths - 1))]
    return merge([quay, edge, yard] + sheds + cranes + ships)


def oil_terminal(pal, rng):
    pad = box((0, 0, 0), 0.16, 0.12, 0.0006, pal["concrete_light"])
    tanks = [frustum((x, y, 0.0006), 0.009, 0.009, 0.008, 18, pal["tank_white"]) for x in np.linspace(-0.06, 0.06, 5) for y in (-0.03, 0.0)]
    jetty = box((0.0, 0.08, 0.0008), 0.004, 0.06, 0.0012, pal["concrete_light"])
    pipe = box((0.0, 0.05, 0.0018), 0.0012, 0.08, 0.0008, pal["deck_pipe"])
    ship = shift(rotated(tanker(pal), "z", math.pi / 2), (0.03, 0.09, -0.002))
    return merge([pad, jetty, pipe, ship] + tanks)


def fishing_harbour(pal, rng):
    pier = box((0, 0, 0), 0.05, 0.006, 0.001, pal["quay_edge"])
    jetties = [box((x, 0.012, 0), 0.003, 0.02, 0.001, pal["quay_edge"]) for x in (-0.018, 0.0, 0.018)]
    boats = [shift(rotated(fishing_boat(pal), "z", math.pi / 2 + rng.normal(0, 0.15)), (x + side * 0.006, 0.014 + rng.uniform(-0.004, 0.006), -0.0006))
             for x in (-0.018, 0.0, 0.018) for side in (-1, 1)]
    huts = [box((x, -0.008, 0), 0.007, 0.006, 0.004, pal["hut"]) for x in (-0.016, -0.004, 0.01)]
    return merge([pier] + jetties + boats + huts)


def runway(length, width, pal):
    strip = box((0, 0, 0), length, width, 0.0004, pal["asphalt"])
    center = [box((x, 0, 0.0004), 0.006, 0.0005, 0.00005, pal["lane_white"]) for x in np.arange(-length / 2 + 0.02, length / 2 - 0.02, 0.012)]
    ends = [box((side * (length / 2 - 0.006), y, 0.0004), 0.008, 0.0006, 0.00005, pal["lane_white"])
            for side in (-1, 1) for y in np.linspace(-width * 0.38, width * 0.38, 8)]
    return merge([strip] + center + ends)


def terminal(pal, piers):
    hall = box((0, 0, 0), 0.06, 0.016, 0.006, pal["glass_light"])
    roof = box((0, 0, 0.006), 0.062, 0.018, 0.001, pal["steel_light"])
    arms = [box((x, 0.018, 0), 0.004, 0.022, 0.004, pal["glass_light"]) for x in np.linspace(-0.024, 0.024, piers)]
    return merge([hall, roof] + arms)


def airport(pal, rng, hub=False):
    length = 0.36 if hub else 0.22
    parts = [shift(runway(length, 0.012, pal), (0, 0.05, 0))]
    if hub:
        parts.append(shift(runway(length, 0.012, pal), (0, -0.06, 0)))
    parts.append(box((0, 0.025, 0), length * 0.9, 0.004, 0.0004, pal["taxiway"]))
    parts.append(box((0, -0.005, 0), length * 0.5, 0.04, 0.0004, pal["apron"]))
    parts.append(shift(terminal(pal, 4 if hub else 2), (0, -0.03, 0.0004)))
    parts.append(frustum((length * 0.3, -0.02, 0), 0.0016, 0.0012, 0.02, 8, pal["concrete_light"]))
    parts.append(frustum((length * 0.3, -0.02, 0.02), 0.003, 0.0034, 0.004, 8, pal["glass_dark"]))
    for k in range(6 if hub else 3):
        plane = airliner(pal, 0.03, 4 if (hub and k % 3 == 0) else 2, hub and k % 3 == 0) if hub else turboprop(pal)
        parts.append(shift(rotated(plane, "z", -math.pi / 2), (-0.03 + k * 0.014, 0.006, 0.0004)))
    return merge(parts)
