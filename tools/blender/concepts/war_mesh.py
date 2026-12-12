import math

import bpy
import numpy as np

from cc_np import F32, hex_rgb
from cc_scene import UNIT, lambert_material, srgb_to_linear

LIGHT = (-0.45, -0.35, 0.82)
MATS = {}


def link(obj, parent=None):
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    return obj


def card_mesh():
    if "card" in bpy.data.meshes:
        return bpy.data.meshes["card"]
    mesh = bpy.data.meshes.new("card")
    mesh.from_pydata([(-0.5, -0.5, 0), (0.5, -0.5, 0), (0.5, 0.5, 0), (-0.5, 0.5, 0)], [], [(0, 1, 2, 3)])
    uv = mesh.uv_layers.new(name="UVMap")
    uv.data.foreach_set("uv", [0, 0, 1, 0, 1, 1, 0, 1])
    mesh.materials.append(bpy.data.materials.new("card_base"))
    return mesh


def card(name, material, parent=None):
    obj = bpy.data.objects.new(name, card_mesh())
    obj.material_slots[0].link = "OBJECT"
    obj.material_slots[0].material = material
    obj.scale = (0.0, 0.0, 0.0)
    return link(obj, parent)


def prism(poly, z0, z1, side, top):
    count = len(poly)
    verts = [(x * UNIT, y * UNIT, z0 * UNIT) for x, y in poly] + [(x * UNIT, y * UNIT, z1 * UNIT) for x, y in poly]
    faces = [(i, (i + 1) % count, count + (i + 1) % count, count + i) for i in range(count)]
    faces += [tuple(range(count, 2 * count)), tuple(reversed(range(count)))]
    return verts, faces, [side] * count + [top, side]


def box(cx, cy, size, z0, colours):
    sx, sy, sz = size[0] / 2, size[1] / 2, size[2]
    poly = [(cx - sx, cy - sy), (cx + sx, cy - sy), (cx + sx, cy + sy), (cx - sx, cy + sy)]
    side, top = colours if isinstance(colours, tuple) else (colours, colours)
    return prism(poly, z0, z0 + sz, side, top)


def disc(radius, z0, z1, colour, segs=20):
    poly = [(radius * math.cos(a), radius * math.sin(a)) for a in np.linspace(0, 2 * math.pi, segs, endpoint=False)]
    return prism(poly, z0, z1, colour, colour)


def assemble(name, parts, outline_hex="#101626", outline_px=0.32):
    verts, faces, colours = [], [], []
    for pverts, pfaces, pcols in parts:
        offset = len(verts)
        verts += pverts
        faces += [tuple(k + offset for k in face) for face in pfaces]
        colours += [hex_rgb(c) if isinstance(c, str) else c for c in pcols]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    paint_faces(mesh, colours)
    obj = link(bpy.data.objects.new(name, mesh))
    obj.data.materials.append(shared("unit", lambda: lambert_material("unit", LIGHT)))
    if outline_px > 0:
        shell(obj, outline_hex, outline_px)
    return obj


def paint_faces(mesh, colours):
    attr = mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER")
    loop_cols = []
    for poly, colour in zip(mesh.polygons, colours):
        loop_cols += [(*srgb_to_linear(colour), 1.0)] * poly.loop_total
    attr.data.foreach_set("color", np.array(loop_cols, F32).ravel())


def shared(key, make):
    if key not in MATS:
        MATS[key] = make()
    return MATS[key]


def shell(obj, colour_hex, thick_px):
    import war_mat
    src = obj.data
    co = np.empty(len(src.vertices) * 3, F32)
    nrm = np.empty(len(src.vertices) * 3, F32)
    src.vertices.foreach_get("co", co)
    src.vertices.foreach_get("normal", nrm)
    co = co.reshape(-1, 3) + nrm.reshape(-1, 3) * thick_px * UNIT
    faces = [tuple(reversed(p.vertices)) for p in src.polygons]
    mesh = bpy.data.meshes.new(obj.name + "_ol")
    mesh.from_pydata([tuple(v) for v in co], [], faces)
    out = link(bpy.data.objects.new(obj.name + "_ol", mesh), obj)
    out.data.materials.append(shared("ol" + colour_hex, lambda: war_mat.outline("ol", hex_rgb(colour_hex))))
    return out


def ribbon_data(name, points, widths, rgba):
    count = len(points)
    pts = np.asarray(points, F32)
    tang = np.gradient(pts[:, :2], axis=0) if count > 1 else np.array([[1.0, 0.0]], F32)
    tang /= np.linalg.norm(tang, axis=1, keepdims=True) + 1e-9
    side = np.stack([-tang[:, 1], tang[:, 0], np.zeros(count, F32)], axis=1) * np.asarray(widths, F32)[:, None] / 2
    verts = np.concatenate([pts - side, pts + side])
    faces = [(i, i + 1, count + i + 1, count + i) for i in range(count - 1)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([tuple(v) for v in verts], [], faces)
    attr = mesh.color_attributes.new("Col", "FLOAT_COLOR", "POINT")
    cols = np.asarray(rgba, F32)
    attr.data.foreach_set("color", np.concatenate([cols, cols]).ravel())
    return mesh


def set_ribbon(obj, points, widths, rgba):
    old = obj.data
    if len(points) < 2:
        points, widths, rgba = [(0, 0, -9), (0, 0.001, -9)], [0, 0], [(0, 0, 0, 0)] * 2
    obj.data = ribbon_data(obj.name, points, widths, rgba)
    obj.data.materials.append(old.materials[0])
    bpy.data.meshes.remove(old)


def ribbon_object(name, material):
    mesh = ribbon_data(name, [(0, 0, -9), (0, 0.001, -9)], [0, 0], [(0, 0, 0, 0)] * 2)
    mesh.materials.append(material)
    obj = link(bpy.data.objects.new(name, mesh))
    obj.color = (1, 1, 1, 1)
    return obj
