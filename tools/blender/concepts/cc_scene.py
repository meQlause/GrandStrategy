import math

import bpy
import numpy as np

from cc_np import F32, blur, hex_rgb, smoothstep

UNIT = 0.01


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def to_world(px, py, shape):
    return (px - shape[1] / 2.0) * UNIT, (shape[0] / 2.0 - py) * UNIT


def height_field(base, km_per_px, cfg):
    per_m = cfg["exaggeration"] * UNIT / (km_per_px * 1000.0)
    lift = smoothstep(0.0, 1.5, base["coast"]) * cfg["coast_lift"]
    return blur(np.maximum(base["height"], 0.0) * per_m, 1, 1) * (base["coast"] > -0.5) + lift


def sample_bilinear(field, px, py):
    px = np.clip(px, 0, field.shape[1] - 1.001)
    py = np.clip(py, 0, field.shape[0] - 1.001)
    x0, y0 = np.floor(px).astype(int), np.floor(py).astype(int)
    fx, fy = px - x0, py - y0
    top = field[y0, x0] * (1 - fx) + field[y0, x0 + 1] * fx
    bottom = field[y0 + 1, x0] * (1 - fx) + field[y0 + 1, x0 + 1] * fx
    return top * (1 - fy) + bottom * fy


def terrain(zfield, step):
    rows, cols = zfield.shape
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=cols // step, y_subdivisions=rows // step, size=1.0)
    obj = bpy.context.active_object
    mesh = obj.data
    co = np.empty(len(mesh.vertices) * 3, F32)
    mesh.vertices.foreach_get("co", co)
    co = co.reshape(-1, 3)
    u, v = co[:, 0] + 0.5, co[:, 1] + 0.5
    co[:, 2] = sample_bilinear(zfield, u * cols - 0.5, (1.0 - v) * rows - 0.5)
    co[:, 0], co[:, 1] = (u - 0.5) * cols * UNIT, (v - 0.5) * rows * UNIT
    mesh.vertices.foreach_set("co", co.ravel())
    mesh.update()
    return obj


def image_from_rgb(rgb, name):
    rows, cols = rgb.shape[:2]
    img = bpy.data.images.new(name, cols, rows, alpha=False)
    px = np.ones((rows, cols, 4), F32)
    px[..., :3] = np.flipud(rgb)
    img.pixels.foreach_set(px.ravel())
    img.update()
    return img


def emission_material(name, image=None, colour=None):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out = nodes.new("ShaderNodeOutputMaterial")
    emit = nodes.new("ShaderNodeEmission")
    links.new(emit.outputs[0], out.inputs["Surface"])
    if image is not None:
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = image
        tex.interpolation = "Cubic"
        links.new(tex.outputs["Color"], emit.inputs["Color"])
    else:
        emit.inputs["Color"].default_value = (*srgb_to_linear(colour), 1.0)
    return mat


def srgb_to_linear(rgb):
    rgb = np.asarray(rgb, F32)
    return tuple(float(c) for c in np.where(rgb <= 0.04045, rgb / 12.92, ((rgb + 0.055) / 1.055) ** 2.4))


def lambert_material(name, light_dir):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out, emit = nodes.new("ShaderNodeOutputMaterial"), nodes.new("ShaderNodeEmission")
    geo, attr = nodes.new("ShaderNodeNewGeometry"), nodes.new("ShaderNodeVertexColor")
    attr.layer_name = "Col"
    dot = nodes.new("ShaderNodeVectorMath")
    dot.operation = "DOT_PRODUCT"
    dot.inputs[1].default_value = light_dir
    remap = nodes.new("ShaderNodeMapRange")
    remap.inputs["From Min"].default_value, remap.inputs["To Min"].default_value = -1.0, 0.35
    remap.inputs["To Max"].default_value = 1.15
    mul = nodes.new("ShaderNodeVectorMath")
    mul.operation = "SCALE"
    links.new(geo.outputs["Normal"], dot.inputs[0])
    links.new(dot.outputs["Value"], remap.inputs["Value"])
    links.new(attr.outputs["Color"], mul.inputs[0])
    links.new(remap.outputs["Result"], mul.inputs["Scale"])
    links.new(mul.outputs["Vector"], emit.inputs["Color"])
    links.new(emit.outputs[0], out.inputs["Surface"])
    return mat


def camera(cfg, shape):
    tilt = math.radians(cfg["tilt"])
    half = math.atan(36.0 * 9 / 16 / 2 / cfg["focal"])
    dist = cfg["width_px"] * UNIT * cfg["focal"] / 36.0
    h, back = dist * math.cos(tilt), dist * math.sin(tilt)
    tx, ty = to_world(cfg["target"][0], cfg["target"][1], shape)
    cam_data = bpy.data.cameras.new("cam")
    cam_data.lens, cam_data.sensor_width, cam_data.clip_end = cfg["focal"], 36.0, 500.0
    cam = bpy.data.objects.new("cam", cam_data)
    cam.location = (tx, ty - back, h)
    cam.rotation_euler = (tilt, 0.0, 0.0)
    bpy.context.scene.collection.objects.link(cam)
    bpy.context.scene.camera = cam
    edges = []
    for ray in (tilt + half, tilt - half):
        offset = (h * math.tan(ray) - back) / UNIT
        edges.append((cfg["target"][1] - offset, h / math.cos(ray) * 36.0 / cfg["focal"] / UNIT))
    return edges


def render_settings(path, res, samples, world_rgb):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = samples
    scene.cycles.use_denoising = False
    scene.cycles.max_bounces = 0
    scene.cycles.filter_width = 1.2
    scene.render.resolution_x, scene.render.resolution_y = res
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.view_settings.view_transform = "Standard"
    scene.render.filepath = path
    world = bpy.data.worlds.new("w")
    world.color = srgb_to_linear(world_rgb)
    scene.world = world
