import math

from uk_network_path import beam, guide, line_width, marker, rails, road
from uk_shapes import between


def supports(model, width, top):
    beam(model, (0, top - 0.92), (width * 0.84, 1.2), "steel_bare")
    for station in range(12, model.spec["length"], 24):
        marker(model, (station, 0, (top - 1.52) / 2), (2.5, width * 0.37, top - 1.52), "steel_bare")
        if model.want(1):
            marker(model, (station, 0, top - 2.1), (3.4, width * 0.85, 1.2), "paint")
            marker(model, (station, 0, 0.5), (5, width * 0.63, 1), "metal_dark")


def bridge(model, width, top):
    count = 10 if model.want(2) else 6 if model.want(1) else 2
    for side in (-1, 1):
        offset = side * (width / 2 + 0.5)
        beam(model, (offset, top + 0.5), (1, 2), "canvas")
        for station in (12, 84):
            marker(model, (station, offset, top + 6), (2.5, 1.4, 20), "paint")
        spots = [12 + 72 * index / count for index in range(count + 1)]
        line = [(station - 48, offset, top + hang(station)) for station in spots]
        line = [(-47.5, offset, top + 1.4), *line, (47.5, offset, top + 1.4)]
        for start, end in zip(line, line[1:]):
            between(model, start, end, (0.9, 0.9), "canvas")
        if model.want(2):
            for station in range(16, 84, 4):
                rise = hang(station)
                marker(model, (station, offset, top + rise / 2), (0.28, 0.35, rise), "metal_dark")
    if model.want(1):
        for station in (12, 84):
            marker(model, (station, 0, top + 14.6), (1.6, width + 1, 1.4), "paint")


def hang(station):
    return 2.6 + 12.4 * ((station - 48) / 36) ** 2


def junction(model, width, top):
    mode = model.spec["mode"]
    length = model.spec["length"] / 2
    edge = width / 2
    span = length - edge
    center = (length + edge) / 2
    base = "metal_dark" if mode in ("road", "highway") else "steel_bare"
    if mode == "rail":
        base = "rubber"
    model.panel((0, center, top - 0.16), (width, span, 0.32), base)
    if top > 2:
        model.panel((0, center, top - 0.92), (width * 0.84, span, 1.2), "steel_bare")
        model.panel((0, 36, (top - 1.52) / 2), (width * 0.37, 2.5, top - 1.52), "steel_bare")
    if mode in ("road", "highway"):
        road_turn(model, center, span, top)
    elif mode in ("rail", "rail_highspeed"):
        rail_turn(model, width, top)
    else:
        transit_turn(model, center, span, top)


def road_turn(model, center, span, top):
    width = model.spec["width"]
    if width > 10:
        model.panel((0, center, top + 0.28), (0.85, span, 0.56), "steel_bare")
    line = line_width(model)
    model.painting = True
    for side in (-1, 1):
        model.panel((side * (width / 2 - 0.5), center, top + 0.025), (line, span, 0.05), "paint")
    for station in range(45, int(width / 2) + 2, -6):
        for lane in (-5, 5) if width > 10 else (0,):
            model.panel((lane, station, top + 0.035), (line, 3, 0.07), "paint")
    model.painting = False


def rail_turn(model, width, top):
    for side in (-1, 1):
        if not model.want(1):
            if side > 0:
                model.panel((0, 24 + width / 4, top + 0.12), (1.6, 48 - width / 2, 0.24), "metal_dark")
            continue
        model.panel((side * 0.74, 30, top + 0.24), (0.18, 36, 0.22), "metal_dark")
        for step in range(8):
            angle = (step + 0.5) * math.pi / 16
            radius = 12 + side * 0.74
            center = (-12 + radius * math.sin(angle), 12 - radius * math.cos(angle), top + 0.24)
            model.panel(center, (radius * 0.2, 0.18, 0.22), "metal_dark", rot=(0, 0, angle))
    model.panel((-5, 6, top - 0.23), (10, 12, 0.32), "rubber" if model.spec["mode"] == "rail" else "steel_bare")
    spacing = 0.75 if model.want(2) else 2 if model.want(1) else 3
    model.painting = not model.want(1)
    for step in range(int(36 / spacing)):
        size = (2.7, 0.29 if model.want(1) else 1, 0.14 if model.want(1) else 0.04)
        model.panel((0, 47.6 - step * spacing, top + 0.07), size, "steel_bare")
    model.painting = False


def transit_turn(model, center, span, top):
    if model.spec["mode"] == "maglev":
        model.panel((0, center, top + 0.55), (2.1, span, 1.1), "metal_dark")
        model.panel((0, center, top + 1.2), (3.4, span, 0.25), "paint")
    else:
        from uk_geo import lathe

        count = (6, 8, 14, 20)[model.level["detail"]]
        model.add(lathe((0, 0, top + 2.55), (0, 1, 0), [(0, 2.55), (48, 2.55)], count), "glass")
    model.panel((0, 0, top + 2.8), (15, 14, 5.6), "paint")
    model.panel((0, 0, top + 6), (16, 15, 0.9), "canvas")


def build(model):
    mode = model.spec["mode"]
    shape = model.spec["shape"]
    width = model.spec["width"]
    top = 10 if shape == "bridge" else 7 if mode in ("maglev", "rail_highspeed", "vactrain") else 0.32
    if top > 2:
        supports(model, width, top)
    builder = {
        "road": road,
        "highway": road,
        "rail": rails,
        "rail_highspeed": rails,
        "maglev": guide,
        "vactrain": guide,
    }[mode]
    builder(model, width, top)
    if shape == "bridge" and model.name != "net_bridge":
        bridge(model, width, top)
    elif model.name == "net_bridge":
        for side in (-1, 1):
            beam(model, (side * (width / 2 + 0.4), top + 0.3), (0.8, 1.5), "paint")
    if shape == "junction":
        junction(model, width, top)
