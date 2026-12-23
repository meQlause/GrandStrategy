import math

import bpy
import numpy as np


def use_gpu():
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    try:
        prefs = bpy.context.preferences.addons["cycles"].preferences
        prefs.compute_device_type = "CUDA"
        prefs.get_devices()
        for dev in prefs.devices:
            dev.use = dev.type == "CUDA"
        if any(d.type == "CUDA" for d in prefs.devices):
            scene.cycles.device = "GPU"
            return "GPU"
    except (KeyError, TypeError, AttributeError):
        pass
    return "CPU"


def unwrap(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(48), island_margin=0.004, area_weight=0.0)
    bpy.ops.uv.pack_islands(margin=0.004, rotate=True)
    bpy.ops.object.mode_set(mode="OBJECT")


def new_material(name):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    return mat


def new_world():
    world = bpy.data.worlds.new("w")
    world.use_nodes = True
    return world


def node(nodes, kind, **props):
    item = nodes.new(kind)
    for key, value in props.items():
        setattr(item, key, value)
    return item


def noise(nodes, links, scale, detail=2.0, roughness=0.5):
    tex = node(nodes, "ShaderNodeTexNoise")
    coord = node(nodes, "ShaderNodeTexCoord")
    links.new(coord.outputs["Object"], tex.inputs["Vector"])
    tex.inputs["Scale"].default_value = scale
    tex.inputs["Detail"].default_value = detail
    tex.inputs["Roughness"].default_value = roughness
    return tex.outputs["Fac"]


def math_node(nodes, links, op, a, b, clamp=False):
    item = node(nodes, "ShaderNodeMath", operation=op, use_clamp=clamp)
    for slot, value in ((0, a), (1, b)):
        if isinstance(value, (int, float)):
            item.inputs[slot].default_value = value
        else:
            links.new(value, item.inputs[slot])
    return item.outputs[0]


def source_material(cfg):
    mat = new_material("src_bake")
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out = node(nodes, "ShaderNodeOutputMaterial")
    emit = node(nodes, "ShaderNodeEmission")
    links.new(emit.outputs[0], out.inputs["Surface"])
    attrs = {k: node(nodes, "ShaderNodeAttribute", attribute_name=k).outputs["Fac"] for k in ("matid", "prim", "paint", "clean")}
    bevel = node(nodes, "ShaderNodeBevel", samples=16)
    bevel.inputs["Radius"].default_value = cfg["wear_bevel_radius"]
    geo = node(nodes, "ShaderNodeNewGeometry")
    dot = node(nodes, "ShaderNodeVectorMath", operation="DOT_PRODUCT")
    links.new(bevel.outputs[0], dot.inputs[0])
    links.new(geo.outputs["Normal"], dot.inputs[1])
    chips = noise(nodes, links, cfg["wear_noise_scale"], 8.0)
    edge = math_node(nodes, links, "MULTIPLY", math_node(nodes, links, "SUBTRACT", 1.0, dot.outputs["Value"]), 9.0, True)
    grit = math_node(nodes, links, "MULTIPLY", chips, 1.6)
    solid = math_node(nodes, links, "LESS_THAN", attrs["matid"], 6 / 8)
    dusty = math_node(nodes, links, "SUBTRACT", 1.0, attrs["clean"])
    cover = math_node(nodes, links, "MULTIPLY", math_node(nodes, links, "MULTIPLY", attrs["paint"], solid), dusty)
    wear = math_node(nodes, links, "MULTIPLY", math_node(nodes, links, "MULTIPLY", edge, grit, True), cover)
    ao = node(nodes, "ShaderNodeAmbientOcclusion", samples=cfg.get("ao_rays", 32), only_local=True)
    ao.inputs["Distance"].default_value = cfg["ao_distance"]
    coord = node(nodes, "ShaderNodeTexCoord")
    xyz = node(nodes, "ShaderNodeSeparateXYZ")
    links.new(coord.outputs["Object"], xyz.inputs[0])
    low = node(nodes, "ShaderNodeMapRange", interpolation_type="SMOOTHSTEP")
    links.new(xyz.outputs["Z"], low.inputs["Value"])
    low.inputs["From Min"].default_value, low.inputs["From Max"].default_value = cfg.get("ground_dust", (1.4, 0.2))
    cavity = math_node(nodes, links, "MULTIPLY", math_node(nodes, links, "SUBTRACT", 1.0, ao.outputs["AO"]), 1.3)
    patch = noise(nodes, links, 1.0, 4.0)
    dirt = math_node(nodes, links, "MULTIPLY", math_node(nodes, links, "ADD", cavity, low.outputs["Result"]),
                     math_node(nodes, links, "ADD", patch, 0.3), True)
    dirt = math_node(nodes, links, "MULTIPLY", dirt, dusty)
    combine = node(nodes, "ShaderNodeCombineColor")
    links.new(attrs["prim"], combine.inputs[0])
    links.new(attrs["paint"], combine.inputs[1])
    links.new(wear, combine.inputs[2])
    surface = grain(nodes, links, attrs["paint"], geo, cfg)
    return mat, emit, {"normal": surface, "matid": attrs["matid"], "mask": combine.outputs[0], "dirt": dirt, "ao": ao.outputs["AO"]}


def grain(nodes, links, paint, geo, cfg):
    fine = noise(nodes, links, cfg["grain_scale"], 4.0)
    up = node(nodes, "ShaderNodeSeparateXYZ")
    links.new(geo.outputs["Normal"], up.inputs[0])
    flat = math_node(nodes, links, "GREATER_THAN", up.outputs["Z"], 0.8)
    amount = math_node(nodes, links, "MULTIPLY", paint, math_node(nodes, links, "ADD", math_node(nodes, links, "MULTIPLY", flat, cfg["nonskid"]), cfg["grain"]))
    bump = node(nodes, "ShaderNodeBump")
    bump.inputs["Distance"].default_value = 0.012
    links.new(amount, bump.inputs["Strength"])
    links.new(fine, bump.inputs["Height"])
    diffuse = node(nodes, "ShaderNodeBsdfDiffuse")
    links.new(bump.outputs[0], diffuse.inputs["Normal"])
    return diffuse.outputs[0]


def new_image(name, size, alpha=False):
    img = bpy.data.images.new(name, size, size, alpha=alpha, float_buffer=False, is_data=True)
    img.colorspace_settings.name = "Non-Color"
    return img


def target(low, img):
    if not low.data.materials:
        mat = new_material("bake_target")
        low.data.materials.append(mat)
    mat = low.data.materials[0]
    nodes = mat.node_tree.nodes
    tex = nodes.get("bake_img") or nodes.new("ShaderNodeTexImage")
    tex.name = "bake_img"
    tex.image = img
    nodes.active = tex


def bake(high, low, kind, img, cfg, samples):
    scene = bpy.context.scene
    scene.cycles.samples = samples
    target(low, img)
    bpy.ops.object.select_all(action="DESELECT")
    high.select_set(True)
    low.select_set(True)
    bpy.context.view_layer.objects.active = low
    settings = scene.render.bake
    settings.use_selected_to_active = True
    settings.cage_extrusion = cfg["cage_extrusion"]
    settings.max_ray_distance = cfg["max_ray_distance"]
    settings.margin = cfg["margin_px"]
    settings.target = "IMAGE_TEXTURES"
    bpy.ops.object.bake(type=kind)


def pixels(img):
    arr = np.empty(img.size[0] * img.size[1] * 4, np.float32)
    img.pixels.foreach_get(arr)
    return arr.reshape(img.size[1], img.size[0], 4)


def save(img, path):
    img.filepath_raw = str(path)
    img.file_format = "PNG"
    img.save()


def bake_all(high, low, size, cfg, out_dir, prefix):
    mat, emit, sockets = source_material(cfg)
    high.data.materials.clear()
    high.data.materials.append(mat)
    links = mat.node_tree.links
    images = {}
    for key in ("normal", "ao", "matid", "mask", "dirt"):
        images[key] = new_image(f"{prefix}_{key}", size)
    surface = mat.node_tree.nodes["Material Output"].inputs["Surface"]
    links.new(sockets["normal"], surface)
    bake(high, low, "NORMAL", images["normal"], cfg, 4)
    links.new(emit.outputs[0], surface)
    samples = {"matid": 4, "mask": 24, "dirt": 24, "ao": cfg["ao_samples"]}
    for key in ("matid", "mask", "dirt", "ao"):
        links.new(sockets[key], emit.inputs["Color"])
        bake(high, low, "EMIT", images[key], cfg, samples[key])
    mask = new_image(f"{prefix}_maskrgba", size, alpha=True)
    rgba = pixels(images["mask"]).copy()
    rgba[..., 3] = pixels(images["dirt"])[..., 0]
    mask.pixels.foreach_set(rgba.ravel())
    mask.alpha_mode = "CHANNEL_PACKED"
    paths = {}
    for key, img in (("normal", images["normal"]), ("ao", images["ao"]), ("matid", images["matid"]), ("mask", mask)):
        paths[key] = out_dir / f"{prefix}_{key}.png"
        save(img, paths[key])
    return paths
