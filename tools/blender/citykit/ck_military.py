import math

import numpy as np

from ck_air import delta_jet, drone
from ck_hubs import runway
from ck_parts import box, frustum, gable, mat, merge, shift
from ck_ships import warship
from ck_shapes import rotated, tint, tube_x


def tank(pal, era="modern"):
    col = pal["army_green"] if era != "future" else pal["navy_grey"]
    hull = box((0, 0, 0.0004), 0.007, 0.0036, 0.0014, col)
    tracks = [box((0, y, 0), 0.0074, 0.001, 0.0012, tint(col, 0.6)) for y in (-0.0019, 0.0019)]
    turret = box((-0.0004, 0, 0.0018), 0.0032, 0.0026, 0.0011, tint(col, 1.08))
    gun = tube_x((0.0035, 0, 0.0023), 0.0002, 0.005, 6, tint(col, 0.8))
    return mat(merge([hull, turret, gun] + tracks), "paint")


def artillery(pal):
    col = pal["army_green"]
    body = box((0, 0, 0.0004), 0.006, 0.0032, 0.0014, col)
    gun = rotated(tube_x((0.003, 0, 0), 0.00025, 0.008, 6, tint(col, 0.8)), "y", -0.5)
    return mat(merge([body, shift(gun, (0, 0, 0.002))]), "paint")


def infantry_squad(pal, rng):
    col = pal["army_green"]
    soldiers = [frustum((rng.normal(0, 0.002), rng.normal(0, 0.002), 0), 0.0003, 0.0002, 0.0014, 5, col) for _ in range(9)]
    return merge(soldiers)


def sam_launcher(pal):
    col = pal["army_green"]
    truck = box((0, 0, 0.0004), 0.007, 0.003, 0.0014, col)
    tubes = [rotated(box((0, 0, 0), 0.006, 0.0008, 0.0008, tint(col, 1.1)), "y", -0.6) for _ in range(1)]
    rack = [shift(t, (0.0, y, 0.003)) for t in tubes for y in (-0.0008, 0.0008)]
    return mat(merge([truck] + rack), "paint")


def radar(pal):
    base = mat(box((0, 0, 0), 0.006, 0.006, 0.004, pal["industrial_wall"]), "facade")
    dome = frustum((0, 0, 0.004), 0.0045, 0.0, 0.006, 16, pal["fab_white"], power=2.0)
    return merge([base, mat(dome, "paint")])


def hangar(pal):
    arch = mat(tube_x((0, 0, 0), 0.006, 0.012, 12, pal["army_tan"]), "roof_flat")
    return shift(rotated(arch, "z", math.pi / 2), (0, 0, 0))


def army_base(pal, rng):
    parts = [box((0, 0, 0), 0.12, 0.09, 0.0004, pal["army_ground"])]
    fence = [box((0, s * 0.045, 0.0004), 0.12, 0.0006, 0.002, pal["fence"]) for s in (-1, 1)]
    fence += [box((s * 0.06, 0, 0.0004), 0.0006, 0.09, 0.002, pal["fence"]) for s in (-1, 1)]
    barracks = [mat(merge([box((x, y, 0.0004), 0.016, 0.006, 0.004, pal["army_tan"]),
                           gable((x, y, 0.0044), 0.017, 0.0066, 0.002, pal["roof_metal"])]), "facade")
                for x in (-0.035, -0.012) for y in (-0.025, -0.012, 0.001)]
    vehicles = [shift(tank(pal), (0.012 + 0.009 * i, -0.02 + 0.006 * j, 0.0004)) for i in range(4) for j in range(3)]
    parts += [shift(radar(pal), (0.04, 0.025, 0.0004)), shift(hangar(pal), (0.035, -0.01, 0.0004))]
    return merge(parts + fence + barracks + vehicles)


def air_base(pal, rng):
    parts = [shift(runway(0.3, 0.012, pal), (0, 0.03, 0)), box((0, -0.01, 0), 0.14, 0.03, 0.0004, pal["apron"])]
    parts += [shift(hangar(pal), (x, -0.02, 0.0004)) for x in np.linspace(-0.06, 0.06, 6)]
    parts += [shift(rotated(delta_jet(pal), "z", math.pi / 2), (x, 0.0, 0.0006)) for x in np.linspace(-0.05, 0.05, 6)]
    parts.append(shift(radar(pal), (0.09, -0.02, 0)))
    return merge(parts)


def naval_base(pal, rng):
    quay = box((0, 0, 0), 0.2, 0.06, 0.0006, pal["concrete_light"])
    piers = [box((x, 0.05, 0), 0.006, 0.05, 0.001, pal["quay_edge"]) for x in (-0.06, 0.0, 0.06)]
    ships = [shift(rotated(warship(pal), "z", math.pi / 2), (x + 0.014, 0.05, -0.002)) for x in (-0.06, 0.0, 0.06)]
    sheds = [mat(box((x, -0.015, 0.0006), 0.03, 0.014, 0.008, pal["navy_grey"]), "facade") for x in (-0.06, 0.0, 0.06)]
    return merge([quay] + piers + ships + sheds)


def missile_silo(pal, rng):
    pad = box((0, 0, 0), 0.04, 0.04, 0.0004, pal["army_ground"])
    hatches = [frustum((x, y, 0.0004), 0.003, 0.003, 0.0006, 16, pal["concrete_light"]) for x in (-0.01, 0.01) for y in (-0.01, 0.01)]
    bunker = mat(box((0, 0, 0.0004), 0.008, 0.006, 0.003, pal["concrete_light"]), "concrete")
    return merge([pad, bunker] + hatches)


def drone_swarm(pal, rng):
    return merge([shift(drone(pal), (rng.normal(0, 0.01), rng.normal(0, 0.01), rng.uniform(0.004, 0.012))) for _ in range(12)])
