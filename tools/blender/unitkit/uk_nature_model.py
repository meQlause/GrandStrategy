import math
import random

from uk_geo import cyl, loft
from uk_sample_green import forest, tree


def build(model):
    kind = model.spec.get("biome", "temperate")
    if kind == "temperate":
        forest(model)
        return
    rng = random.Random(model.spec["seed"])
    for index in range(model.spec["count"]):
        angle = index * 2.39996 + rng.uniform(-0.117, 0.117)
        reach = math.sqrt(index) * rng.uniform(4.91, 6.32)
        pos = math.cos(angle) * reach
        lat = math.sin(angle) * reach * model.spec["aspect"]
        height = model.spec["height"] * rng.uniform(0.74, 1.185)
        location = (pos, lat, height)
        if kind == "palm" or (kind == "tropical" and index % 4 == 1):
            palm(model, location, angle)
        elif kind == "boreal":
            spruce(model, location, angle)
        else:
            tree(model, location, False, random.Random(index))


def spruce(model, location, angle):
    pos, lat, high = location
    count = (4, 5, 8, 11)[model.level["detail"]]
    model.add(
        cyl((pos, lat, 0), (pos, lat, 0.789 * high), high * 0.021, count if model.want(1) else 3, high * 0.009),
        "rubber",
    )
    tiers = (1, 2, 4, 5)[model.level["detail"]]
    for tier in range(tiers):
        slope = tier / tiers
        height = high * (0.147 + 0.658 * slope)
        peak = high if tier == tiers - 1 else high * min(1, 0.147 + 0.658 * slope + 1.13 / tiers)
        width = high * 0.218 * (1 - 0.65 * slope)
        outline = []
        for index in range(count):
            phase = angle + math.tau * (index + tier * 0.291) / count
            radius = width * (1 + 0.106 * math.cos(phase * 3))
            outline.append((math.cos(phase) * radius, math.sin(phase) * radius))
        profile = [(height, 1), (peak, 0.035)]
        if model.want(2):
            profile.insert(0, (height - width * 0.21, 0.54))
        model.add(
            loft(
                [
                    [(pos + along * scale, lat + across * scale, level) for along, across in outline]
                    for level, scale in profile
                ]
            ),
            "sensor",
        )


def palm(model, location, angle):
    pos, lat, high = location
    top = (pos + 0.087 * high * math.cos(angle), lat + 0.087 * high * math.sin(angle), high * 0.83)
    segments = (3, 5, 7, 11)[model.level["detail"]]
    model.add(cyl((pos, lat, 0), top, high * 0.022, segments, high * 0.014), "rubber")
    if not model.want(1):
        silhouette(model, top, angle, high)
        return
    count = 11 if model.want(2) else 6
    for index in range(count):
        phase = angle + index * 2.39996
        frond(model, top, phase, (high, index / count))


def silhouette(model, top, angle, high):
    pos, lat, base = top
    points = [(pos, lat, base + 0.135 * high), (pos, lat, base - 0.065 * high)]
    faces = []
    for index in range(10):
        phase = angle + math.tau * index / 10
        radius = high * (0.15 if index % 2 else 0.394)
        points.append((pos + math.cos(phase) * radius, lat + math.sin(phase) * radius, base - 0.12 * radius))
        start, end = index + 2, (index + 1) % 10 + 2
        faces.extend([(0, start, end), (1, end, start)])
    model.add((points, faces), "sensor")


def frond(model, top, angle, shape):
    pos, lat, base = top
    high, slope = shape
    along, across = math.cos(angle), math.sin(angle)
    profile = [(0, 0.018, 0), (0.46, 0.086, 0.108), (1, 0.011, -0.089)]
    if model.want(2):
        profile.insert(2, (0.773, 0.059, 0.041))
    rings = []
    for run, span, rise in profile:
        radius = high * run * (0.426 - 0.193 * slope)
        center = base + high * (rise + run * slope * 0.228)
        points = [(-span, 0), (0, 0.026), (span, 0), (0, -0.011)]
        rings.append(
            [
                (
                    pos + along * radius - across * offset * high,
                    lat + across * radius + along * offset * high,
                    center + level * high,
                )
                for offset, level in points
            ]
        )
    model.add(loft(rings), "sensor")
