import math

from uk_air_model import fuselage
from uk_geo import prism_xy, prism_xz
from uk_shapes import between, solid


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
    tail = [(-0.46, 1), (-0.49, 5.2), (-0.43, 5.2), (-0.22, 1)]
    model.add(prism_xz([(pos * length, high * radius) for pos, high in tail], -0.2, 0.2), "canvas")
    model.panel((length * 0.354, 0, radius * 1.688), (1.93, radius * 1.29, 0.31), "glass", rot=(0, 0.24, 0))
    for side in (-1, 1):
        tip = side * model.spec["span"] / 2
        outline = [(0.26, 0), (0.02, 0.3), (-0.21, 1), (-0.29, 1), (-0.327, 0)]
        model.add(prism_xy([(pos * length, lat * tip) for pos, lat in outline], radius * 0.64, radius * 0.86))
        edge = [(-0.21, 1), (-0.29, 1), (-0.303, 0.66), (-0.112, 0.66)]
        model.add(prism_xy([(pos * length, lat * tip) for pos, lat in edge], radius * 0.62, radius * 0.9), "canvas")
        model.panel((-length * 0.228, 0.374 * tip, radius * 0.316), (length * 0.252, 3.12, 1.68), "steel_bare")
        if model.want(1):
            for offset in (-0.78, 0.78):
                lat = 0.374 * tip + offset
                start, end = (-length * 0.374, lat, radius * 0.316), (-length * 0.348, lat, radius * 0.316)
                model.rod(start, end, 0.758, "rubber", tip=0.783)
            model.panel((-0.03 * length, side * radius * 0.97, radius * 0.8), (length * 0.5, 0.14, 0.34), "canvas")
        if model.want(2):
            for index in range(26):
                model.panel(((index - 12) * 1.16, side * radius * 0.969, radius * 1.26), (0.49, 0.12, 0.381), "glass")


def rotor(model, index, spot, reach, blades=2):
    chord = reach * 0.17
    model.part("prop" if index == 0 else f"prop_{index + 1}", spot)
    count = blades if model.want(1) else 1
    for blade in range(count):
        turn = 0.5 + index * 0.63 + math.pi * blade / count
        model.panel(spot, (reach * 2, chord, reach * 0.035), "rubber", rot=(0, 0, turn))
    if model.want(1):
        model.rod(spot, (spot[0], spot[1], spot[2] + reach * 0.13), reach * 0.12, "metal_dark", tip=reach * 0.07)


def taxi(model):
    length, radius = model.spec["length"], model.spec["radius"]
    pod = [(-0.5, 0.1, 1.5, 0.12), (-0.3, 0.42, 1.36, 0.42), (-0.08, 0.98, 1.08, 1), (0.2, 1, 1, 1)]
    pod += [(0.38, 0.8, 0.9, 0.78), (0.47, 0.42, 0.8, 0.42), (0.5, 0.1, 0.78, 0.1)]
    fuselage(model, pod)
    canopy = [(0.06, 0.93, 1.2, 0.87), (0.2, 0.96, 1.17, 0.87), (0.37, 0.8, 1.05, 0.71), (0.45, 0.42, 1, 0.36)]
    fuselage(model, canopy, "glass")
    if model.want(2):
        model.panel((0.2 * length, 0, 2.03 * radius), (0.26 * length, 0.12 * radius, 0.1 * radius), "paint")
    half = model.spec["span"] / 2
    high = 2.08 * radius
    wing = [(0.09, -0.8), (0.13, 0), (0.09, 0.8), (-0.06, 0.8), (-0.05, 0), (-0.06, -0.8)]
    model.add(prism_xy([(pos * length, lat * half) for pos, lat in wing], high - 0.1 * radius, high + 0.08 * radius))
    for side in (-1, 1):
        lat = side * half * 0.62
        run = 0.42 * length
        model.rod((-run, lat, high), (run, lat, high), 0.17 * radius, "canvas", True)
        fin = [(-0.42, 0.1), (-0.5, 0.62), (-0.43, 0.62), (-0.3, 0.1)]
        for start, end in zip(fin[:1], fin[1:2]):
            low = (start[0] * length + 0.1 * length, side * 0.1 * radius, 1.5 * radius)
            top = (end[0] * length + 0.08 * length, side * 1.25 * radius, 2.6 * radius)
            model.panel(
                tuple((a + b) / 2 for a, b in zip(low, top)),
                (0.13 * length, math.dist(low[1:], top[1:]), 0.09 * radius),
                "canvas",
                rot=(side * math.atan2(top[2] - low[2], abs(top[1] - low[1])), 0, 0),
            )
        if model.want(1):
            model.panel(
                (0.02 * length, side * half * 0.81, high), (0.16 * length, 0.06 * half, 0.24 * radius), "canvas", True
            )
    for index, (end, side) in enumerate([(-1, -1), (-1, 1), (1, -1), (1, 1)]):
        spot = (end * 0.36 * length, side * half * 0.62, high + 0.34 * radius)
        if model.want(1):
            solid(model, (spot[0], spot[1], high), (0.24 * radius, 0.24 * radius, spot[2] - high), "metal_dark")
        rotor(model, index, spot, 0.27 * length, 2)


def drone(model):
    length = model.spec["length"]
    size = length
    hull = [(0.3, -0.08), (0.24, -0.15), (-0.22, -0.15), (-0.29, -0.09), (-0.29, 0.09), (-0.22, 0.15), (0.24, 0.15)]
    hull.append((0.3, 0.08))
    model.add(prism_xy([(pos * size, lat * size) for pos, lat in hull], 0.2 * size, 0.3 * size))
    solid(model, (-0.02 * size, 0, 0.3 * size), (0.42 * size, 0.22 * size, 0.06 * size), "canvas", 0, 0.8)
    model.panel((0.27 * size, 0, 0.18 * size), (0.09 * size, 0.09 * size, 0.09 * size), "metal_dark")
    solid(model, (-0.02 * size, 0, 0.03 * size), (0.28 * size, 0.24 * size, 0.16 * size), "sensor")
    reach = 0.39 * size
    ends = [(-1, -1), (-1, 1), (1, -1), (1, 1)]
    for pos, lat in ends:
        tip = (pos * reach, lat * reach * 1.12, 0.29 * size)
        between(
            model, (pos * 0.14 * size, lat * 0.08 * size, 0.25 * size), tip, (0.06 * size, 0.045 * size), "metal_dark"
        )
        solid(model, (tip[0], tip[1], 0.24 * size), (0.1 * size, 0.1 * size, 0.11 * size), "canvas", 0.78)
        if model.want(1):
            guard(model, (tip[0], tip[1], 0.345 * size), 0.26 * size)
    if model.want(1):
        model.rod((0.315 * size, 0, 0.18 * size), (0.33 * size, 0, 0.18 * size), 0.03 * size, "glass")
        model.panel((-0.02 * size, 0, 0.363 * size), (0.2 * size, 0.08 * size, 0.012 * size), "paint", True)
        model.panel((-0.02 * size, 0, 0.115 * size), (0.285 * size, 0.05 * size, 0.165 * size), "paint")
    for index, (pos, lat) in enumerate(ends):
        rotor(model, index, (pos * reach, lat * reach * 1.12, 0.36 * size), 0.235 * size)


def skids(model):
    size = model.spec["length"]
    model.part("gear", (0, 0, 0.2 * size))
    for side in (-1, 1):
        lat = side * 0.132 * size
        for pos in (-0.14, 0.14) if model.want(1) else (0,):
            foot = (pos * size, lat, 0.012 * size)
            between(
                model, (pos * size, side * 0.128 * size, 0.21 * size), foot, (0.024 * size, 0.024 * size), "metal_dark"
            )
        model.panel((0, lat, 0.014 * size), (0.42 * size, 0.03 * size, 0.028 * size), "metal_dark")


def guard(model, spot, radius):
    count = 20 if model.want(2) else 10
    ring = []
    for wide in (radius, radius * 1.08):
        for high in (-0.02, 0.02):
            ring.append((wide, high * model.spec["length"] * 0.7))
    points = [ring[0], ring[1], ring[3], ring[2]]
    verts, faces = [], []
    for index in range(count):
        angle = math.tau * index / count
        verts += [
            (spot[0] + wide * math.cos(angle), spot[1] + wide * math.sin(angle), spot[2] + high)
            for wide, high in points
        ]
        for side in range(4):
            here, there = index * 4, (index + 1) % count * 4
            faces.append((here + side, there + side, there + (side + 1) % 4, here + (side + 1) % 4))
    model.add((verts, faces), "canvas")


def vertical(model):
    if model.name == "air_drone":
        drone(model)
    else:
        taxi(model)
