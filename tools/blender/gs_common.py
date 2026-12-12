import json
import math
import os

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))


def load_config():
    with open(os.path.join(SCRIPT_DIR, "placeholder.json"), encoding="utf-8") as handle:
        return json.load(handle)


def output_dir(group):
    path = os.path.join(ROOT, "art", "placeholder", group)
    os.makedirs(path, exist_ok=True)
    return path


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    return bpy.context.scene


def srgb_to_linear(value):
    if value <= 0.04045:
        return value / 12.92
    return ((value + 0.055) / 1.055) ** 2.4


def hex_to_srgb(code):
    code = code.lstrip("#")
    return tuple(int(code[i:i + 2], 16) / 255 for i in (0, 2, 4))


def hex_to_linear(code, factor=1.0):
    red, green, blue = (min(1.0, srgb_to_linear(c) * factor) for c in hex_to_srgb(code))
    return (red, green, blue, 1.0)


def make_material(name, rgba):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = material.node_tree.nodes["Principled BSDF"]
    shader.inputs["Base Color"].default_value = rgba
    shader.inputs["Roughness"].default_value = 0.85
    material.diffuse_color = rgba
    return material


def mesh_object(name, verts, faces, materials, face_materials=None):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    for material in materials:
        mesh.materials.append(material)
    if face_materials:
        for polygon, index in zip(mesh.polygons, face_materials):
            polygon.material_index = index
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def transform(location=(0, 0, 0), rotation=(0, 0, 0), scale=(1, 1, 1)):
    rotation_matrix = Euler([math.radians(a) for a in rotation]).to_matrix().to_4x4()
    scale_matrix = Matrix.Diagonal((*scale, 1.0))
    return Matrix.Translation(location) @ rotation_matrix @ scale_matrix


def add_primitive(bm, kind, matrix, material_index):
    if kind == "cube":
        result = bmesh.ops.create_cube(bm, size=1.0, matrix=matrix)
    elif kind == "sphere":
        result = bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=6, radius=0.5, matrix=matrix)
    else:
        top = 0.0 if kind == "cone" else 0.5
        segments = 4 if kind == "wedge" else 10
        result = bmesh.ops.create_cone(
            bm, cap_ends=True, segments=segments, radius1=0.5, radius2=top, depth=1.0, matrix=matrix
        )
    for vert in result["verts"]:
        for face in vert.link_faces:
            face.material_index = material_index


def bmesh_object(name, bm, materials):
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    for material in materials:
        mesh.materials.append(material)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def triangle_count(obj):
    return sum(len(polygon.vertices) - 2 for polygon in obj.data.polygons)


def configure_render(scene, width, height, transparent):
    scene.render.resolution_x = width
    scene.render.resolution_y = height
    scene.render.resolution_percentage = 100
    scene.render.film_transparent = transparent
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGBA" if transparent else "RGB"
    scene.render.dither_intensity = 0.0
    scene.view_settings.view_transform = "Standard"
    scene.view_settings.look = "None"


def configure_eevee(scene, samples):
    scene.render.engine = "BLENDER_EEVEE"
    scene.eevee.taa_render_samples = samples


def set_world(scene, color, strength):
    world = bpy.data.worlds.new("World")
    world.use_nodes = True
    background = world.node_tree.nodes["Background"]
    background.inputs["Color"].default_value = color
    background.inputs["Strength"].default_value = strength
    world.color = color[:3]
    scene.world = world


def add_sun(strength, tilt, turn):
    data = bpy.data.lights.new("Sun", "SUN")
    data.energy = strength
    data.angle = math.radians(4)
    obj = bpy.data.objects.new("Sun", data)
    obj.rotation_euler = (math.radians(tilt), 0, math.radians(turn))
    bpy.context.scene.collection.objects.link(obj)


def add_camera(scene, ortho_scale, tilt, turn, distance, target):
    data = bpy.data.cameras.new("Camera")
    data.type = "ORTHO"
    data.ortho_scale = ortho_scale
    data.clip_end = 200
    obj = bpy.data.objects.new("Camera", data)
    rotation = Euler((math.radians(tilt), 0, math.radians(turn)))
    obj.rotation_euler = rotation
    obj.location = rotation.to_matrix() @ Vector((0, 0, distance)) + Vector(target)
    scene.collection.objects.link(obj)
    scene.camera = obj


def render_to(scene, path):
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def downscale(source, target, size):
    image = bpy.data.images.load(source)
    image.alpha_mode = "STRAIGHT"
    image.scale(size, size)
    image.filepath_raw = target
    image.file_format = "PNG"
    image.save()
    bpy.data.images.remove(image)


def export_glb(path, objects):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.ops.export_scene.gltf(filepath=path, export_format="GLB", use_selection=True, export_yup=True)
