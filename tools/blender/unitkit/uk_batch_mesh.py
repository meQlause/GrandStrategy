import math

import bmesh
import bpy
from mathutils import Matrix, Vector

import uk_geo
import uk_tank


class Model(uk_geo.Kit):
    def __init__(self, level, spec):
        super().__init__(level)
        self.spec = spec
        self.name = spec["name"]
        self.pivots = {"body": (0, 0, 0)}
        self.group_ids = []
        self.active = 0
        self.thrift = 0
        self.floor = 0.0
        self.sparse = False
        self.painting = False
        self.grain = 1.0
        self.skin_verts, self.skin_faces, self.skin_mat = [], [], []

    def skin(self, part, mat):
        verts, faces = part
        offset = len(self.skin_verts)
        self.skin_verts += [tuple(vert) for vert in verts]
        self.skin_faces += [tuple(index + offset for index in face) for face in faces]
        self.skin_mat += [(uk_geo.MAT_IDS[mat] + 0.5) / 8.0] * len(faces)

    def skin_mesh(self, key):
        if not self.skin_faces:
            return None
        blank = [0.0] * len(self.skin_faces)
        solid = [float(value < 1 / 8 or value > 6 / 8) for value in self.skin_mat]
        tags = (self.skin_mat, blank, solid)
        return self.assemble(self.name + "_" + key + "_skin", (self.skin_verts, self.skin_faces), tags, True)

    def seg(self, small=False):
        return max(5, round(super().seg(small) * (1 - 0.13 * self.thrift))) if self.thrift else super().seg(small)

    def tris(self):
        return sum(len(face) - 2 for face in self.faces)

    def part(self, name, pivot):
        self.pivots[name] = pivot
        self.active = list(self.pivots).index(name)

    def add(self, part, mat="paint", prim=0.0):
        if self.painting:
            self.skin(part, mat)
            return
        super().add(part, mat, prim)
        self.group_ids.extend([self.active] * len(part[1]))

    def panel(self, center, size, mat="paint", team=False, rot=(0, 0, 0)):
        self.add(uk_geo.box(center, size, rot), mat, float(team))

    def rod(self, start, end, radius, mat="paint", small=False, tip=None):
        self.add(uk_geo.cyl(start, end, radius, self.seg(small), tip), mat)

    def finish(self, key, style):
        if self.spec["category"] not in style["budgets"]:
            self.authored = True
            self.clean = ("sensor", "glass", "canvas") if self.spec["category"] == "nature" else ("sensor", "glass")
            foliage = (uk_geo.MAT_IDS["sensor"] + 0.5) / 8
            self.paint = [
                float((base or material == foliage) and not accent)
                for base, material, accent in zip(self.paint, self.mat, self.prim)
            ]
        obj = self.build(self.name + "_" + key)
        attr = obj.data.attributes.new("part_id", "INT", "FACE")
        attr.data.foreach_set("value", self.group_ids)
        uk_tank.finish(obj, self.level, style["bake"]["source_bevel"])
        return obj


def split_mesh(obj, index, name, pivot):
    mesh = obj.data.copy()
    edit = bmesh.new()
    edit.from_mesh(mesh)
    layer = edit.faces.layers.int["part_id"]
    discard = [face for face in edit.faces if face[layer] != index]
    bmesh.ops.delete(edit, geom=discard, context="FACES")
    edit.to_mesh(mesh)
    edit.free()
    if not mesh.polygons:
        bpy.data.meshes.remove(mesh)
        mesh = None
    else:
        mesh.transform(Matrix.Translation(-Vector(pivot)))
    part = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(part)
    part.location = pivot
    return part


def parent_name(name, names):
    if name == "gun":
        return "turret"
    if name.startswith("trolley") and "gantry_crane" in names:
        return name.replace("trolley", "gantry_crane")
    if name.startswith("spreader"):
        return name.replace("spreader", "trolley")
    return "body"


def export(obj, pivots, path):
    bpy.ops.object.select_all(action="DESELECT")
    parts = [split_mesh(obj, index, name, pivot) for index, (name, pivot) in enumerate(pivots.items())]
    base = min(vertex.co.z for vertex in obj.data.vertices)
    rotation = Matrix.Rotation(math.pi / 2, 4, "Z")
    for part in parts:
        if part.data is None:
            part.select_set(True)
            continue
        if part == parts[0]:
            part.data.transform(Matrix.Translation((0, 0, -base)))
        else:
            part.location.z -= base
        part.data.transform(rotation)
        part.location = rotation @ part.location
        part.select_set(True)
    for part in reversed(parts[1:]):
        part.parent = bpy.data.objects[parent_name(part.name, pivots)]
        part.location -= part.parent.location
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.export_scene.fbx(
        filepath=str(path),
        use_selection=True,
        object_types={"MESH", "EMPTY"},
        mesh_smooth_type="OFF",
        use_tspace=True,
        use_triangles=True,
        axis_forward="-Z",
        axis_up="Y",
        path_mode="STRIP",
        use_custom_props=False,
    )
    for part in reversed(parts):
        bpy.data.objects.remove(part, do_unlink=True)
