import math

from uk_geo import loft


def position(model, distance, offset, top):
    length = model.spec["length"]
    if model.spec["shape"] != "curve":
        return (distance - length / 2, offset, top)
    radius = length / (math.pi / 6)
    angle = (distance - length / 2) / radius
    return ((radius - offset) * math.sin(angle), radius - (radius - offset) * math.cos(angle), top)


def track(model, profile, material, accent=False):
    divisions = (4, 8, 16, 24)[model.level["detail"]] if model.spec["shape"] == "curve" else 1
    rings = []
    for index in range(divisions + 1):
        distance = model.spec["length"] * index / divisions
        rings.append([position(model, distance, offset, top) for offset, top in profile])
    model.add(loft(rings, cap=False), material, float(accent))


def beam(model, center, size, material):
    offset, height = center
    half, rise = size[0] / 2, size[1] / 2
    profile = [
        (offset - half, height - rise),
        (offset + half, height - rise),
        (offset + half, height + rise),
        (offset - half, height + rise),
    ]
    track(model, profile, material)


def marker(model, center, size, material):
    distance, offset, top = center
    length, width, depth = size
    angle = (distance / model.spec["length"] - 0.5) * math.pi / 6 if model.spec["shape"] == "curve" else 0
    point = position(model, distance, offset, top)
    model.panel(point, (length, width, depth), material, False, (0, 0, angle))


def roadside(model, center, size, material):
    if model.spec["shape"] != "junction" or center[0] < 0:
        beam(model, center, size, material)
        return
    span = (model.spec["length"] - model.spec["width"]) / 2
    for side in (-1, 1):
        model.panel((side * (model.spec["length"] - span) / 2, *center), (span, *size), material)


def line_width(model):
    return (0.55, 0.36, 0.24)[min(model.level["detail"], 2)]


def road(model, width, top):
    beam(model, (0, top - 0.16), (width, 0.32), "metal_dark")
    if width > 10:
        roadside(model, (0, top + 0.28), (0.85, 0.56), "steel_bare")
    line = line_width(model)
    model.painting = True
    for side in (-1, 1):
        roadside(model, (side * (width / 2 - 0.5), top + 0.025), (line, 0.05), "paint")
    for station in range(3, model.spec["length"], 6):
        for lane in (-5, 5) if width > 10 else (0,):
            marker(model, (station, lane, top + 0.035), (3, line, 0.07), "paint")
    model.painting = False
    if width > 10 and model.want(2):
        for side in (-1, 1):
            roadside(model, (side * (width / 2 - 0.1), top + 0.72), (0.16, 0.24), "steel_bare")
            for station in range(2, model.spec["length"], 4):
                if side > 0 and model.spec["shape"] == "junction" and abs(station - 48) < width / 2:
                    continue
                marker(model, (station, side * (width / 2 - 0.1), top + 0.33), (0.17, 0.17, 0.66), "metal_dark")


def rails(model, width, top):
    beam(model, (0, top - 0.16), (width, 0.32), "rubber" if model.spec["mode"] == "rail" else "steel_bare")
    for side in (-1, 1):
        beam(model, (side * 0.74, top + 0.24), (0.18, 0.22), "metal_dark")
    spacing = 0.75 if model.want(2) else 2 if model.want(1) else 3
    model.painting = not model.want(1)
    for index in range(int(model.spec["length"] / spacing)):
        marker(
            model,
            ((index + 0.5) * spacing, 0, top + 0.07),
            (0.29 if model.want(1) else 1, 2.7, 0.14 if model.want(1) else 0.04),
            "steel_bare",
        )
    model.painting = False


def guide(model, width, top):
    beam(model, (0, top - 0.16), (width, 0.32), "steel_bare")
    if model.spec["mode"] == "maglev":
        beam(model, (0, top + 0.55), (2.1, 1.1), "metal_dark")
        beam(model, (0, top + 1.2), (3.4, 0.25), "paint")
        return
    count = (6, 8, 14, 20)[model.level["detail"]]
    profile = [
        (2.55 * math.sin(index * math.tau / count), top + 2.55 + 2.55 * math.cos(index * math.tau / count))
        for index in range(count)
    ]
    track(model, profile[::-1], "glass")
    if model.want(2):
        for station in range(4, model.spec["length"], 8):
            start = position(model, station - 0.32, 0, top + 2.55)
            end = position(model, station + 0.32, 0, top + 2.55)
            model.rod(start, end, 2.72, "steel_bare")
