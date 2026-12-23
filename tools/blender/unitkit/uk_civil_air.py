import math

from uk_air_model import fuselage
from uk_geo import prism_xy, prism_xz


def aircraft(model):
    length, radius = model.spec["length"], model.spec["radius"]
    turbo = model.name == "plane_turboprop"
    body = [
        (-0.5, 0.098, 1.45, 0.16),
        (-0.4, 0.47, 1.29, 0.57),
        (-0.28, 1, 1, 1),
        (0.328, 1, 1, 1),
        (0.415, 0.85, 0.966, 0.83),
        (0.476, 0.56, 0.832, 0.45),
        (0.5, 0.08, 0.793, 0.08),
    ]
    fuselage(model, body)
    outline = [(-0.491, 1.33), (-0.466, 3.69), (-0.404, 3.69), (-0.299, 1.611)]
    wide = model.name == "plane_wide"
    if wide:
        outline = [(pos, high * 1.12) for pos, high in outline]
        hump = [(0.08, 0.5, 1.6, 0.5), (0.16, 0.72, 1.62, 0.68), (0.33, 0.72, 1.62, 0.7), (0.41, 0.52, 1.4, 0.54)]
        fuselage(model, [*hump, (0.45, 0.3, 1.15, 0.3)] if model.want(1) else hump[::3])
        if model.want(1):
            for side in (-1, 1):
                model.panel(
                    (0.25 * length, side * 0.69 * radius, 1.88 * radius), (0.17 * length, 0.1, 0.22 * radius), "glass"
                )
    model.add(
        prism_xz([(pos * length, high * radius) for pos, high in outline], -0.117 * radius, 0.117 * radius), "canvas"
    )
    model.panel(
        (0.447 * length, 0, 1.404 * radius), (0.027 * length, 1.22 * radius, 0.174 * radius), "glass", rot=(0, 0.513, 0)
    )
    model.panel((-length * 0.433, 0, 3.37 * radius), (0.062 * length, 0.262 * radius, 0.312 * radius), "paint")
    for side in (-1, 1):
        wing(model, side, turbo)
        for index in range(2 if wide else 1):
            nacelle(model, side, turbo, index)
        if model.want(1):
            windows(model, side)
    if turbo:
        for side in (-1, 1):
            propeller(model, side)


def wing(model, side, turbo):
    length, radius = model.spec["length"], model.spec["radius"]
    tip = side * model.spec["span"] * 0.5
    sweep = 0.052 if turbo else 0.234
    altitude = radius * (1.829 if turbo else 0.58)
    nose = 0.146 - sweep
    plan = [(0.146 * length, 0), (nose * length, tip), ((nose - 0.054) * length, tip), (-0.087 * length, 0)]
    model.add(prism_xy(plan, altitude - 0.146 * radius, altitude + 0.057 * radius))
    tail = [(-0.338 * length, 0), (-0.431 * length, 0.37 * tip), (-0.492 * length, 0.37 * tip), (-0.483 * length, 0)]
    high = (3.537 if turbo else 1.472) * radius
    model.add(prism_xy(tail, high - 0.14 * radius, high))
    if model.want(1):
        model.panel(
            ((nose - 0.027) * length, tip, altitude + 0.171 * radius),
            (0.054 * length, 0.055 * radius, 0.62 * radius),
            "canvas",
            True,
            rot=(side * 0.095, 0.189, 0),
        )
        for ratio in (0.33, 0.59, 0.84):
            pos = (-0.087 + ratio * (nose + 0.033)) * length
            model.rod(
                (pos - 0.018 * length, ratio * tip, altitude - 0.12 * radius),
                (pos + 0.053 * length, ratio * tip, altitude - 0.12 * radius),
                0.073 * radius,
                "steel_bare",
                True,
            )


def nacelle(model, side, turbo, index=0):
    length, radius = model.spec["length"], model.spec["radius"]
    lat = side * model.spec["span"] * (0.178 + index * 0.14)
    high = radius * (1.426 if turbo else 0.047)
    start = length * (0.202 if turbo else 0.156 - index * 0.065)
    rear = start - length * 0.139
    size = radius * (0.381 if turbo else 0.4 if model.name == "plane_wide" else 0.56)
    model.rod((rear, lat, high), (start, lat, high), size, "steel_bare" if model.name == "plane_wide" else "canvas")
    if model.want(1):
        model.rod((start, lat, high), (start + 0.03, lat, high), size * 0.843, "rubber")
        model.rod((rear - 0.44 * size, lat, high), (rear, lat, high), size * 0.71, "metal_dark", tip=size * 0.923)
    if model.want(2):
        model.rod((start, lat, high), (start + 0.4 * size, lat, high), size * 0.29, "paint", tip=0.054 * size)
        for index in range(8):
            angle = index * math.tau / 8
            model.panel(
                (start + 0.031, lat + math.cos(angle) * 0.523 * size, high + math.sin(angle) * 0.523 * size),
                (0.061, 0.521 * size, 0.076 * size),
                "metal_dark",
                rot=(angle, 0, 0),
            )


def propeller(model, side):
    pos = model.spec["length"] * 0.202
    lat = side * model.spec["span"] * 0.178
    high = model.spec["radius"] * 1.426
    model.part("prop" if side < 0 else "prop_right", (pos, lat, high))
    for index in range(3 if model.want(1) else 2):
        model.panel(
            (pos + 0.131, lat, high),
            (0.12, 3.87, 0.203),
            "rubber",
            rot=(math.pi * index / (3 if model.want(1) else 2), 0, 0),
        )
    if model.want(1):
        model.rod((pos, lat, high), (pos + 0.616, lat, high), 0.31, "steel_bare", tip=0.062)


def windows(model, side):
    length, radius = model.spec["length"], model.spec["radius"]
    model.panel(
        (0.024 * length, 0.955 * side * radius, 0.76 * radius), (0.6 * length, 0.12 * radius, 0.2 * radius), "canvas"
    )
    if model.want(2):
        count = round(length * 0.821)
        for index in range(count):
            model.panel(
                (length * (index / count * 0.551 - 0.241), 0.993 * side * radius, 1.144 * radius),
                (0.303, 0.129, 0.407),
                "glass",
            )
    else:
        model.panel((0.032 * length, 0.982 * side * radius, 1.144 * radius), (0.555 * length, 0.124, 0.347), "glass")
    for pos in (-0.26, 0.322):
        model.panel((pos * length, 0.97 * side * radius, radius), (0.78, 0.098, radius * 0.647), "steel_bare")
