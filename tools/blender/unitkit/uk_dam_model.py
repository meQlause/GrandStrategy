import math

from uk_geo import loft, prism_xy

RADIUS = 291
SPREAD = 0.56
CREST = 86
LAKE = 80
SHORE = [(172, 32), (186, 82), (158, 134), (96, 158), (24, 148), (-44, 166), (-112, 150), (-168, 116), (-184, 66), (-170, 28)]


def point(angle, radius):
    return math.sin(angle) * radius, math.cos(angle) * radius - 252


def arc(radius, count, spread=SPREAD):
    return [point(spread * (2 * index / count - 1), radius) for index in range(count + 1)]


def build(model):
    count = (4, 10, 20, 26)[model.level["detail"]]
    wall(model, count)
    lake(model, count)
    river(model)
    spillway(model)
    powerhouse(model)


def wall(model, count):
    profile = [(0, 0), (0, CREST), (-13, CREST), (-15, 66), (-22, 34), (-34, 0)]
    if not model.want(1):
        profile = [(0, 0), (0, CREST), (-13, CREST), (-34, 0)]
    model.add(loft(sweep(profile, count)), "steel_bare")
    model.add(loft(sweep([(-2, CREST), (-2, CREST + 0.6), (-11, CREST + 0.6), (-11, CREST)], count)), "metal_dark")
    if model.want(1):
        for near, far in ((0, -1.6), (-11.4, -13)):
            rail = [(near, CREST), (near, CREST + 2.6), (far, CREST + 2.6), (far, CREST)]
            model.add(loft(sweep(rail, count)), "steel_bare")
    if model.want(2):
        for level, depth in ((24, -26.2), (46, -20.1), (66, -15.8)):
            ledge = [(depth + 3, level), (depth + 3, level + 1.6), (depth - 1.6, level + 1.6), (depth - 1.6, level)]
            model.add(loft(sweep(ledge, count)), "steel_bare")


def sweep(profile, count):
    rings = []
    for index in range(count + 1):
        angle = SPREAD * (2 * index / count - 1)
        rings.append([(*point(angle, RADIUS + offset), level) for offset, level in profile])
    return rings


def lake(model, count):
    front = arc(RADIUS - 1, count)
    middle = (0, 90)
    foot = [(middle[0] + (pos - middle[0]) * 1.3, middle[1] + (lat - middle[1]) * 1.34) for pos, lat in SHORE]
    foot[0] = (foot[0][0], -34)
    foot[-1] = (foot[-1][0], -34)
    ledge = [(middle[0] + (pos - middle[0]) * 1.08, middle[1] + (lat - middle[1]) * 1.1) for pos, lat in SHORE]
    ledge[0] = (ledge[0][0], 2)
    ledge[-1] = (ledge[-1][0], 2)
    rings = [[(*spot, 0) for spot in front + foot], [(*spot, LAKE - 1) for spot in front + ledge]]
    if model.want(1):
        half = [((a[0] + b[0]) / 2 * 1.03, (a[1] + b[1]) / 2, LAKE * 0.42) for a, b in zip(foot, ledge)]
        rings.insert(1, [*((*spot, LAKE * 0.42) for spot in front), *half])
    model.add(loft(rings), "sensor")
    if not model.want(1):
        model.add(prism_xy(front + SHORE, LAKE - 1.5, LAKE + 0.4), "glass")
        return
    sand = [(pos * 1.03, 90 + (lat - 90) * 1.03) for pos, lat in SHORE]
    model.add(prism_xy(arc(RADIUS - 1, count, SPREAD * 0.98) + sand, LAKE - 2, LAKE - 0.4), "rubber")
    model.add(prism_xy(arc(RADIUS - 1, count, SPREAD * 0.97) + SHORE, LAKE - 2, LAKE + 0.4), "glass")


def river(model):
    right = [(74, 8), (66, -24), (48, -52), (54, -88), (42, -122)]
    left = [(-10, -122), (-4, -88), (-22, -54), (-60, -26), (-74, 8)]
    bank = [(pos * 1.16 + (3 if pos > 0 else -5), lat) for pos, lat in right + left]
    model.add(prism_xy(bank, 0, 1), "sensor")
    model.add(prism_xy(right + left, 0.4, 1.7), "glass")


def spillway(model):
    if not model.want(1):
        gate(model, 0, 90)
        chute(model, 0, 0.145)
        return
    for index in range(-2, 3):
        angle = index * 0.062
        gate(model, angle)
        chute(model, angle)
    if model.want(1):
        for index in range(-3, 3):
            angle = (index + 0.5) * 0.062
            pos, lat = point(angle, RADIUS - 6)
            model.panel((pos, lat, CREST + 3), (3.4, 17, 9), "steel_bare", rot=(0, 0, -angle))
        pos, lat = point(0, RADIUS - 6)
        model.panel((pos, lat, CREST + 7.9), (112, 5, 1.2), "metal_dark")


def gate(model, angle, width=13):
    pos, lat = point(angle, RADIUS - 12)
    model.panel((pos, lat, CREST - 1.5), (width, 3.4, 8), "canvas", rot=(0, 0, -angle))


def chute(model, angle, half=0.021):
    profile = [(-14, 79), (-16.6, 66), (-23.6, 34), (-36, 1.6)] if model.want(1) else [(-19, 79), (-41, 1.6)]
    rings = []
    for offset, level in profile:
        spots = [point(angle + side * half, RADIUS + offset + near) for near in (0, 2.6) for side in (-1, 1)]
        order = [spots[0], spots[1], spots[3], spots[2]]
        rings.append([(*spot, level) for spot in order])
    model.add(loft(rings), "paint")
    if not model.want(1):
        return
    pos, lat = point(angle, RADIUS - 42)
    model.panel((pos, lat, 1.2), (13, 13, 1.9), "paint", rot=(0, 0, -angle))


def powerhouse(model):
    for side in (-1, 1):
        angle = side * 0.33
        pos, lat = point(angle, RADIUS - 50)
        turn = (0, 0, -angle)
        model.panel((pos, lat, 9), (54, 22, 18), "steel_bare", rot=turn)
        model.panel((pos, lat, 18.8), (57, 25, 2), "canvas", rot=turn)
        if model.want(1):
            front = point(angle, RADIUS - 61)
            model.panel((*front, 10), (46, 0.6, 7), "glass", rot=turn)
            for index in (-1, 0, 1):
                turned = angle + index * 0.055
                start, end = point(turned, RADIUS - 17), point(turned, RADIUS - 38)
                model.rod((*start, 60), (*end, 10), 2.9, "metal_dark", True)
        if model.want(2):
            for index in range(-3, 4):
                spot = point(angle + index * 0.026, RADIUS - 61.4)
                model.panel((*spot, 10), (1.2, 0.9, 9), "steel_bare", rot=turn)
