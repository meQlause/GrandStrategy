import math

import bmesh
import bpy
import numpy as np
from mathutils import Euler, Vector

MATERIALS = ["paint", "rubber", "metal_dark", "steel_bare", "glass", "canvas", "sensor"]
MAT_IDS = {name: index for index, name in enumerate(MATERIALS)}


class Kit:
    clean = ()
    authored = False

    def __init__(self, level):
        self.level = level
        self.verts, self.faces = [], []
        self.mat, self.prim, self.paint = [], [], []

    def want(self, need):
        return self.level["detail"] >= need

    def seg(self, small=False):
        return self.level["seg_small"] if small else self.level["seg"]

    def add(self, part, mat="paint", prim=0.0):
        verts, faces = part
        offset = len(self.verts)
        self.verts += [tuple(v) for v in verts]
        self.faces += [tuple(i + offset for i in face) for face in faces]
        count = len(faces)
        self.mat += [(MAT_IDS[mat] + 0.5) / 8.0] * count
        self.prim += [prim] * count
        self.paint += [1.0 if mat == "paint" else 0.0] * count

    def build(self, name):
        return self.assemble(name, (self.verts, self.faces), (self.mat, self.prim, self.paint))

    def assemble(self, name, shape, tags, skin=False):
        verts, faces = shape
        mat, prim, paint = tags
        mesh = bpy.data.meshes.new(name)
        mesh.from_pydata(verts, [], faces)
        spotless = [(MAT_IDS[name] + 0.5) / 8.0 for name in self.clean]
        shine = [float(material in spotless) for material in mat]
        for key, values in (("matid", mat), ("prim", prim), ("paint", paint), ("clean", shine)):
            attr = mesh.attributes.new(key, "FLOAT", "FACE")
            attr.data.foreach_set("value", np.asarray(values, np.float32))
        tidy(mesh, self.authored or skin)
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.scene.collection.objects.link(obj)
        return obj


def tidy(mesh, authored=False):
    bm = bmesh.new()
    bm.from_mesh(mesh)
    lone = {}
    if authored:
        bm.normal_update()
        lone = {face: face.normal.copy() for face in bm.faces if all(edge.is_boundary for edge in face.edges)}
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.reverse_faces(bm, faces=[face for face, normal in lone.items() if face.normal.dot(normal) < 0])
    if authored:
        bmesh.ops.reverse_faces(bm, faces=inverted(bm))
    bm.to_mesh(mesh)
    bm.free()


def inverted(bm):
    found, seen = [], set()
    for first in bm.faces:
        if first in seen:
            continue
        seen.add(first)
        island = [first]
        for face in island:
            near = {other for edge in face.edges for other in edge.link_faces} - seen
            seen |= near
            island.extend(near)
        if any(edge.is_boundary for face in island for edge in face.edges):
            continue
        origin = first.verts[0].co
        volume = sum((face.calc_center_median() - origin).dot(face.normal) * face.calc_area() for face in island)
        if volume < 0:
            found.extend(island)
    return found


def rotated(points, rot, pivot=(0.0, 0.0, 0.0)):
    if not any(rot):
        return [Vector(p) for p in points]
    matrix = Euler(rot, "XYZ").to_matrix()
    pv = Vector(pivot)
    return [matrix @ (Vector(p) - pv) + pv for p in points]


def box(center, size, rot=(0.0, 0.0, 0.0)):
    cx, cy, cz = center
    hx, hy, hz = size[0] / 2, size[1] / 2, size[2] / 2
    pts = [(cx + sx * hx, cy + sy * hy, cz + sz * hz) for sz in (-1, 1) for sy in (-1, 1) for sx in (-1, 1)]
    faces = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    return rotated(pts, rot, center), faces


def obox(center, axes, size):
    c = Vector(center)
    ax, ay, az = (Vector(a).normalized() * (s / 2) for a, s in zip(axes, size))
    pts = [c + sx * ax + sy * ay + sz * az for sz in (-1, 1) for sy in (-1, 1) for sx in (-1, 1)]
    faces = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    return pts, faces


def loft(rings, cap=True):
    count = len(rings[0])
    verts = [tuple(p) for ring in rings for p in ring]
    faces = []
    for r in range(len(rings) - 1):
        a, b = r * count, (r + 1) * count
        faces += [(a + i, a + (i + 1) % count, b + (i + 1) % count, b + i) for i in range(count)]
    if cap:
        faces += [tuple(reversed(range(count))), tuple(range((len(rings) - 1) * count, len(rings) * count))]
    return verts, faces


def prism_xz(profile, y0, y1):
    return loft([[(x, y0, z) for x, z in profile], [(x, y1, z) for x, z in profile]])


def prism_xy(outline, z0, z1):
    return loft([[(x, y, z0) for x, y in outline], [(x, y, z1) for x, y in outline]])


def basis(axis):
    axis = Vector(axis).normalized()
    helper = Vector((0, 0, 1)) if abs(axis.z) < 0.9 else Vector((1, 0, 0))
    u = axis.cross(helper).normalized()
    return axis, u, axis.cross(u).normalized()


def lathe(origin, axis, profile, seg, phase=0.0):
    axis, u, v = basis(axis)
    o = Vector(origin)
    rings = []
    for t, r in profile:
        ring = []
        for k in range(seg):
            ang = phase + 2 * math.pi * k / seg
            ring.append(o + axis * t + (u * math.cos(ang) + v * math.sin(ang)) * r)
        rings.append(ring)
    return loft(rings)


def cyl(p0, p1, radius, seg, radius1=None):
    a, b = Vector(p0), Vector(p1)
    return lathe(a, b - a, [(0.0, radius), ((b - a).length, radius if radius1 is None else radius1)], seg)


def hull2d(points):
    pts = sorted(set(points))
    lower, upper = [], []
    for p in pts:
        while len(lower) >= 2 and cross(lower[-2], lower[-1], p) <= 0:
            lower.pop()
        lower.append(p)
    for p in reversed(pts):
        while len(upper) >= 2 and cross(upper[-2], upper[-1], p) <= 0:
            upper.pop()
        upper.append(p)
    return lower[:-1] + upper[:-1]


def cross(o, a, b):
    return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])


def resample(loop, count):
    pts = np.asarray(loop + [loop[0]], np.float64)
    seglen = np.linalg.norm(np.diff(pts, axis=0), axis=1)
    cum = np.concatenate([[0.0], np.cumsum(seglen)])
    total = cum[-1]
    out = []
    for k in range(count):
        d = total * k / count
        i = min(np.searchsorted(cum, d, side="right") - 1, len(seglen) - 1)
        u = (d - cum[i]) / max(seglen[i], 1e-9)
        out.append(tuple(pts[i] * (1 - u) + pts[i + 1] * u))
    return out, total
