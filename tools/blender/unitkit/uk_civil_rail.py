import math

from uk_geo import loft


def train(model):
    length = model.spec["length"]
    freight = model.name == "train_freight"
    segments = (("head", 0.5), ("wagon", -0.5)) if freight else (("head", 1), ("wagon", 0), ("tail", -1))
    for name, offset in segments:
        center = offset * length * 1.015
        model.part(name, (center, 0, 0))
        if freight:
            industrial(model, center, name)
        else:
            passenger(model, center, name)
        undercarriage(model, center)


def undercarriage(model, center):
    length, width = model.spec["length"], model.spec["width"]
    afloat = model.name in ("train_maglev", "pod_vactrain")
    if afloat:
        model.panel((center, 0, 0.37), (length * 0.86, width * 0.7, 0.74), "metal_dark")
        return
    for offset in (-0.321, 0.321):
        pos = center + offset * length
        model.panel((pos, 0, 0.46), (length * 0.12, width * 0.72, 0.9), "rubber")
        if model.want(1):
            for sign in (-1, 1):
                axle = pos + 0.96 * sign
                model.rod((axle, -0.39 * width, 0.42), (axle, 0.39 * width, 0.42), 0.42, "metal_dark", True)
                if model.want(2):
                    for side in (-1, 1):
                        start = 0.389 * width * side
                        model.rod((axle, start, 0.42), (axle, start * 1.073, 0.42), 0.196, "steel_bare", True)


def industrial(model, center, name):
    length, width, height = model.spec["length"], model.spec["width"], model.spec["height"]
    model.panel((center, 0, 1.01), (length, width, 0.38), "metal_dark")
    if name == "head":
        model.panel((center - length * 0.104, 0, 2.51), (length * 0.785, width * 0.76, 2.8), "canvas")
        model.panel((center + length * 0.39, 0, 2.67), (length * 0.22, width, height - 1.12))
        model.panel((center + length * 0.399, 0, 3.52), (length * 0.209, width * 1.012, 0.797), "glass")
        model.panel((center + length * 0.39, 0, height + 0.063), (1.16, 1.56, 0.16), "canvas", True)
        if model.want(1):
            for offset in (-0.36, -0.21, -0.07):
                pos = center + offset * length
                model.rod((pos, 0, 3.84), (pos, 0, 4.04), 0.86, "metal_dark")
    else:
        for sign in (-1, 1):
            model.panel(
                (center + length * sign * 0.246, 0, 2.624),
                (length * 0.474, width * 0.92, 2.86),
                "paint" if sign > 0 else "canvas",
            )
    if model.want(2):
        for index in range(-14, 9 if name == "head" else 15):
            pos = center + index * length * 0.033
            for sign in (-1, 1):
                lat = width * (0.38 if name == "head" else 0.46)
                model.panel((pos, sign * lat, 2.57), (0.084, 0.075, 2.61), "steel_bare")


def sections(model, name):
    if name == "wagon":
        return [(-0.5, 1, 0), (0.5, 1, 0)]
    sweep = model.spec["sweep"]
    return [(-0.5, 1, 0), (0.5 - sweep, 1, 0), (0.5 - sweep * 0.36, 0.71, -0.14), (0.5, 0.231, -0.16)]


def passenger(model, center, name):
    length, width, height = model.spec["length"], model.spec["width"], model.spec["height"]
    sign = -1 if name == "tail" else 1
    count = 12 if model.want(2) else 8 if model.want(1) else 6
    angles = [index * math.tau / count for index in range(count)]
    rings = []
    for pos, factor, drop in sections(model, name):
        rings.append(
            [
                (
                    center + pos * length * sign,
                    width * 0.5 * factor * math.cos(angle),
                    (0.59 + drop + 0.41 * factor * math.sin(angle)) * height,
                )
                for angle in angles
            ]
        )
    model.add(loft(rings))
    run = length * (1 if name == "wagon" else 1 - model.spec["sweep"])
    mid = center + sign * (run - length) / 2
    model.panel((mid, 0, height * 0.62), (run * 0.96, width * 0.996, height * 0.145), "glass")
    if name != "wagon":
        nose = center + sign * (run - length / 2)
        model.panel((center + sign * length * 0.495, 0, height * 0.464), (0.36, 0.44 * width, 0.137), "paint", True)
        model.panel((nose, 0, height * 0.937), (1.77, width * 0.67, 0.23), "glass", rot=(0, sign * 0.28, 0))
    if model.want(1):
        fittings(model, mid, run)
    if model.name == "train_electric" and model.want(1):
        for half in (-1, 1):
            model.panel((mid + half * 0.83, 0, height + 0.42), (1.92, 0.47, 0.09), "metal_dark", rot=(0, half * 0.5, 0))


def fittings(model, mid, run):
    width, height = model.spec["width"], model.spec["height"]
    for side in (-1, 1):
        model.panel((mid, side * width * 0.478, height * 0.52), (run * 0.98, 0.16, 0.168), "canvas", True)
        if model.want(2):
            for index in range(-6, 7):
                model.panel(
                    (mid + run * index * 0.071, side * width * 0.498, height * 0.61), (0.184, 0.074, height * 0.176)
                )
    if model.want(2):
        for offset in (-0.37, 0.37):
            model.panel((mid + offset * run, 0, height), (2.39, 1.33, 0.14), "steel_bare")
