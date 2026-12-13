import math

from uk_geo import loft
from uk_hub_model import crane


def blade(model, center, angle):
    east, north, height = center
    radial, lateral = math.cos(angle), math.sin(angle)
    sections = [(2, 1.2, 0), (13, 2.6, -0.7), (49, 0.28, 1.8)]
    if model.want(1):
        sections.insert(2, (33, 1.55, 0.4))
    if model.want(2):
        sections.insert(1, (7, 1.88, -0.3))
    rings = []
    for span, width, sweep in sections:
        ring = []
        count = model.seg(True)
        for index in range(count):
            phase = index * math.tau / count
            offset = width * math.cos(phase) + sweep
            ring.append(
                (
                    east + span * radial - offset * lateral,
                    north + width * 0.34 * math.sin(phase),
                    height + span * lateral + offset * radial,
                )
            )
        rings.append(ring)
    model.add(loft(rings), "paint")
    if model.want(2):
        end = (east + 47 * radial - 1.7 * lateral, north, height + 47 * lateral + 1.7 * radial)
        model.panel(end, (2, 0.55, 0.95), "canvas", True, (0, -angle, 0))


def rotor(model, center):
    east, north, height = center
    model.rod((east, north + 2, height), (east, north - 2.5, height), 3.4, "paint", tip=1)
    for index in range(3):
        blade(model, center, math.pi / 2 + index * math.tau / 3)


def tower(model):
    model.rod((0, 0, 0), (0, 0, 89), 3, "paint", tip=1.8)
    model.panel((0, 1, 90), (5, 11, 5), "steel_bare")
    if model.want(1):
        model.panel((0, 3, 92.6), (4, 5, 0.45), "canvas", True)
        model.rod((0, 0, 0), (0, 0, 3), 3.5, "metal_dark")
    if model.want(2):
        for height in range(10, 86, 10):
            model.rod((0, 0, height), (0, 0, height + 0.25), 3.1 - height * 0.0134, "steel_bare")
        for side in (-1, 1):
            for index in range(8):
                model.panel((side * 2.5, index * 0.53, 90), (0.2, 0.23, 2), "metal_dark")


def wind(model):
    tower(model)
    if model.name == "energy_wind_offshore":
        model.rod((0, 0, 0), (0, 0, 9), 4.6, "canvas")
        model.rod((0, 0, 9), (0, 0, 10), 6, "metal_dark")
    model.part("wind_rotor", (0, -6, 90))
    rotor(model, (0, -6, 90))


def standalone_crane(model):
    crane(model, 0, "")
    model.verts = [(east, north - 68, height - 3) for east, north, height in model.verts]
    model.group_ids = [index - 1 for index in model.group_ids]
    model.pivots = {"body": (0, 0, 0), "trolley": (0, 40, 42), "spreader": (0, 40, 19)}
    model.active = 2


def build(model):
    if model.name == "part_gantry_crane":
        standalone_crane(model)
    elif model.name == "part_wind_rotor":
        model.part("wind_rotor", (0, 0, 0))
        rotor(model, (0, 0, 0))
    elif model.name == "part_wind_tower":
        tower(model)
    else:
        wind(model)
