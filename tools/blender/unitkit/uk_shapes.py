import math

from uk_geo import loft

QUAD = [(-1, -1), (1, -1), (1, 1), (-1, 1)]


def place(points, spot, yaw=0.0):
    east, north, base = spot
    cos, sin = math.cos(yaw), math.sin(yaw)
    return [(east + pos * cos - lat * sin, north + pos * sin + lat * cos, base + high) for pos, lat, high in points]


def offset(spot, shift, yaw=0.0):
    return place([shift], spot, yaw)[0]


def rectangle(width, depth, high):
    return [(pos * width / 2, lat * depth / 2, high) for pos, lat in QUAD]


def solid(model, spot, size, material="paint", yaw=0.0, taper=1.0, accent=False):
    width, depth, height = size
    points = rectangle(width, depth, 0) + rectangle(width * taper, depth * taper, height)
    faces = [(index, (index + 1) % 4, (index + 1) % 4 + 4, index + 4) for index in range(4)]
    model.add((place(points, spot, yaw), [*faces, (4, 5, 6, 7)]), material, float(accent))


def wrap(model, spot, size, material="glass", yaw=0.0):
    width, depth, height = size
    points = rectangle(width, depth, 0) + rectangle(width, depth, height)
    faces = [(index, (index + 1) % 4, (index + 1) % 4 + 4, index + 4) for index in range(4)]
    model.add((place(points, spot, yaw), faces), material)


def sheet(model, spot, size, material, yaw=0.0, accent=False):
    points = rectangle(size[0], size[1], 0)
    model.add((place(points, spot, yaw), [(0, 1, 2, 3)]), material, float(accent))


def gable(model, spot, size, material="canvas", yaw=0.0, wall="paint"):
    width, depth, rise = size
    half, deep = width / 2, depth / 2
    points = [(-half, -deep, 0), (half, -deep, 0), (half, deep, 0), (-half, deep, 0), (-half, 0, rise), (half, 0, rise)]
    placed = place(points, spot, yaw)
    model.add((placed, [(0, 1, 5, 4), (2, 3, 4, 5)]), material)
    model.add((placed, [(1, 2, 5), (3, 0, 4)]), wall)


def hip(model, spot, size, material="canvas", yaw=0.0, ridge=0.45):
    width, depth, rise = size
    points = rectangle(width, depth, 0)
    half = width * ridge / 2
    if ridge == 0:
        points.append((0, 0, rise))
        faces = [(index, (index + 1) % 4, 4) for index in range(4)]
    else:
        points += [(-half, 0, rise), (half, 0, rise)]
        faces = [(0, 1, 5, 4), (1, 2, 5), (2, 3, 4, 5), (3, 0, 4)]
    model.add((place(points, spot, yaw), faces), material)


def turned(model, spot, profile, material, count=None, squash=1.0, phase=0.0):
    count = count or model.seg()
    east, north, base = spot
    rings = profile[:-1] if profile[-1][0] == 0 else profile
    verts = []
    for radius, high in rings:
        for index in range(count):
            angle = phase + math.tau * index / count
            verts.append((east + radius * math.cos(angle), north + radius * squash * math.sin(angle), base + high))
    faces = []
    for row in range(len(rings) - 1):
        low, top = row * count, (row + 1) * count
        faces += [(low + i, low + (i + 1) % count, top + (i + 1) % count, top + i) for i in range(count)]
    last = (len(rings) - 1) * count
    if len(rings) < len(profile):
        verts.append((east, north, base + profile[-1][1]))
        faces += [(last + i, last + (i + 1) % count, len(verts) - 1) for i in range(count)]
    else:
        faces.append(tuple(range(last, last + count)))
    model.add((verts, faces), material)


def dome(model, spot, radius, material="paint", rise=1.0, count=None):
    steps = (2, 3, 5, 6)[model.level["detail"]]
    profile = [
        (radius * math.cos(math.pi / 2 * step / steps), radius * rise * math.sin(math.pi / 2 * step / steps))
        for step in range(steps)
    ]
    turned(model, spot, [*profile, (0, radius * rise)], material, count)


def onion(model, spot, radius, material="paint"):
    profile = [(0.8, 0), (1, 0.35), (0.94, 0.75), (0.5, 1.2), (0.12, 1.55), (0, 1.9)]
    if not model.want(1):
        profile = [(0.82, 0), (1, 0.5), (0.5, 1.2), (0, 1.9)]
    turned(model, spot, [(run * radius, high * radius) for run, high in profile], material)


def ball(model, center, radius, material="paint", count=None):
    steps = (3, 4, 7, 9)[model.level["detail"]]
    profile = []
    for step in range(1, steps):
        angle = math.pi * step / steps
        profile.append((radius * math.sin(angle), -radius * math.cos(angle)))
    turned(model, center, [*profile, (0, radius)], material, count)


def ring(model, spot, radius, tube, material, count=None):
    around = count or (8, 14, 28, 36)[model.level["detail"]]
    sides = (4, 5, 8, 10)[model.level["detail"]]
    east, north, base = spot
    verts, faces = [], []
    for index in range(around):
        angle = math.tau * index / around
        for side in range(sides):
            turn = math.tau * (side + 0.5) / sides
            reach = radius + tube * math.cos(turn)
            verts.append(
                (east + reach * math.cos(angle), north + reach * math.sin(angle), base + tube * math.sin(turn))
            )
    for index in range(around):
        low, top = index * sides, (index + 1) % around * sides
        faces += [(low + i, top + i, top + (i + 1) % sides, low + (i + 1) % sides) for i in range(sides)]
    model.add((verts, faces), material)


def heap(model, spot, size, material, yaw=0.0):
    width, depth, rise = size
    count = (6, 8, 14, 16)[model.level["detail"]]
    straight = (width - depth) / 2
    rings = []
    for scale, high in ((1, 0), (0.52, rise * 0.62), (0.1, rise)):
        line = []
        for index in range(count):
            angle = math.tau * (index + 0.5) / count
            shift = straight if math.cos(angle) > 0 else -straight
            line.append((shift + math.cos(angle) * depth / 2 * scale, math.sin(angle) * depth / 2 * scale, high))
        rings.append(place(line, spot, yaw))
    model.add(loft(rings), material)


def between(model, start, end, size, material):
    run = [b - a for a, b in zip(start, end)]
    flat = math.hypot(run[0], run[1])
    center = tuple((a + b) / 2 for a, b in zip(start, end))
    length = math.hypot(flat, run[2])
    model.panel(center, (length, *size), material, rot=(0, -math.atan2(run[2], flat), math.atan2(run[1], run[0])))
