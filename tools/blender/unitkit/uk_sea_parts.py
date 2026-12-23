import math

from uk_geo import loft


def dimensions(model):
    return tuple(model.spec[key] for key in ("length", "beam", "deck"))


def contour(stations):
    return [(pos, -width) for pos, width in stations] + [(pos, width) for pos, width in reversed(stations)]


def hull(model, stations, width, height):
    length = model.spec["length"]
    outline = [(pos * length, lat * width) for pos, lat in contour(stations)]
    rings = [(0, 0.78, 0.95), (0.17, 0.85, 0.96), (0.88, 0.99, 1), (1, 1, 1)]
    shades = model.spec.get("hull", ["rubber", "paint", "metal_dark"])
    for lower, upper, material in zip(rings, rings[1:], shades):
        model.add(
            loft(
                [[(pos * run, lat * span, high * height) for pos, lat in outline] for high, span, run in (lower, upper)]
            ),
            material,
        )


def block(model, center, size, taper):
    run, span, high = size
    pos, lat, base = center
    outline = contour([(-0.5, 0.34), (-0.41, 0.5), (0.36, 0.5), (0.5, 0.28)])
    model.add(
        loft(
            [
                [(pos + run * along * scale, lat + span * across * scale, level) for along, across in outline]
                for scale, level in [(1, base), (taper, base + high)]
            ]
        )
    )


def bridge(model, center, scale):
    pos, lat, base = center
    block(model, center, (1.16 * scale, scale, 0.61 * scale), 0.72)
    model.panel((pos, lat, base + 0.68 * scale), (0.78 * scale, 0.77 * scale, 0.15 * scale), "glass")
    model.panel((pos, lat, base + 0.77 * scale), (0.86 * scale, 0.84 * scale, 0.055 * scale))
    model.panel((pos + 0.16 * scale, lat, base + 0.805 * scale), (0.37 * scale, 0.68 * scale, 0.024 * scale), team=True)
    if model.want(1):
        for side in [-1, 1]:
            bridge_detail(model, center, scale, side)
    mast(model, (pos - 0.21 * scale, lat, base + 0.79 * scale), scale)


def bridge_detail(model, center, scale, side):
    pos, lat, base = center
    offset = lat + side * 0.39 * scale
    for index in range(-3, 4):
        model.panel(
            (pos + index * 0.12 * scale, offset, base + 0.68 * scale), (0.02 * scale, 0.033 * scale, 0.16 * scale)
        )
    if model.want(2):
        for index in range(-4, 5):
            model.panel(
                (pos + 0.395 * scale, lat + index * 0.089 * scale, base + 0.68 * scale),
                (0.027 * scale, 0.022 * scale, 0.16 * scale),
            )
        model.rod((pos, offset, base + 0.79 * scale), (pos, offset, base + 0.91 * scale), 0.046 * scale, "steel_bare")
        model.panel((pos, lat + 0.454 * scale * side, base + 0.6 * scale), (0.43 * scale, 0.25 * scale, 0.055 * scale))


def mast(model, center, scale):
    pos, lat, base = center
    apex = base + 0.88 * scale
    block(model, center, (0.31 * scale, 0.29 * scale, 0.88 * scale), 0.3)
    if model.want(1):
        for index in range(3):
            top = base + (0.27 + 0.21 * index) * scale
            model.panel((pos, lat, top), (0.09 * scale, (0.83 - 0.12 * index) * scale, 0.032 * scale), "metal_dark")
            if model.want(2):
                for side in [-1, 1]:
                    offset = lat + side * (0.38 - 0.06 * index) * scale
                    model.rod((pos, offset, top), (pos, offset, top + 0.17 * scale), scale * 0.012, "steel_bare", True)
    model.part("radar_dish", (pos, lat, apex))
    model.panel((pos, lat, apex + 0.064 * scale), (0.076 * scale, 0.55 * scale, 0.14 * scale), "metal_dark")
    if model.want(1):
        model.panel(
            (pos + 0.04 * scale, lat, apex + 0.064 * scale), (0.013 * scale, 0.46 * scale, 0.085 * scale), "steel_bare"
        )
    model.part("body", (0, 0, 0))


def landing_mark(model, center, radius):
    pos, lat, base = center
    for side in [-1, 1]:
        model.panel((pos + side * radius * 0.29, lat, base), (0.13 * radius, 0.88 * radius, 0.05), "steel_bare")
    model.panel(center, (0.46 * radius, 0.13 * radius, 0.05), "steel_bare")
    if model.want(1):
        count = 32 if model.want(2) else 16
        for index in range(count):
            angle = math.tau * index / count
            offset = (pos + radius * math.cos(angle), lat + radius * math.sin(angle), base)
            model.panel(
                offset, (0.074 * radius, 2 * radius * math.tan(math.pi / count), 0.05), "steel_bare", rot=(0, 0, angle)
            )


def deck_boxes(model, center, size):
    pos, lat, base = center
    run, span, high = size
    model.panel((pos, lat, base + 0.45 * high), size)
    if model.want(1):
        model.panel((pos, lat, base + high), (0.91 * run, 0.82 * span, 0.13 * high), "metal_dark")
    if model.want(2):
        for index in range(-3, 4):
            model.panel((pos + index * 0.13 * run, lat, base + 1.08 * high), (0.054 * run, 0.84 * span, 0.12 * high))
