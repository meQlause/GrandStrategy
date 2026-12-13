import math
import random

from uk_geo import cyl, loft, prism_xy, prism_xz


def forest(model):
    rng = random.Random(model.spec["seed"])
    count = model.spec["count"]
    for index in range(count):
        angle = 2.39996 * index + rng.uniform(-0.093, 0.093)
        distance = math.sqrt(index) * rng.uniform(5.02, 6.23)
        pos = distance * math.cos(angle)
        lat = distance * math.sin(angle) * 0.824
        height = model.spec["height"] * rng.uniform(0.68, 1.22)
        tree(model, (pos, lat, height), index % 7 in (1, 4), random.Random(index))


def tree(model, placement, pine, rng):
    pos, lat, height = placement
    base = (pos, lat, 0)
    radius = height * (0.204 if pine else 0.305)
    segments = (3, 4, 6, 8)[model.level["detail"]]
    model.add(cyl(base, (pos, lat, height * 0.61), height * 0.024, segments, height * 0.013), "rubber")
    crown(model, placement, (radius, pine), rng)
    for index in range(3):
        angle = math.tau * index / 3 + rng.uniform(-0.62, 0.62)
        offset = radius * rng.uniform(0.46, 0.68)
        level = height * rng.uniform(0.687, 0.918)
        if model.want(2) and not pine:
            center = (pos + math.cos(angle) * offset, lat + math.sin(angle) * offset, level)
            crown(model, center, (radius * 0.64, False), rng)
        if model.want(2) and pine:
            crown(model, (pos, lat, level), (radius * (1.16 - 0.17 * index), True), rng)
        if model.want(3):
            tip = (pos + math.cos(angle) * offset, lat + math.sin(angle) * offset, height * 0.488)
            model.add(cyl((pos, lat, height * 0.196), tip, height * 0.016, 5, height * 0.009), "rubber")


def crown(model, center, shape, rng):
    pos, lat, height = center
    radius, pine = shape
    count = (4, 6, 8, 12)[model.level["detail"]]
    profile = (
        [(0.24, 0.94), (0.355, 1), (0.677, 0.63), (1, 0.026)]
        if pine
        else [(0.29, 0.54), (0.526, 1), (0.816, 0.887), (1, 0.31)]
    )
    if not model.want(2):
        profile = (
            [profile[0], profile[2], profile[3]] if model.want(1) else [(0.29, 0.88), (1, 0.075 if pine else 0.551)]
        )
    phase = rng.random() * math.tau
    variance = [rng.uniform(0.834, 1.15) for _ in range(12)]
    rings = []
    for level, span in profile:
        row = []
        for index in range(count):
            angle = phase + math.tau * index / count
            scale = variance[round(index * 12 / count)]
            reach = radius * span * scale
            row.append(
                (pos + reach * math.cos(angle), lat + reach * math.sin(angle), height * level * (0.883 + 0.117 * scale))
            )
        rings.append(row)
    model.add(loft(rings), "sensor")


def paddy(model):
    rng = random.Random(model.spec["seed"])
    width, depth = model.spec["width"], model.spec["depth"]
    grid = [
        [
            (width * (col / 3 - 0.5) + rng.uniform(-3, 3), depth * (row / 3 - 0.5) + rng.uniform(-3, 3))
            for col in range(4)
        ]
        for row in range(4)
    ]
    for row in range(3):
        for col in range(3):
            corners = [grid[row][col], grid[row][col + 1], grid[row + 1][col + 1], grid[row + 1][col]]
            plot(model, corners, (row * 2 + col) % 4)
    hut(model, grid[2][2])
    for index in (-1, 1):
        pos, lat = grid[1][1]
        tree(model, (pos + index * 3, lat, 8 + index), False, rng)


def mix(start, end, ratio):
    return tuple(left + (right - left) * ratio for left, right in zip(start, end))


def plot(model, corners, phase):
    center = [sum(coord) / 4 for coord in zip(*corners)]
    inner = [mix(point, center, 0.073) for point in corners]
    model.add(prism_xy(corners, 0, 0.45), "rubber")
    model.add(prism_xy(inner, 0.43, 0.54), "glass" if phase < 2 else "sensor")
    if model.want(1) and phase:
        count = 10 if model.want(2) else 4
        for index in range(count):
            start = (index + 0.23) / count
            end = (index + 0.71) / count
            left, right, upper, lower = inner
            band = [mix(left, right, start), mix(left, right, end), mix(lower, upper, end), mix(lower, upper, start)]
            model.add(prism_xy(band, 0.53, 0.753), "sensor" if phase == 1 else "paint")


def hut(model, center):
    pos, lat = center
    model.panel((pos, lat, 2.11), (6.6, 4.6, 3.22))
    roof = [(pos - 3.91, 3.68), (pos, 5.66), (pos + 3.91, 3.68)]
    model.add(prism_xz(roof, lat - 2.82, lat + 2.82), "canvas")
    if model.want(1):
        model.panel((pos, lat - 2.32, 1.61), (1.31, 0.128, 2.41), "rubber")
        model.panel((pos, lat - 2.39, 3.12), (1.66, 0.14, 0.24), "paint", True)
