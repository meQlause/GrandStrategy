import math

import numpy as np

import ck_parts
from ck_landmarks import landmark
from ck_layout import arterials, density_at, lots, ring_road, road_parts, wave_field
from ck_trees import clump, jitter_color, tagged
from ck_parts import merge, placed

BUILDERS = {"house": ck_parts.pitched_house, "block": ck_parts.flat_block, "court": ck_parts.courtyard_block,
            "tower": ck_parts.tower, "slab": ck_parts.slab, "warehouse": ck_parts.warehouse}


def pick(rng, table):
    names = list(table)
    weights = np.asarray([table[n] for n in names], float)
    return names[rng.choice(len(names), p=weights / weights.sum())]


def band(style, dens):
    for name, low in (("core", style["core_at"]), ("mid", style["mid_at"])):
        if dens >= low:
            return name
    return "edge"


def building(rng, style, pal, dens, spacing):
    kind = pick(rng, style["types"][band(style, dens)])
    lo, hi = style["heights"][kind]
    lift = 1 + style["core_lift"] * dens
    foot = spacing * rng.uniform(*style["footprint"])
    size = (foot * rng.uniform(0.8, 1.2), foot * rng.uniform(0.7, 1.0), rng.uniform(lo, hi) * lift)
    wall = jitter_color(pal[pick(rng, style["walls"])], rng, 0.06)
    roof = jitter_color(pal[pick(rng, style["roofs"])], rng, 0.08)
    window = jitter_color(pal[pick(rng, style["windows"])], rng, 0.05)
    shape = {**style["shape"], "roof": pick(rng, style["roof_kinds"]), "window": window, "detail": style["detail"]}
    return BUILDERS[kind](size, wall, roof, shape)


def lot_part(rng, style, pal, lot, spec):
    p, yaw = lot
    dens = density_at(p, spec, spec["field"])
    if dens < spec["fill_floor"] + rng.uniform(0, 0.08):
        return None
    rank = float(np.clip(1.0 - dens + rng.normal(0, 0.05), 0, 1))
    if rng.uniform() < style["green_share"] * (1.2 - dens):
        green = {**style["green"], "radius": spec["spacing"] * 0.5}
        return tagged(placed(clump(green, pal["trees"], rng, style["detail"]), p, 0.0), rank)
    turn = yaw + rng.normal(0, style["yaw_jitter"])
    return tagged(placed(building(rng, style, pal, dens, spec["spacing"]), p, turn), rank)


def landmark_spots(rng, style, spec):
    spots = []
    for k, kind in enumerate(spec["landmarks"]):
        ang = rng.uniform(0, 2 * math.pi)
        dist = spec["radius"] * (0.0 if k == 0 else rng.uniform(0.15, 0.45))
        scale = spec["spacing"] * style["landmark_scale"].get(kind, 1.6)
        spots.append((kind, np.array([math.cos(ang) * dist, math.sin(ang) * dist]), ang, scale))
    return spots


def free_lots(found, spots):
    keep = []
    for lot in found:
        if all(np.hypot(*(lot[0] - pos)) > scale * 0.95 for _, pos, _, scale in spots):
            keep.append(lot)
    return keep


def street_network(rng, style, spec):
    edge_probe = lambda ang: spec["radius"] * np.ones_like(np.asarray(ang, float))
    roads = arterials(rng, edge_probe, spec["arterials"], style["road_bend"])
    widths = [spec["road_width"]] * len(roads)
    if spec.get("ring"):
        roads.append(ring_road(edge_probe, spec["ring"]))
        widths.append(spec["road_width"] * 0.8)
    return roads, widths


def city(spec, style, pal, seed):
    rng = np.random.default_rng(seed)
    roads, widths = street_network(rng, style, spec)
    spots = landmark_spots(rng, style, spec)
    found, _ = lots(rng, spec, roads)
    spec = {**spec, "block": spec["block"], "field": wave_field(rng, spec["radius"] * 0.5)}
    parts = road_parts(roads, widths, pal["road"])
    parts += [tagged(placed(landmark(kind, scale, pal, rng), pos, ang), 0.0) for kind, pos, ang, scale in spots]
    for lot in free_lots(found, spots):
        part = lot_part(rng, style, pal, lot, spec)
        if part is not None:
            parts.append(part)
    return merge(parts)
