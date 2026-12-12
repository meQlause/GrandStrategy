import math

import bpy
from mathutils import Vector

from cc_np import hex_rgb
from cc_scene import UNIT, emission_material
from war_core import STATE, on_ground, world
from war_mesh import assemble, box, disc, prism

FONT = "C:/Windows/Fonts/bahnschrift.ttf"
INK = "#141A2A"
GROW = 1.35


def cluster(items, radius):
    groups = []
    for item in items:
        near = [g for g in groups if any((Vector(item["at"]) - Vector(o["at"])).length < radius for o in g)]
        merged = [item] + [o for g in near for o in g]
        groups = [g for g in groups if g not in near] + [merged]
    return groups


def text(body, size, colour, parent, offset):
    curve = bpy.data.curves.new("txt", "FONT")
    curve.body = body
    curve.font = bpy.data.fonts.load(FONT, check_existing=True)
    curve.size = size * UNIT
    curve.align_x, curve.align_y = "CENTER", "CENTER"
    obj = bpy.data.objects.new("txt", curve)
    obj.data.materials.append(emission_material("txt", colour=hex_rgb(colour)))
    bpy.context.scene.collection.objects.link(obj)
    obj.parent = parent
    obj.location = Vector(offset) * UNIT
    return obj


def label(body, size, parent, offset):
    for i in range(10):
        a = i / 10 * 2 * math.pi
        text(body, size, INK, parent, (offset[0] + math.cos(a) * size * 0.08, offset[1] + math.sin(a) * size * 0.08, 0.1))
    text(body, size, "#FFFFFF", parent, (offset[0], offset[1], 0.25))


def ship_icon():
    hull = [(-4.5, -1.0), (3.0, -1.0), (4.8, 0.6), (-4.8, 0.6)]
    return [prism([(x - 5.0, y - 0.6) for x, y in hull], 0.2, 0.3, "#FFFFFF", "#FFFFFF"),
            box(-5.6, 0.9, (2.2, 1.3, 0.1), 0.2, "#FFFFFF")]


def army_icon():
    frame = [box(-5.0, y, (7.0, 0.6, 0.1), 0.2, "#FFFFFF") for y in (-2.2, 2.2)]
    frame += [box(x, 0, (0.6, 5.0, 0.1), 0.2, "#FFFFFF") for x in (-8.2, -1.8)]
    oval = [(-5.0 + 2.0 * math.cos(a), 1.0 * math.sin(a)) for a in [i / 16 * 2 * math.pi for i in range(16)]]
    return frame + [prism(oval, 0.2, 0.3, "#FFFFFF", "#FFFFFF")]


def plate(name, team, icon, count):
    width = 22.0 if count < 2 else 24.0
    parts = [box(0, 0, (width + 1.4, 12.4, 0.1), -0.1, "#FFFFFF"), box(0, 0, (width, 11.0, 0.1), 0.0, team["colour"])]
    parts += [box(-5.0, 0, (9.0, 8.0, 0.1), 0.1, team["dark"])] + icon
    obj = assemble(name, parts, INK, 0.5)
    obj.rotation_euler = (STATE["tilt"], 0.0, 0.0)
    obj.scale = (GROW,) * 3
    return obj


def token(team, items, kind, lift):
    at = sum((Vector(i["at"]) for i in items), Vector((0, 0))) / len(items)
    strength = sum(i["strength"] for i in items)
    obj = plate("tok", team, ship_icon() if kind == "fleet" else army_icon(), len(items))
    obj.location = on_ground(at.x, at.y, lift)
    label(str(strength), 7.0, obj, (5.2, 0.0, 0.2))
    if len(items) > 1:
        badge = assemble("badge", [disc(3.0, 0.3, 0.4, INK, 16), disc(2.5, 0.4, 0.5, "#FFFFFF", 16)], INK, 0.0)
        badge.parent = obj
        badge.location = Vector((11.5, 5.5, 0.0)) * UNIT
        text(f"{len(items)}", 3.6, INK, badge, (0, 0, 0.6))
    return obj, at


def marker(at, colour, glyph):
    obj = assemble("mark", [disc(5.5, 0.0, 0.1, "#FFFFFF", 24), disc(4.8, 0.1, 0.2, colour, 24)], INK, 0.5)
    obj.rotation_euler = (STATE["tilt"], 0.0, 0.0)
    obj.scale = (GROW,) * 3
    obj.location = on_ground(at[0], at[1], 10.0)
    text(glyph, 6.0, "#FFFFFF", obj, (0.0, -0.3, 0.3))
    return obj


def arrow(start, end, colour):
    a, b = world(*start, 0), world(*end, 0)
    a.z, b.z = on_ground(*start, 1.0).z, on_ground(*end, 1.0).z
    step = (b - a)
    ang = math.atan2(step.y, step.x)
    length = step.length / UNIT
    shaft = [(0, -1.8), (length - 6, -1.8), (length - 6, -4.4), (length, 0), (length - 6, 4.4), (length - 6, 1.8), (0, 1.8)]
    obj = assemble("arrow", [prism(shaft, 0.0, 0.4, colour, colour)], INK, 0.45)
    obj.location = a
    obj.rotation_euler = (0.0, 0.0, ang)
    return obj


def crossed(at):
    obj = marker(at, "#E23A3A", "")
    bars = [prism([(-4.2, -0.5), (4.2, -0.5), (4.2, 0.5), (-4.2, 0.5)], 0.3, 0.4, "#FFFFFF", "#FFFFFF")]
    for ang in (0.785, -0.785):
        bar = assemble("bar", bars, INK, 0.3)
        bar.parent = obj
        bar.rotation_euler = (0.0, 0.0, ang)
    return obj
