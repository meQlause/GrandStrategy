from pathlib import Path

import bpy
from mathutils import Vector

import uk_shots
import uk_studio


def frame(obj, view, factor):
    center = sum((Vector(point) for point in obj.bound_box), Vector()) / 8
    span = max(obj.dimensions)
    uk_studio.camera((*view, span * 3), target=center)
    camera = bpy.context.scene.camera.data
    camera.type = "ORTHO"
    camera.ortho_scale = span * factor
    camera.clip_end = span * 12
    ground = bpy.data.objects["ground"]
    ground.scale = (span, span, 1)
    ground.location.z = min(0, min(point[2] for point in obj.bound_box)) - 0.01


def lineup(meshes, output):
    span = max(meshes["lod0"].dimensions)
    for index in range(3):
        obj = meshes[f"lod{index}"]
        obj.hide_render = False
        obj.location.x = (index - 1) * span * 1.16
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = 1260, 420
    frame(meshes["lod0"], (-90, 58), 3.6)
    uk_studio.shoot(output)
    for obj in meshes.values():
        obj.location.x = 0


def backdrop(path, coast):
    mat = bpy.data.objects["ground"].data.materials[0]
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    image = nodes.new("ShaderNodeTexImage")
    image.image = bpy.data.images.load(str(path))
    coords = nodes.new("ShaderNodeTexCoord")
    scale = nodes.new("ShaderNodeVectorMath")
    scale.operation = "MULTIPLY_ADD"
    scale.inputs[1].default_value = (0.401, 1, 1)
    scale.inputs[2].default_value = (0.59, 0, 0)
    if coast:
        scale.inputs[1].default_value = (0.13, 0.139, 1)
        scale.inputs[2].default_value = (0.0566, 0.68, 0)
    if coast == "base":
        scale.inputs[1].default_value = (0.16, 0.106, 1)
        scale.inputs[2].default_value = (0.006, 0.718, 0)
    if coast == "port":
        scale.inputs[1].default_value = (0.074, 0.126, 1)
        scale.inputs[2].default_value = (0.184, 0.579, 0)
    links.new(coords.outputs["Window"], scale.inputs[0])
    links.new(scale.outputs[0], image.inputs["Vector"])
    links.new(image.outputs["Color"], nodes["Principled BSDF"].inputs["Base Color"])


def crop(obj, output, spec):
    work = Path(__file__).resolve().parent.parent / "work"
    with bpy.data.libraries.load(str(work / "tank.blend")) as (_, target):
        target.objects = ["mbt_gen3_lod0"]
    tank = target.objects[0]
    bpy.context.scene.collection.objects.link(tank)
    tank.hide_render = False
    span = max(11, *obj.dimensions)
    tank.location = (-0.43 * span, -0.25 * span, 0)
    obj.location = (0.41 * span, 0.19 * span, 0)
    if span > 60:
        tank.location = (-0.39 * span, -0.16 * span, 0)
        obj.location = (0.17 * span, 0.073 * span, 0)
    coast = spec.get("budget", spec["category"]) == "sea"
    if coast:
        tank.location = (-0.54 * span, -0.19 * span, 0)
        obj.location = (0.249 * span, 0.127 * span, 0)
    if spec["name"] == "energy_wind_offshore":
        coast = True
        tank.location = (-0.54 * span, -0.19 * span, 0)
    if spec["name"] in ("port_container", "port_oil", "harbour_fishing"):
        coast = "port"
        tank.location = (-0.534 * span, -0.24 * span, 0)
        obj.location = (0.091 * span, 0, 0)
    if spec["name"] == "naval_base":
        coast = "base"
        tank.location = (-0.53 * span, -0.25 * span, 0)
        obj.location = (0.094 * span, 0, 0)
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = 960, 576
    frame(obj, (-90, 58), (1.72 if span > 60 else 2.37) * span / max(obj.dimensions))
    backdrop(work.parent / "java_cerah.png" if coast else work / "shots" / "crop_new.png", coast)
    tank.location.z = bpy.data.objects["ground"].location.z + 0.01
    uk_studio.shoot(output)


def sample_style(style, spec):
    from copy import deepcopy

    result = deepcopy(style)
    palette = style["catalog"]["sample_palette"]
    era = result["eras"][style["tank"]["era"]]
    for material in style["materials"]:
        era[material] = spec.get(material, palette[material])
        era["roughness"][material] = 0.48 if material == "glass" else 0.79
        era["metallic"][material] = 0
    result["team_examples"]["orange"]["colour"] = palette["accent"]
    result["mask_slots"]["team_tint"]["strength"] = 0
    result["wear_levels"]["field"] = result["wear_levels"]["fresh"]
    return result


def shots(out, style, spec, assets):
    if spec["category"] not in style["budgets"]:
        style = sample_style(style, spec)
    meshes, paths = assets
    folder = out / "shots"
    folder.mkdir(exist_ok=True)
    prefix = str(folder / spec["name"]) + "_"
    uk_studio.stage((624, 520), 5)
    bpy.context.scene.render.use_persistent_data = True
    obj = meshes["lod0"]
    uk_studio.only(obj.name)
    for key in paths:
        uk_shots.variant(meshes[key], paths[key], style, style["tank"]["era"], "orange", "field")
    frame(obj, (39, 26), 1.43)
    uk_studio.shoot(prefix + "turn_front34.png")
    frame(obj, (-90, 90), 1.34)
    uk_studio.shoot(prefix + "top.png")
    frame(obj, (-61, 57), 1.48)
    teams = () if spec["category"] not in style["budgets"] else ("blue", "purple", "orange")
    for team in teams:
        uk_shots.variant(obj, paths["lod0"], style, style["tank"]["era"], team, "field")
        uk_studio.shoot(prefix + "team_" + team + ".png")
    lineup(meshes, prefix + "lods.png")
    uk_studio.only(obj.name)
    crop(obj, prefix + "crop.png", spec)


def read_asset(folder, key):
    import math

    prefix = folder.name + "_" + key
    bpy.ops.object.select_all(action="DESELECT")
    bpy.ops.import_scene.fbx(filepath=str(folder / (prefix + ".fbx")))
    root = bpy.data.objects["body"]
    parts = list(bpy.context.selected_objects)
    matrices = {part: part.matrix_world.copy() for part in parts}
    for part in parts:
        part.parent = None
        part.matrix_world = matrices[part]
    obj = root
    if root.type == "EMPTY":
        bpy.data.objects.remove(root, do_unlink=True)
        obj = bpy.context.selected_objects[0]
    bpy.context.view_layer.objects.active = obj
    if len(bpy.context.selected_objects) > 1:
        bpy.ops.object.join()
    obj.rotation_euler.z -= math.pi / 2
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    obj.name = prefix
    paths = {kind: folder / f"{prefix}_{kind}.png" for kind in ("ao", "mask", "matid", "normal")}
    return obj, paths


def refresh(out, style, spec, mode):
    name = spec["name"]
    if mode == "preview":
        meshes, paths = {}, {}
        for key in ("lod0", "lod1", "lod2"):
            meshes[key], paths[key] = read_asset(out / name, key)
        shots(out, style, spec, (meshes, paths))
        return
    obj, paths = read_asset(out / name, "lod0")
    uk_studio.stage((960, 576), 5)
    uk_shots.variant(obj, paths, style, style["tank"]["era"], "orange", "field")
    crop(obj, out / "shots" / f"{name}_crop.png", spec)
