import math

import bpy

from uk_geo import Kit
from uk_tank_gear import gear
from uk_tank_hull import hull
from uk_tank_turret import turret


def evaluated(obj):
    depsgraph = bpy.context.evaluated_depsgraph_get()
    mesh = bpy.data.meshes.new_from_object(obj.evaluated_get(depsgraph))
    old = obj.data
    obj.modifiers.clear()
    obj.data = mesh
    bpy.data.meshes.remove(old)


def finish(obj, level, bevel_cfg):
    mesh = obj.data
    mesh.shade_smooth()
    if level["bevel"]:
        mod = obj.modifiers.new("bevel", "BEVEL")
        mod.width, mod.segments = bevel_cfg["width"], bevel_cfg["segments"]
        mod.limit_method, mod.angle_limit = "ANGLE", math.radians(30)
        mod.use_clamp_overlap, mod.harden_normals = True, True
    else:
        mesh.set_sharp_from_angle(angle=math.radians(40))
        tri = obj.modifiers.new("tri", "TRIANGULATE")
        tri.quad_method, tri.ngon_method = "BEAUTY", "BEAUTY"
    weighted = obj.modifiers.new("wn", "WEIGHTED_NORMAL")
    weighted.keep_sharp = True
    evaluated(obj)


def tri_count(obj):
    return sum(len(p.vertices) - 2 for p in obj.data.polygons)


def build(name, level, style):
    boost = style["proportion"]["silhouette_boost"]["gun_radius"]
    kit = Kit({**level, "gun_boost": boost})
    hull(kit)
    for side in (-1, 1):
        gear(kit, side)
    turret(kit)
    obj = kit.build(name)
    finish(obj, level, style["bake"]["source_bevel"])
    return obj
