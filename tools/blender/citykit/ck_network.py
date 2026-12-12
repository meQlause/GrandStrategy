import numpy as np

from ck_parts import Part, box, frustum, merge, shift
from ck_shapes import tint, tube_x

SEG = 0.1


def trapezoid(width_bottom, width_top, height, length, col):
    hb, ht, hl = width_bottom / 2, width_top / 2, length / 2
    verts = [(-hl, -hb, 0), (hl, -hb, 0), (hl, -ht, height), (-hl, -ht, height),
             (-hl, hb, 0), (hl, hb, 0), (hl, ht, height), (-hl, ht, height)]
    tris = [(0, 1, 2), (0, 2, 3), (3, 2, 6), (3, 6, 7), (5, 4, 7), (5, 7, 6)]
    return Part(verts, tris, False, col, 0.0)


def rails(z, gauge, pal):
    return merge([box((0, y, z), SEG, 0.0004, 0.0004, pal["rail_steel"]) for y in (-gauge / 2, gauge / 2)])


def rail_segment(pal):
    bed = trapezoid(0.009, 0.006, 0.0008, SEG, pal["ballast"])
    ties = [box((x, 0, 0.0008), 0.0009, 0.0052, 0.0003, pal["sleeper"]) for x in np.arange(-SEG / 2, SEG / 2, 0.0036) + 0.0018]
    return merge([bed] + ties + [rails(0.0011, 0.0032, pal)])


def catenary(pal, z0):
    poles = []
    for x in np.arange(-SEG / 2, SEG / 2, 0.025) + 0.0125:
        poles.append(frustum((x, 0.0042, z0), 0.0003, 0.0003, 0.0075, 4, pal["steel_light"]))
        poles.append(box((x, 0.0018, z0 + 0.0072), 0.0004, 0.005, 0.0003, pal["steel_light"]))
    wire = box((0, 0, z0 + 0.0068), SEG, 0.00015, 0.00015, pal["wire"])
    return merge(poles + [wire])


def hsr_segment(pal):
    slab = trapezoid(0.0085, 0.0072, 0.0012, SEG, pal["concrete_light"])
    return merge([slab, rails(0.0012, 0.0032, pal), catenary(pal, 0.0012)])


def pylons(height, pal, step=0.02, width=0.0018):
    return merge([frustum((x, 0, 0), width, width * 0.8, height, 8, pal["concrete_light"])
                  for x in np.arange(-SEG / 2, SEG / 2, step) + step / 2])


def maglev_segment(pal):
    beam = box((0, 0, 0.009), SEG, 0.0034, 0.0022, pal["concrete_light"])
    guide = box((0, 0, 0.0112), SEG, 0.0046, 0.0006, pal["steel_light"])
    return merge([pylons(0.009, pal), beam, guide])


def vactrain_segment(pal):
    tube = tube_x((0, 0, 0.011), 0.0034, SEG, 16, pal["steel_light"], cap=False)
    rings = [tube_x((x, 0, 0.011), 0.0037, 0.0012, 16, tint(pal["steel_light"], 0.8)) for x in np.arange(-0.045, 0.05, 0.015)]
    return merge([pylons(0.0076, pal, 0.025), tube] + rings)


def highway_segment(pal, lanes=3):
    width = 0.0042 * lanes
    road = box((0, 0, 0), SEG, width * 2 + 0.002, 0.0006, pal["asphalt"])
    barrier = box((0, 0, 0.0006), SEG, 0.0006, 0.0008, pal["concrete_light"])
    marks = []
    for side in (-1, 1):
        marks.append(box((0, side * (width + 0.0006), 0.0006), SEG, 0.0003, 0.00005, pal["lane_white"]))
        for k in range(1, lanes):
            y = side * (0.001 + k * 0.0042)
            marks += [box((x, y, 0.0006), 0.004, 0.00025, 0.00005, pal["lane_white"]) for x in np.arange(-0.045, 0.05, 0.01)]
    return merge([road, barrier] + marks)


def road_segment(pal):
    road = box((0, 0, 0), SEG, 0.0075, 0.0004, pal["asphalt"])
    dashes = [box((x, 0, 0.0004), 0.004, 0.0003, 0.00005, pal["lane_yellow"]) for x in np.arange(-0.045, 0.05, 0.01)]
    return merge([road] + dashes)


def bridge_segment(pal):
    deck = box((0, 0, 0.012), SEG, 0.012, 0.0012, pal["concrete_light"])
    piers = [frustum((x, 0, 0), 0.002, 0.0016, 0.012, 8, pal["concrete_light"]) for x in (-0.05, 0.0, 0.05)]
    chords = [box((0, y, 0.0132 + h), SEG, 0.0005, 0.0005, pal["bridge_red"]) for y in (-0.0058, 0.0058) for h in (0, 0.006)]
    posts = [box((x, y, 0.0132), 0.0005, 0.0005, 0.006, pal["bridge_red"]) for x in np.arange(-0.05, 0.05, 0.01) for y in (-0.0058, 0.0058)]
    return merge([deck] + piers + chords + posts)
