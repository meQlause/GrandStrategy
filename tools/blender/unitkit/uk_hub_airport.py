import math

import uk_geo
from uk_props import aircraft
from uk_shapes import gable, sheet, solid, turned, wrap


def paving(model, bounds, material, accent=False, high=0.0):
    left, right, near, far = bounds
    corners = [(left, near, high), (right, near, high), (right, far, high), (left, far, high)]
    model.add((corners, [(0, 1, 2, 3)]), material, float(accent))


def runway(model, end, axis, wide):
    paving(model, (-end, end, axis - wide, axis + wide), "rubber", False, 2)
    for side in (-1, 1):
        edges = sorted((side * (end - 0.03 * end), side * (end - 0.11 * end)))
        stripes = 8 if model.want(1) else 4
        for index in range(stripes):
            near = axis - wide * 0.82 + index * wide * 1.64 / stripes
            paving(model, (*edges, near, near + wide * 0.82 / stripes), "paint", False, 2.6)
        limits = sorted((side * end * 0.72, side * end * 0.8))
        for lane in (-0.5, 0.5) if model.want(1) else ():
            paving(model, (*limits, axis + wide * (lane - 0.12), axis + wide * (lane + 0.12)), "paint", False, 2.6)
    count = 22 if model.want(2) else 14 if model.want(1) else 6
    span = end * 1.36
    for index in range(count):
        left = -span / 2 + index * span / count
        paving(model, (left, left + span / count * 0.55, axis - wide * 0.07, axis + wide * 0.07), "paint", False, 2.6)


def pavement(model):
    end = model.spec["length"] / 2
    axis = model.spec["width"] / 2 - 62
    paving(model, (-end, end, -axis - 62, axis + 62), "sensor")
    paving(model, (-880, 880, -330, 330), "steel_bare", False, 1.6)
    for sign in (-1, 1):
        runway(model, end - 40, sign * axis, 46)
        taxi = sign * (axis - 128)
        paving(model, (100 - end, end - 100, taxi - 22, taxi + 22), "metal_dark", False, 2.4)
        links = (120 - end, end - 120) if not model.want(1) else (120 - end, -800, -330, 330, 800, end - 120)
        for east in links:
            limits = sorted((sign * (axis - 30), taxi))
            paving(model, (east - 22, east + 22, *limits), "metal_dark", False, 1.8)


def terminal(model):
    hall = (680, 104, 34)
    solid(model, (0, 0, 0), hall, "glass")
    roof(model, (0, 0, 34), (710, 124), 16)
    for side in (-1, 1):
        for east in (-265, 265):
            solid(model, (east, side * 140, 0), (54, 190, 24), "glass")
            if model.want(1):
                roof(model, (east, side * 140, 24), (68, 200), 10, True)
            else:
                solid(model, (east, side * 140, 24), (68, 200, 6), "canvas", 0, 0.86)
            if model.want(1):
                gates(model, east, side)
    if model.want(2):
        for index in range(-13, 14):
            for side in (-1, 1):
                solid(model, (index * 25, side * 52, 0), (4, 5, 34), "paint")
    if model.want(1):
        for east in (-120, 0, 120):
            solid(model, (east, 0, 49), (70, 30, 5), "glass")


def roof(model, spot, size, rise, turn=False):
    width, depth = size
    count = 7 if model.want(2) else 5 if model.want(1) else 3
    span, run = (width, depth) if turn else (depth, width)
    rings = []
    for end in (-1, 1):
        ring = [(span / 2, -3), (-span / 2, -3)]
        for index in range(count + 1):
            ratio = index / count
            ring.append(((ratio - 0.5) * span, rise * math.sin(math.pi * (0.12 + ratio * 0.76))))
        placed = []
        for lat, high in ring:
            east, north = (lat, end * run / 2) if turn else (end * run / 2, lat)
            placed.append((spot[0] + east, spot[1] + north, spot[2] + high))
        rings.append(placed)
    model.add(uk_geo.loft(rings), "canvas")


def gates(model, east, side):
    for gate in (105, 200):
        for direction in (-1, 1):
            north = side * gate
            model.panel((east + direction * 50, north + side * 16, 13), (54, 8, 8), "paint")


def fleet(model):
    fine = model.want(2)
    for east in (-265, 265):
        for side in (-1, 1):
            for gate in (105, 200) if model.want(1) else (150,):
                for direction in (-1, 1) if model.want(1) else (1 if east > 0 else -1,):
                    spot = (east + direction * 88, side * gate, 2)
                    aircraft(model, spot, 92 if model.want(1) else 120, 0 if direction < 0 else math.pi, "canvas", fine)
    axis = model.spec["width"] / 2 - 62
    aircraft(model, (-560, axis, 3), 110, 0, "canvas", fine)
    aircraft(model, (420, -axis, 3), 110, math.pi, "canvas", fine)
    if model.want(1):
        aircraft(model, (820, axis - 128, 3), 100, math.pi, "canvas", fine)
        aircraft(model, (-900, 128 - axis, 3), 100, 0, "canvas", fine)


def control(model, spot=(430, 0, 0), scale=1.4):
    east, north, _ = spot
    turned(model, spot, [(10 * scale, 0), (7 * scale, 62 * scale)], "paint")
    turned(model, (east, north, 62 * scale), [(9 * scale, 0), (17 * scale, 9 * scale)], "glass")
    turned(model, (east, north, 71 * scale), [(18 * scale, 0), (16 * scale, 4 * scale)], "canvas")
    if model.want(1):
        solid(model, (east, north, 0), (56 * scale, 40 * scale, 12 * scale), "paint")
        model.rod((east, north, 75 * scale), (east, north, 92 * scale), 1.2 * scale, "metal_dark", True)


def hangar(model, east, north, scale=1.0):
    wide, deep = 72 * scale, 66 * scale
    if not model.want(1):
        solid(model, (east, north, 0), (wide * 2, deep * 2, 26 * scale), "paint")
        gable(model, (east, north, 26 * scale), (wide * 2.06, deep * 2.04, 14 * scale), "canvas")
        return
    profile = [(east - wide, 0), (east + wide, 0), (east + wide, 24 * scale), (east + wide * 0.5, 38 * scale)]
    profile += [(east - wide * 0.5, 38 * scale), (east - wide, 24 * scale)]
    model.add(uk_geo.prism_xz(profile, north - deep, north + deep), "paint")
    shell = [(run + (3 if run > east else -3) * scale, high + 2.5 * scale) for run, high in profile[2:]]
    under = [(run + (3 if run > east else -3) * scale, high) for run, high in profile[2:]][::-1]
    model.add(uk_geo.prism_xz(shell + under, north - deep * 1.02, north + deep * 1.02), "canvas")
    if model.want(1):
        front = north + (-deep if north > 0 else deep)
        model.panel((east, front, 11 * scale), (112 * scale, 3 * scale, 22 * scale), "metal_dark")


def airport_hub(model):
    pavement(model)
    terminal(model)
    control(model)
    fleet(model)
    for east in (-690, 690):
        for north in (-200, 200) if model.want(1) else (-200,):
            hangar(model, east, north, 1.15)
    solid(model, (-560, 0, 0), (170, 84, 16), "paint")
    if model.want(1):
        wrap(model, (-560, 0, 5), (173, 87, 6), "metal_dark")
        for index in range(4):
            turned(model, (590 + index * 52, 0, 0), [(20, 0), (20, 22), (0, 29)], "paint")
        sheet(model, (0, 128, 2.2), (250, 90), "metal_dark")
    if model.want(2):
        for row in range(4):
            for column in range(12):
                shade = ("paint", "canvas", "glass")[(row + column * 2) % 3]
                solid(model, (-110 + column * 20, 98 + row * 20, 2.2), (9, 14, 6), shade)
