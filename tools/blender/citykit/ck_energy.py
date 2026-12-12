import math

import numpy as np

from ck_parts import box, frustum, mat, merge, shift
from wm_geo import wall
from ck_shapes import rotated, tint, tube_x


def lathe(profile, seg, col):
    rings = [frustum((0, 0, z0), r0, r1, z1 - z0, seg, col, cap=False)
             for (r0, z0), (r1, z1) in zip(profile[:-1], profile[1:])]
    return merge(rings)


def cooling_tower(pal, h=0.032):
    profile = [(h * 0.42 - h * 0.18 * math.sin(math.pi * t) ** 1.2 - h * 0.06 * t, h * t) for t in np.linspace(0, 1, 9)]
    shell = mat(lathe(profile, 24, pal["concrete_light"]), "concrete")
    rim = frustum((0, 0, h - 0.0004), profile[-1][0] * 1.02, profile[-1][0] * 1.02, 0.0006, 24, tint(pal["concrete_light"], 0.85), cap=False)
    legs = [box((math.cos(a) * h * 0.4, math.sin(a) * h * 0.4, 0), 0.0006, 0.0006, h * 0.06, pal["concrete_light"])
            for a in np.linspace(0, 2 * math.pi, 12, endpoint=False)]
    return merge([shell, rim] + legs)


def chimney(pal, h, r):
    stack = mat(frustum((0, 0, 0), r, r * 0.7, h, 12, pal["concrete_light"]), "concrete")
    bands = [frustum((0, 0, h * f), r * (1 - 0.3 * f) * 1.04, r * (1 - 0.3 * f) * 1.04, h * 0.04, 12, pal["stripe_red"], cap=False)
             for f in (0.84, 0.92)]
    return merge([stack] + bands)


def turbine_hall(pal, length, width, height):
    hall = mat(box((0, 0, 0), length, width, height, pal["industrial_wall"]), "facade")
    roof = mat(box((0, 0, height), length * 1.02, width * 1.02, height * 0.08, pal["roof_metal"]), "roof_flat")
    return merge([hall, roof])


def coal_yard(pal, rng, size):
    piles = []
    for x in np.linspace(-size[0] * 0.4, size[0] * 0.4, 4):
        piles.append(frustum((x + rng.normal(0, 0.002), 0, 0), size[1] * 0.42, size[1] * 0.08, size[1] * 0.25, 10, pal["coal"]))
    belt = box((0, size[1] * 0.55, 0.002), size[0], 0.0012, 0.0008, pal["steel_light"])
    return merge(piles + [belt])


def coal_plant(pal, rng):
    parts = [box((0, 0, 0), 0.16, 0.12, 0.0005, pal["concrete_light"])]
    parts.append(shift(turbine_hall(pal, 0.06, 0.022, 0.014), (-0.02, 0.0, 0.0005)))
    parts.append(shift(mat(box((0, 0, 0), 0.02, 0.018, 0.024, pal["industrial_wall"]), "facade"), (0.02, 0.0, 0.0005)))
    parts.append(shift(chimney(pal, 0.06, 0.0028), (0.045, 0.012, 0.0005)))
    parts += [shift(cooling_tower(pal), (x, -0.038, 0.0005)) for x in (-0.03, 0.03)]
    parts.append(shift(coal_yard(pal, rng, (0.1, 0.022)), (0.0, 0.042, 0.0005)))
    return merge(parts)


def gas_plant(pal, rng):
    parts = [box((0, 0, 0), 0.1, 0.07, 0.0005, pal["concrete_light"])]
    for k, y in enumerate((-0.016, 0.016)):
        parts.append(shift(turbine_hall(pal, 0.036, 0.012, 0.009), (-0.01, y, 0.0005)))
        parts.append(shift(chimney(pal, 0.022, 0.0016), (0.018, y, 0.0005)))
    parts += [shift(tube_x((0, 0, 0.003), 0.003, 0.012, 12, pal["tank_white"]), (0.03, y, 0.0005)) for y in (-0.024, 0.024)]
    return merge(parts)


def reactor(pal):
    body = mat(frustum((0, 0, 0), 0.009, 0.009, 0.016, 24, pal["concrete_light"]), "concrete")
    dome = mat(frustum((0, 0, 0.016), 0.009, 0.0, 0.007, 24, pal["concrete_light"], power=2.0), "concrete")
    return merge([body, dome])


def nuclear_plant(pal, rng):
    parts = [box((0, 0, 0), 0.18, 0.13, 0.0005, pal["concrete_light"])]
    parts += [shift(reactor(pal), (x, 0.02, 0.0005)) for x in (-0.03, 0.0)]
    parts.append(shift(turbine_hall(pal, 0.05, 0.016, 0.012), (-0.015, 0.045, 0.0005)))
    parts += [shift(cooling_tower(pal, 0.05), (x, -0.035, 0.0005)) for x in (-0.05, 0.0, 0.05)]
    parts.append(box((0.065, 0.03, 0.0005), 0.004, 0.06, 0.0008, pal["fence"]))
    return merge(parts)


def dam(pal, rng, span=0.12, height=0.03):
    angles = np.linspace(-0.6, 0.6, 33)
    arc = np.stack([span * 0.9 * np.sin(angles), span * 0.4 * (1 - np.cos(angles)), np.zeros(len(angles))], -1)
    crest = mat(wall(arc, 0.006, height, pal["concrete_light"]), "concrete")
    face = mat(wall(arc - [0, 0.004, 0], 0.003, height * 0.85, tint(pal["concrete_light"], 0.9)), "concrete")
    spill = box((0, -0.006, 0), 0.016, 0.004, height * 0.92, pal["water_white"])
    lake = box((0, 0.06, height * 0.2), span * 1.5, 0.1, 0.0003, pal["water_blue"])
    river = box((0, -0.05, 0), 0.012, 0.09, 0.0003, pal["water_blue"])
    house = mat(box((0.025, -0.02, 0), 0.026, 0.01, 0.008, pal["industrial_wall"]), "facade")
    return merge([crest, face, spill, lake, river, house])


def wind_tower(pal, h=0.03):
    mast = mat(frustum((0, 0, 0), 0.0007, 0.0004, h, 10, pal["turbine_white"]), "paint")
    nacelle = box((0.0006, 0, h), 0.0028, 0.0011, 0.0011, pal["turbine_white"])
    return merge([mast, nacelle])


def wind_rotor(pal, length=0.014):
    hub = tube_x((0, 0, 0), 0.0006, 0.0012, 8, pal["turbine_white"])
    blades = []
    for k in range(3):
        b = box((0, 0, length / 2), 0.0002, 0.0009, length, pal["turbine_white"])
        b.v[:, 1] *= 1 - 0.6 * (b.v[:, 2] / length)
        blades.append(rotated(b, "x", 2 * math.pi * k / 3))
    return merge([hub] + blades)


def wind_farm(pal, rng, offshore=False):
    parts = []
    for i in range(4):
        for j in range(3):
            x, y = (i - 1.5) * 0.04 + rng.normal(0, 0.003), (j - 1) * 0.04 + rng.normal(0, 0.003)
            if offshore:
                parts.append(frustum((x, y, -0.002), 0.0012, 0.0012, 0.003, 10, pal["stripe_yellow"]))
            parts.append(shift(wind_tower(pal), (x, y, 0.001 if offshore else 0)))
            parts.append(shift(rotated(wind_rotor(pal), "x", rng.uniform(0, 2)), (x - 0.0012, y, 0.031 if offshore else 0.03)))
    return merge(parts)


def solar_farm(pal, rng, size=(0.14, 0.1)):
    parts = [box((0, 0, 0), size[0], size[1], 0.0003, pal["dry_ground"])]
    rows = int(size[1] / 0.006)
    for j in range(rows):
        y = -size[1] / 2 + (j + 0.5) * size[1] / rows
        panel = mat(box((0, 0, 0), size[0] * 0.92, 0.0036, 0.0002, pal["solar_blue"]), "glass")
        parts.append(shift(rotated(panel, "x", 0.45), (0, y, 0.0012)))
    parts.append(mat(box((size[0] * 0.42, size[1] * 0.42, 0.0003), 0.01, 0.008, 0.004, pal["industrial_wall"]), "facade"))
    return merge(parts)


def geothermal_plant(pal, rng):
    parts = [box((0, 0, 0), 0.08, 0.06, 0.0005, pal["concrete_light"])]
    parts.append(shift(turbine_hall(pal, 0.03, 0.012, 0.008), (0, 0, 0.0005)))
    for k in range(5):
        a = 2 * math.pi * k / 5
        parts.append(frustum((math.cos(a) * 0.025, math.sin(a) * 0.022, 0.0005), 0.0012, 0.0012, 0.004, 8, pal["steel_light"]))
    parts.append(box((0, 0.018, 0.003), 0.05, 0.0008, 0.0008, pal["deck_pipe"]))
    parts.append(box((0, -0.018, 0.003), 0.05, 0.0008, 0.0008, pal["deck_pipe"]))
    return merge(parts)


def pylon(pal, h=0.02):
    legs = [frustum((x, y, 0), 0.0004, 0.0002, h, 4, pal["steel_light"]) for x in (-0.0015, 0.0015) for y in (-0.0015, 0.0015)]
    arms = [box((0, 0, h * f), 0.0005, 0.012 * w, 0.0004, pal["steel_light"]) for f, w in ((0.7, 1.0), (0.85, 0.8))]
    return merge(legs + arms)


def hvdc_line(pal, span=0.1):
    towers = [shift(pylon(pal), (x, 0, 0)) for x in (-span / 2, 0.0, span / 2)]
    wires = [box((0, y, 0.0135), span, 0.00015, 0.00015, pal["wire"]) for y in (-0.005, 0.005, -0.004, 0.004)]
    return merge(towers + wires)


def fusion_plant(pal, rng):
    parts = [box((0, 0, 0), 0.14, 0.12, 0.0005, pal["concrete_light"])]
    torus_like = lathe([(0.02, 0.0), (0.026, 0.006), (0.026, 0.014), (0.02, 0.02), (0.012, 0.022)], 32, pal["fusion_white"])
    parts.append(shift(mat(torus_like, "paint"), (0, 0, 0.0005)))
    parts.append(shift(frustum((0, 0, 0.022), 0.012, 0.0, 0.006, 32, pal["solar_blue"]), (0, 0, 0.0005)))
    for k in range(6):
        a = 2 * math.pi * k / 6
        parts.append(shift(turbine_hall(pal, 0.02, 0.01, 0.007), (math.cos(a) * 0.05, math.sin(a) * 0.045, 0.0005)))
    return merge(parts)
