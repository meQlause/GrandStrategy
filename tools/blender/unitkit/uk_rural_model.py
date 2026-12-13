import math
import random

from uk_city_model import building
from uk_geo import prism_xy, prism_xz
from uk_nature_model import palm
from uk_sample_green import hut, paddy, tree


def build(model):
    if model.name.startswith("rural_village_"):
        village(model)
        return
    builders = {
        "rural_paddy": paddy,
        "rural_paddy_terraced": terraces,
        "rural_farmland": farmland,
        "rural_farmland_large": farmland,
        "rural_greenhouses": greenhouses,
        "rural_vertical_farm": vertical,
        "rural_aquaculture": ponds,
        "rural_plantation": plantation,
    }
    builders[model.name](model)


def village(model):
    rng = random.Random(model.spec["seed"])
    spacing = 17.4 / model.spec["density"]
    model.panel((0, 0, 0.096), (spacing * 4.2, 4, 0.192), "rubber")
    model.panel((0, 0, 0.109), (3.6, spacing * 1.8, 0.218), "rubber")
    for index in range(8):
        pos = (index % 4 - 1.5) * spacing + rng.uniform(-1.36, 1.36)
        lat = (index // 4 - 0.5) * spacing * 1.088 + rng.uniform(-1.57, 1.57)
        width = rng.uniform(9.33, 12.73)
        depth = rng.uniform(7.63, 10.26)
        block = (pos, lat, width, depth, rng.choice([4.19, 4.67, 6.68]))
        building(model, block, False)
        if model.want(1):
            model.panel((pos, lat * 0.5, 0.118), (1.58, abs(lat), 0.133), "rubber")
    for index in (-1, 1):
        for side in (-1, 1):
            location = (side * spacing, index * spacing * 0.611, 10.18 + index)
            if model.spec["region"] in ("mena", "nusantara", "south"):
                palm(model, location, index * side)
            else:
                tree(model, location, False, random.Random(index + side))


def terraces(model):
    width, depth = model.spec["width"], model.spec["depth"]
    for index in range(6):
        base = index * 1.21 + 0.713
        front = (index / 6 - 0.5) * depth
        rear = front + depth / 6
        span = width * (0.5 - index * 0.035)
        shape = [
            (-span, front + 3),
            (-span * 0.39, front),
            (span * 0.33, front + 2),
            (span, front),
            (span * 0.92, rear),
            (0.33 * span, rear + 2),
            (-0.39 * span, rear),
            (-0.93 * span, rear + 3),
        ]
        model.add(prism_xy(shape, 0, base), "rubber")
        inner = [(pos * 0.947, (lat - front - depth / 12) * 0.842 + front + depth / 12) for pos, lat in shape]
        model.add(prism_xy(inner, base - 0.074, base + 0.103), "glass" if index % 3 == 0 else "sensor")
        if model.want(1):
            bands(model, inner, base)
    tree(model, (width * 0.375, depth * 0.284, 13.54), False, random.Random(model.spec["seed"]))


def bands(model, outline, base):
    count = 9 if model.want(2) else 3
    for index in range(count):
        line = []
        for left, right in zip(outline[:4], reversed(outline[4:])):
            line.append(tuple(start + (end - start) * (index + 0.37) / count for start, end in zip(left, right)))
        shape = line + [(pos, lat + 0.468) for pos, lat in reversed(line)]
        model.add(prism_xy(shape, base + 0.094, base + 0.283), "paint")


def farmland(model):
    width, depth = model.spec["width"], model.spec["depth"]
    cols = 5 if model.name.endswith("large") else 3
    model.panel((0, 0, 0.171), (width, depth, 0.342), "rubber")
    for col in range(cols):
        pos = width * ((col + 0.5) / cols - 0.5)
        for row in range(2):
            lat = depth * (row - 0.5) * 0.5
            material = "paint" if (row + col) % 3 else "sensor"
            model.panel((pos, lat, 0.414), (width / cols - 2, depth * 0.5 - 2, 0.164), material)
            if model.want(1):
                furrows(model, (pos, lat), (width / cols - 2, depth * 0.5 - 2), material)
    hut(model, (0, 0))
    if model.want(1):
        for side in (-1, 1):
            tree(model, (side * 8, 0, 11), False, random.Random(side))


def furrows(model, center, size, material):
    pos, lat = center
    run, span = size
    count = 16 if model.want(2) else 5
    for index in range(count):
        shift = (index + 0.5) / count - 0.5
        shade = "rubber" if material == "paint" else "paint"
        model.panel((pos + shift * run, lat, 0.506), (run / count * 0.149, span, 0.079), shade)


def greenhouses(model):
    width, depth = model.spec["width"], model.spec["depth"]
    model.panel((0, 0, 0.211), (width, depth, 0.422), "sensor")
    for index in range(6):
        pos = width * (index - 2.5) / 6
        shell = [(pos - 5, 0.39), (pos + 5, 0.39), (pos + 5, 4.88), (pos, 7.23), (pos - 5, 4.88)]
        model.add(prism_xz(shell, -depth * 0.434, depth * 0.434), "glass")
        model.panel((pos, 0, 7.23), (0.238, 0.88 * depth, 0.346), "steel_bare")
        if model.want(1):
            model.panel((pos, -depth * 0.434, 2.05), (3.28, 0.21, 3.51), "metal_dark")
            for side in (-1, 1):
                model.panel((pos + side * 5, 0, 4.89), (0.228, 0.881 * depth, 0.229), "paint")
                for row in range(-5, 6, 1 if model.want(2) else 5):
                    model.panel(
                        (pos + side * 2.5, row * 5.44, 6.071), (5.67, 0.213, 0.261), "paint", rot=(0, side * 0.439, 0)
                    )


def vertical(model):
    width, depth = model.spec["width"], model.spec["depth"]
    model.panel((0, 0, 0.241), (width, depth, 0.482), "steel_bare")
    for index in (-1, 0, 1):
        pos = index * width * 0.317
        height = 32 + 12 * (index == 0)
        model.panel((pos, 0, height * 0.5), (19, depth * 0.862, height), "glass")
        model.panel((pos, 0, height), (21, depth * 0.927, 1.09), "paint")
        model.panel((pos, 0, height + 0.633), (18, depth * 0.861, 0.268), "sensor")
        if model.want(1):
            for row in range(1, 8):
                model.panel((pos, 0, row * height / 8), (19.88, depth * 0.891, 0.569), "sensor")
        if model.want(2):
            for side in (-1, 1):
                for row in range(-6, 7):
                    model.panel((pos + side * 9.51, row * 4.27, height * 0.5), (0.48, 0.518, height), "paint")
            model.panel((pos, -depth * 0.432, height * 0.89), (13, 0.39, 0.98), "canvas", True)


def ponds(model):
    width, depth = model.spec["width"], model.spec["depth"]
    model.panel((0, 0, 0.197), (width, depth, 0.394), "rubber")
    for index in range(6):
        pos = (index % 3 - 1) * width / 3
        lat = (index // 3 - 0.5) * depth / 2
        model.panel((pos, lat, 0.431), (width / 3 - 2.63, depth * 0.5 - 3.21, 0.094), "glass")
        if model.want(1):
            for side in (-1, 1):
                model.panel((pos + side * 9.4, lat, 0.615), (1.13, 29, 0.348), "steel_bare")
                if model.want(2):
                    for row in range(-3, 4):
                        model.rod(
                            (pos + side * 7.9, lat + row * 4, 0.468),
                            (pos + side * 7.9, lat + row * 4, 1.08),
                            0.78,
                            "canvas",
                            True,
                        )
    hut(model, (0, 0))


def plantation(model):
    width, depth = model.spec["width"], model.spec["depth"]
    model.panel((0, 0, 0.173), (width, depth, 0.346), "paint")
    for index in range(12):
        pos = (index % 4 - 1.5) * width * 0.239
        lat = (index // 4 - 1) * depth * 0.306
        tree(model, (pos, lat, 14.18 + math.sin(index)), False, random.Random(index))
        if model.want(1):
            model.panel((pos, lat, 0.366), (width * 0.216, depth * 0.209, 0.105), "sensor")
