import math

import bpy
import numpy as np
from mathutils import Vector

import wm_mat
from wm_util import lin


def new_mesh_object(name, verts, tris, smooth):
    mesh = bpy.data.meshes.new(name)
    mesh.vertices.add(len(verts))
    mesh.vertices.foreach_set("co", np.asarray(verts, np.float32).ravel())
    mesh.loops.add(len(tris) * 3)
    mesh.loops.foreach_set("vertex_index", np.asarray(tris, np.int32).ravel())
    mesh.polygons.add(len(tris))
    mesh.polygons.foreach_set("loop_start", np.arange(len(tris), dtype=np.int32) * 3)
    mesh.polygons.foreach_set("use_smooth", np.asarray(smooth, bool))
    mesh.update()
    mesh.validate()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def point_attribute(obj, name, values, kind="FLOAT"):
    attr = obj.data.attributes.new(name, kind, "POINT")
    attr.data.foreach_set("color" if kind == "FLOAT_COLOR" else "value", np.asarray(values, np.float32).ravel())


def part_object(name, part):
    obj = new_mesh_object(name, part.v, part.t, part.smooth)
    point_attribute(obj, "col", np.hstack([part.col, np.ones((len(part.v), 1))]), "FLOAT_COLOR")
    point_attribute(obj, "kind", part.kind)
    return obj


def terrain_object(hf):
    ny, nx = hf.elev.shape
    gx, gy = np.meshgrid(hf.x, hf.y)
    verts = np.stack([gx, gy, hf.z(hf.elev)], -1).reshape(-1, 3)
    idx = np.arange(ny * nx).reshape(ny, nx)
    a, b, c, d = idx[:-1, :-1].ravel(), idx[:-1, 1:].ravel(), idx[1:, 1:].ravel(), idx[1:, :-1].ravel()
    tris = np.concatenate([np.stack([a, b, c], -1), np.stack([a, c, d], -1)])
    obj = new_mesh_object("terrain", verts, tris, np.ones(len(tris), bool))
    for name in ("elev", "coast", "forest", "farm", "grad", "urban"):
        point_attribute(obj, name, getattr(hf, name).ravel())
    for name, values in getattr(hf, "extra", {}).items():
        point_attribute(obj, name, values.ravel())
    return obj


def aim(obj, target, direction_to_target):
    obj.rotation_euler = direction_to_target.to_track_quat("-Z", "Y").to_euler()


def place_camera(obj, cfg, proj):
    x, y = proj.xy(cfg["lon"], cfg["lat"])
    data = obj.data
    fov = 2 * math.atan(data.sensor_width / 2 / cfg["focal"])
    dist = cfg["width_km"] / (2 * math.tan(fov / 2))
    tilt = math.radians(cfg["tilt"])
    obj.location = Vector((x, y, 0.0)) - Vector((0, math.sin(tilt), -math.cos(tilt))) * dist
    obj.rotation_euler = (tilt, 0, 0)
    data.dof.use_dof = cfg["fstop"] > 0
    data.dof.aperture_fstop = max(cfg["fstop"], 0.001)
    data.dof.focus_distance = dist


def make_camera(cfg, proj):
    data = bpy.data.cameras.new("cam")
    data.lens = cfg["focal"]
    data.clip_start, data.clip_end = 1.0, max(20000.0, cfg["width_km"] * 8)
    obj = bpy.data.objects.new("cam", data)
    place_camera(obj, cfg, proj)
    bpy.context.scene.collection.objects.link(obj)
    bpy.context.scene.camera = obj
    return obj


def add_text(text, position, size, material):
    curve = bpy.data.curves.new("label", "FONT")
    curve.body, curve.size, curve.align_x = text, size, "CENTER"
    obj = bpy.data.objects.new("label", curve)
    obj.location = position
    obj.data.materials.append(material)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def make_sun():
    data = bpy.data.lights.new("sun", "SUN")
    data.angle = math.radians(8.0)
    obj = bpy.data.objects.new("sun", data)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def setup_eevee(scene, width, height, samples):
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x, scene.render.resolution_y = width, height
    scene.render.resolution_percentage = 100
    scene.eevee.taa_render_samples = samples
    scene.render.image_settings.file_format = "PNG"


def setup_cycles(scene, shot, samples_scale):
    r = shot["render"]
    scene.render.engine = "CYCLES"
    scene.render.resolution_x, scene.render.resolution_y = r["width"], r["height"]
    scene.render.resolution_percentage = int(100 * samples_scale)
    scene.cycles.samples = r["samples"] if samples_scale >= 1 else 24
    scene.cycles.use_denoising = True
    scene.cycles.denoiser = "OPENIMAGEDENOISE"
    scene.cycles.device = "GPU"
    prefs = bpy.context.preferences.addons["cycles"].preferences
    prefs.compute_device_type = "CUDA"
    prefs.get_devices()
    for device in prefs.devices:
        device.use = device.type == "CUDA"
    scene.render.image_settings.file_format = "PNG"
    scene.cycles.max_bounces = 6


def set_world(scene, world_cfg):
    world = bpy.data.worlds.new("world")
    world.use_nodes = True
    bg = world.node_tree.nodes["Background"]
    bg.inputs["Color"].default_value = (*lin(world_cfg["color"]), 1.0)
    bg.inputs["Strength"].default_value = world_cfg["strength"]
    scene.world = world


def vertex_color_material():
    material = bpy.data.materials.new("prop_vertex_color")
    material.use_nodes = True
    tree = material.node_tree
    shader = tree.nodes["Principled BSDF"]
    node = tree.nodes.new("ShaderNodeVertexColor")
    node.layer_name = "col"
    tree.links.new(node.outputs["Color"], shader.inputs["Base Color"])
    shader.inputs["Roughness"].default_value = 0.8
    return material


def apply_look(sun_obj, scene, look):
    sun = look["sun"]
    sun_obj.data.energy = sun["energy"]
    sun_obj.data.color = lin(sun["color"])
    az, alt = math.radians(sun["az"]), math.radians(sun["alt"])
    toward = Vector((math.sin(az) * math.cos(alt), math.cos(az) * math.cos(alt), math.sin(alt)))
    sun_obj.rotation_euler = (-toward).to_track_quat("-Z", "Y").to_euler()
    set_world(scene, look["world"])
    scene.view_settings.view_transform = look["view"]
    scene.view_settings.look = "None"
    scene.view_settings.exposure = look["exposure"]


class WorldMap:
    def __init__(self, cfg, shot, hf, props, proj, finish=None):
        self.cfg, self.shot, self.proj = cfg, shot, proj
        self.scene = bpy.context.scene
        self.terrain = terrain_object(hf)
        self.props = part_object("props", props) if props is not None else None
        self.sun = make_sun()
        self.camera = make_camera(shot["camera"], proj)
        self.terrain.data.materials.append(wm_mat.terrain_material(cfg["palette"], shot, finish))
        self.prop_material = wm_mat.prop_material(cfg["palette"])
        if self.props:
            self.props.data.materials.append(self.prop_material)
        apply_look(self.sun, self.scene, cfg["look"])

    def render(self, path):
        self.scene.render.filepath = path
        bpy.ops.render.render(write_still=True)
