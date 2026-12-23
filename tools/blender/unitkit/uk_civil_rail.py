import math

from uk_geo import loft
from uk_shapes import between, solid

BOXY = (
    [(-0.5, 0), (0.5, 0), (0.5, 0.76), (0.32, 1), (-0.32, 1), (-0.5, 0.76)],
    [(-0.44, 0), (0.44, 0), (0.5, 0.1), (0.5, 0.76), (0.34, 1), (-0.34, 1), (-0.5, 0.76), (-0.5, 0.1)],
    [(-0.44, 0), (0.44, 0), (0.5, 0.08), (0.5, 0.74), (0.46, 0.9), (0.32, 0.985), (0, 1)]
    + [(-0.32, 0.985), (-0.46, 0.9), (-0.5, 0.74), (-0.5, 0.08)],
)
NOSES = {
    "train_electric": [(1.3, 1, 1), (0.5, 0.98, 0.94), (0.1, 0.94, 0.66), (0, 0.9, 0.4)],
    "train_highspeed": [
        (9, 1, 1),
        (6.6, 0.97, 0.93),
        (4.5, 0.88, 0.72),
        (2.4, 0.72, 0.5),
        (0.7, 0.46, 0.34),
        (0, 0.22, 0.24),
    ],
    "train_maglev": [(8, 1, 1), (5.6, 0.99, 0.84), (3.2, 0.95, 0.56), (1, 0.86, 0.3), (0, 0.78, 0.17)],
    "pod_vactrain": [(4.4, 1, 1), (2.6, 0.9, 0.95), (1.1, 0.66, 0.83), (0.25, 0.32, 0.66), (0, 0.1, 0.55)],
}
FLOOR = {"train_electric": 0.62, "train_highspeed": 0.42, "train_maglev": 0.3, "pod_vactrain": 0.24}


def train(model):
    length = model.spec["length"]
    freight = model.name == "train_freight"
    segments = (("head", 0.5), ("wagon", -0.5)) if freight else (("head", 1), ("wagon", 0), ("tail", -1))
    for name, offset in segments:
        center = offset * length * 1.015
        model.part(name, (center, 0, 0))
        if freight:
            engine(model, center) if name == "head" else cargo(model, center)
        else:
            passenger(model, center, name)
        undercarriage(model, center)


def undercarriage(model, center):
    length, width = model.spec["length"], model.spec["width"]
    if model.name == "train_maglev":
        for side in (-1, 1):
            model.panel((center, side * width * 0.43, 0.3), (length * 0.7, width * 0.12, 0.6), "metal_dark")
        return
    if model.name == "pod_vactrain":
        model.panel((center, 0, 0.16), (length * 0.6, width * 0.5, 0.32), "metal_dark")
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


def engine(model, center):
    length, width, height = model.spec["length"], model.spec["width"], model.spec["height"]
    model.panel((center, 0, 1.05), (length, width, 0.44), "metal_dark")
    solid(model, (center - 2.1, 0, 1.27), (length * 0.74, width * 0.74, 2.5), "canvas")
    solid(model, (center + length * 0.32, 0, 1.27), (3.6, width, height - 1.35), "canvas")
    solid(model, (center + length * 0.45, 0, 1.27), (2, width * 0.74, 1.7), "canvas", 0, 0.94)
    solid(model, (center + length * 0.32, 0, height - 0.12), (3.9, width * 1.04, 0.22), "paint")
    model.panel((center + length * 0.32, 0, 3.3), (3.68, width * 0.86, 0.75), "glass")
    model.panel((center + length * 0.32, 0, 3.3), (2.4, width * 1.02, 0.75), "glass")
    model.panel((center - 2.1, 0, 1.9), (length * 0.745, width * 0.76, 0.5), "paint", True)
    if model.want(1):
        for offset in (-0.4, -0.27, -0.14, -0.01):
            pos = center + offset * length
            model.rod((pos, 0, 3.7), (pos, 0, 4), 0.78, "metal_dark")
        solid(model, (center + length * 0.13, 0, 3.7), (1.4, 0.7, 0.8), "metal_dark")
        for side in (-1, 1):
            between(model, (center - 9.4, side * 1.45, 2.3), (center + 4.4, side * 1.45, 2.3), (0.1, 0.1), "steel_bare")
    if model.want(2):
        for index in range(-9, 4):
            pos = center + index * length * 0.05
            for side in (-1, 1):
                model.panel((pos, side * 1.45, 1.8), (0.09, 0.09, 1.05), "steel_bare")
                model.panel((pos, side * width * 0.372, 3), (0.62, 0.05, 0.9), "metal_dark")
        for side in (-1, 1):
            model.panel((center + length * 0.5, side * 0.9, 1.3), (0.3, 0.4, 0.4), "rubber")


def cargo(model, center):
    length, width = model.spec["length"], model.spec["width"]
    model.panel((center, 0, 1.05), (length, width * 0.86, 0.4), "metal_dark")
    for sign, shade, run in ((1, "glass", 0.33), (-1, "sensor", 0.62)):
        pos = center + (length * 0.32 if sign > 0 else -length * 0.18)
        model.panel((pos, 0, 2.66), (length * run * 0.97, width * 0.92, 2.8), shade)
        if model.want(1):
            for end in (-1, 1):
                spot = pos + end * length * run * 0.48
                model.panel((spot, 0, 2.66), (0.22, width * 0.95, 2.86), "paint")
        if model.want(2):
            count = 8 if sign > 0 else 15
            for index in range(1, count):
                spot = pos + length * run * 0.96 * (index / count - 0.5)
                model.panel((spot, 0, 2.66), (0.16, width * 0.945, 2.5), shade)


def section(model):
    detail = model.level["detail"]
    if model.name != "pod_vactrain":
        return BOXY[min(detail, 2)]
    count = (7, 10, 16, 16)[detail]
    angles = [math.tau * (index + 0.5) / count for index in range(count)]
    return [(0.5 * math.cos(angle), 0.5 + 0.5 * math.sin(angle)) for angle in angles]


def rings(model, center, stations, floor):
    width, height = model.spec["width"], model.spec["height"]
    return [
        [(center + pos, lat * wide * width, floor + high * top * (height - floor)) for lat, high in section(model)]
        for pos, wide, top in stations
    ]


def passenger(model, center, name):
    length = model.spec["length"]
    floor = FLOOR[model.name]
    sign = -1 if name == "tail" else 1
    nose = NOSES[model.name]
    if name == "wagon":
        stations = [(-length / 2, 1, 1), (length / 2, 1, 1)]
    else:
        if not model.want(1):
            nose = [*nose[:3], nose[-1]] if len(nose) > 4 else nose[:3]
        stations = [(-sign * length / 2, 1, 1)]
        stations += [(sign * (length / 2 - back), wide, top) for back, wide, top in nose]
    model.add(loft(rings(model, center, stations, floor)))
    solid_run = length if name == "wagon" else length - nose[0][0]
    middle = center if name == "wagon" else center - sign * nose[0][0] / 2
    if name != "wagon":
        screen(model, center, stations, floor)
    livery(model, middle, solid_run, name, sign)


def screen(model, center, stations, floor):
    profile = section(model)
    limit = 0.74 if model.name != "pod_vactrain" else 0.62
    keep = [index for index, (_, high) in enumerate(profile) if high >= limit]
    first = 1 if model.name != "train_electric" else 2
    pair = (
        stations[first : first + 3]
        if model.name in ("train_highspeed", "train_maglev")
        else stations[first : first + 2]
    )
    grown = [(pos + (0.05 if pos > 0 else -0.05), wide * 1.01, top * 1.015) for pos, wide, top in pair]
    if model.name == "train_highspeed":
        grown = [(pos, wide, top) for pos, wide, top in grown[1:]]
    mesh = rings(model, center, grown, floor)
    verts = [ring[index] for ring in mesh for index in keep]
    count = len(keep)
    faces = []
    for row in range(len(mesh) - 1):
        faces += [
            (row * count + i, row * count + i + 1, (row + 1) * count + i + 1, (row + 1) * count + i)
            for i in range(count - 1)
        ]
    model.add((verts, faces), "glass")


def livery(model, middle, run, name, sign):
    width, height = model.spec["width"], model.spec["height"]
    floor = FLOOR[model.name]
    body = height - floor
    if model.name == "pod_vactrain":
        for index in range(3 if model.want(1) else 2):
            pos = middle + run * (index / (2 if model.want(1) else 1) - 0.5) * 0.84
            hoop(model, pos, 0.42, 1.03, "glass", index == 1 and model.want(1))
        model.panel((middle, 0, floor + body * 1.0), (run * 0.96, width * 0.24, 0.16), "canvas")
        return
    bands = {
        "train_electric": ((0.56, 0.26, "glass", 0.94), (0.16, 0.2, "canvas", 1)),
        "train_highspeed": ((0.6, 0.17, "glass", 0.97), (0.4, 0.1, "canvas", 1), (0.08, 0.14, "canvas", 1)),
        "train_maglev": ((0.58, 0.24, "glass", 1), (0.14, 0.3, "canvas", 1)),
    }[model.name]
    for level, high, shade, share in bands:
        model.panel((middle, 0, floor + body * level), (run * share, width * 1.012, body * high), shade)
    if model.name == "train_maglev":
        model.panel((middle, 0, height), (run, width * 0.52, 0.12), "metal_dark")
    if model.name == "train_electric":
        commuter(model, middle, run, name)
    elif model.want(2):
        step = 1.9 if model.name == "train_highspeed" else 3.2
        count = int(run * 0.94 / step)
        for index in range(count + 1):
            pos = middle + (index - count / 2) * step
            level, high = bands[0][0], bands[0][1]
            model.panel((pos, 0, floor + body * level), (0.42, width * 1.018, body * high), "paint")
    if model.name == "train_highspeed" and name == "wagon":
        pantograph(model, middle, height)
        if model.want(1):
            for side in (-1, 1):
                solid(
                    model,
                    (middle + side * run * 0.32, 0, height - 0.06),
                    (4.6, width * 0.5, 0.34),
                    "steel_bare",
                    0,
                    0.9,
                )


def commuter(model, middle, run, name):
    width, height = model.spec["width"], model.spec["height"]
    floor = FLOOR[model.name]
    doors = 4 if model.want(1) else 0
    for index in range(doors):
        pos = middle + run * ((index + 0.5) / doors - 0.5)
        model.panel((pos, 0, floor + 1.32), (1.9, width * 1.022, 2.24), "canvas")
        if model.want(2):
            for half in (-1, 1):
                model.panel((pos + half * 0.45, 0, floor + 1.8), (0.55, width * 1.03, 0.86), "glass")
    count = 2 if model.want(1) else 1
    for index in range(count):
        pos = middle + run * ((index + 0.5) / count - 0.5) * (1.1 if name == "wagon" else 0.7)
        solid(model, (pos, 0, height - 0.05), (4.4, width * 0.56, 0.42), "steel_bare", 0, 0.92)
    if name == "wagon":
        pantograph(model, middle, height)


def pantograph(model, pos, height):
    if not model.want(1):
        return
    for half in (-1, 1):
        between(
            model, (pos - 0.9, half * 0.5, height), (pos + 0.8, half * 0.42, height + 0.8), (0.14, 0.12), "metal_dark"
        )
        between(
            model,
            (pos + 0.8, half * 0.42, height + 0.8),
            (pos - 0.5, half * 0.36, height + 1.5),
            (0.12, 0.1),
            "metal_dark",
        )
    model.panel((pos - 0.5, 0, height + 1.54), (0.36, 1.9, 0.1), "metal_dark")


def hoop(model, pos, run, grow, shade, accent=False):
    width, height = model.spec["width"], model.spec["height"]
    floor = FLOOR[model.name]
    mid = (height + floor) / 2
    mesh = []
    for end in (-run / 2, run / 2):
        mesh.append(
            [
                (pos + end, lat * width * grow, mid + (high - 0.5) * (height - floor) * grow)
                for lat, high in section(model)
            ]
        )
    model.add(loft(mesh), shade, float(accent))
