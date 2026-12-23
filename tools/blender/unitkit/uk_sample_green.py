import math
import random

from uk_geo import cyl, prism_xy, prism_xz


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
    segments = (3, 4, 6, 8)[model.level["detail"]]
    model.add(cyl((pos, lat, 0), (pos, lat, height * 0.61), height * 0.026, segments, height * 0.014), "rubber")
    if pine:
        conifer(model, placement, rng)
        return
    sunny = "canvas" if model.spec["category"] == "nature" else "sensor"
    phase = rng.random() * math.tau
    leaves = [((pos, lat, height * 0.7), (height * 0.27, height * 0.3), sunny)]
    count = (0, 2, 4, 6)[model.level["detail"]]
    for index in range(count):
        angle = phase + math.tau * index / count + rng.uniform(-0.3, 0.3)
        reach = height * rng.uniform(0.15, 0.21)
        center = (pos + math.cos(angle) * reach, lat + math.sin(angle) * reach, height * rng.uniform(0.48, 0.66))
        size = height * rng.uniform(0.155, 0.205)
        leaves.append((center, (size, size * 0.88), sunny if index % 4 == 3 else "sensor"))
    for index, (center, size, material) in enumerate(leaves):
        model.add(clump(center, size, crown_rings(model, index == 0), rng), material)


def crown_rings(model, main):
    detail = model.level["detail"]
    if detail == 0:
        return 4, [(-0.75, 0.72), (0.2, 1.02)]
    if detail == 1:
        return (6, [(-0.45, 0.86), (0.35, 0.94)]) if main else (5, [(-0.05, 1)])
    return (9 if main else 7) + detail - 2, [(-0.6, 0.76), (0, 1), (0.6, 0.78)]


def clump(center, size, shape, rng):
    pos, lat, base = center
    radius, rise = size
    count, rings = shape
    phase = rng.random() * math.tau
    verts = [(pos, lat, base - rise * 0.92)]
    for row, (level, span) in enumerate(rings):
        for index in range(count):
            angle = phase + math.tau * (index + 0.5 * (row % 2)) / count
            reach = radius * span * rng.uniform(0.87, 1.13)
            height = base + rise * (level + rng.uniform(-0.09, 0.09))
            verts.append((pos + reach * math.cos(angle), lat + reach * math.sin(angle), height))
    verts.append((pos, lat, base + rise))
    last = len(verts) - 1
    faces = [] if count > 4 else [(4, 3, 2, 1)]
    for index in range(count):
        after = (index + 1) % count
        if count > 4:
            faces.append((0, 1 + after, 1 + index))
        for row in range(len(rings) - 1):
            low, high = 1 + row * count, 1 + (row + 1) * count
            faces.append((low + index, low + after, high + after, high + index))
        faces.append((last - count + index, last - count + after, last))
    return verts, faces


def conifer(model, placement, rng):
    pos, lat, height = placement
    tiers = (1, 2, 4, 5)[model.level["detail"]]
    count = (5, 6, 8, 10)[model.level["detail"]]
    for tier in range(tiers):
        low = height * (0.17 + 0.62 * tier / tiers)
        top = height * min(1, 0.17 + 0.62 * tier / tiers + 1.05 / tiers) if tier < tiers - 1 else height
        reach = height * 0.21 * (1 - 0.68 * tier / tiers)
        base = [
            (pos + reach * scale * math.cos(angle), lat + reach * scale * math.sin(angle), low)
            for angle, scale in (
                (math.tau * (index + tier * 0.3) / count, rng.uniform(0.92, 1.08)) for index in range(count)
            )
        ]
        faces = [tuple(reversed(range(count))), *((index, (index + 1) % count, count) for index in range(count))]
        model.add(([*base, (pos, lat, top)], faces), "sensor")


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
    if phase:
        model.painting = not model.want(1)
        count = 10 if model.want(2) else 4
        for index in range(count):
            start = (index + 0.23) / count
            end = (index + 0.71) / count
            left, right, upper, lower = inner
            band = [mix(left, right, start), mix(left, right, end), mix(lower, upper, end), mix(lower, upper, start)]
            model.add(prism_xy(band, 0.53, 0.753 if model.want(1) else 0.61), "sensor" if phase == 1 else "paint")
        model.painting = False


def hut(model, center):
    pos, lat = center
    model.panel((pos, lat, 2.11), (6.6, 4.6, 3.22))
    roof = [(pos - 3.91, 3.68), (pos, 5.66), (pos + 3.91, 3.68)]
    model.add(prism_xz(roof, lat - 2.82, lat + 2.82), "canvas")
    if model.want(1):
        model.panel((pos, lat - 2.32, 1.61), (1.31, 0.128, 2.41), "rubber")
        model.panel((pos, lat - 2.39, 3.12), (1.66, 0.14, 0.24), "paint", True)
