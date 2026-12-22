import json
import math
import random
from pathlib import Path

import bpy
import uk_batch_preview
import uk_shader
import uk_studio
from mathutils import Vector

HERE = Path(__file__).resolve().parent
STYLE = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
CONFIG = json.loads((HERE / "anim_style.json").read_text(encoding="utf-8"))
PREVIEW = CONFIG["preview"]
MOTION = CONFIG["motion"]
RANDOM = random.Random(CONFIG["seed"])


def profile(name):
    group = next((key for key, names in CONFIG["assets"].items() if name in names), CONFIG["fallback"])
    return CONFIG["profiles"][group]


def folder_for(name):
    for directory in ("astra", "astra_sea", "astra_structure", "animkit"):
        folder = HERE.parent / directory / "results" / name
        if (folder / "stats.json").exists():
            return folder
    raise FileNotFoundError(name)


def surface(name, folder, prefix):
    paths = {key: folder / f"{prefix}_{key}.png" for key in ("ao", "mask", "matid", "normal")}
    style = STYLE
    catalog = STYLE["catalog"]
    if not any(name in catalog[key] for key in ("land", "air", "sea", "structure")) and name != "tank":
        spec = next((items[name] for items in catalog.values() if isinstance(items, dict) and name in items), {})
        style = uk_batch_preview.sample_style(STYLE, spec)
    return uk_shader.preview(
        name, paths, style, style["tank"]["era"], style["team_examples"]["orange"]["colour"], "field"
    )


class Actor:
    def __init__(self, name):
        folder = folder_for(name)
        self.stats = json.loads((folder / "stats.json").read_text(encoding="utf-8"))
        prefix = ("mbt_gen3" if name == "tank" else name) + "_lod0"
        self.spec = profile("mbt_gen3" if name == "tank" else name)
        self.phase = math.radians(RANDOM.uniform(*CONFIG["phase_range_deg"]))
        self.rate = 1 + RANDOM.uniform(-1, 1) * CONFIG["speed_jitter"]
        bpy.ops.object.select_all(action="DESELECT")
        bpy.ops.import_scene.fbx(filepath=str(folder / (prefix + ".fbx")))
        self.parts = {part.name.split(".")[0]: part for part in bpy.context.selected_objects}
        self.body = self.parts["body"]
        material = surface(name, folder, prefix)
        for part in self.parts.values():
            if part.type == "MESH":
                part.data.materials.clear()
                part.data.materials.append(material)
            part.name = name + "_" + part.name
        self.rest = {key: part.location.copy() for key, part in self.parts.items()}

    def place(self, position, yaw=0, tilt=(0, 0)):
        self.body.location = position
        self.body.rotation_euler = (tilt[0], tilt[1], yaw - math.pi / 2)

    def gear(self, amount):
        self.parts["gear"].location.z = self.rest["gear"].z + self.stats["gear_retract_up_m"] * amount


def solid(name, colour):
    material = bpy.data.materials.get(name)
    if material is None:
        material = bpy.data.materials.new(name)
        material.diffuse_color = (*colour, 1)
        material.use_nodes = True
        surface_node = material.node_tree.nodes["Principled BSDF"]
        surface_node.inputs["Base Color"].default_value = (*colour, 1)
        surface_node.inputs["Roughness"].default_value = 0.86
        if name == "flare":
            surface_node.inputs["Emission Color"].default_value = (*colour, 1)
            surface_node.inputs["Emission Strength"].default_value = 6
    return material


def box(position, size, material, angle=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=position)
    obj = bpy.context.object
    obj.scale = size
    obj.rotation_euler.z = angle
    obj.data.materials.append(material)
    return obj


def stage(category):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    uk_studio.stage(PREVIEW["resolution"], PREVIEW["samples"])
    span = PREVIEW["span_m"][category]
    uk_studio.camera((-90, PREVIEW["view_deg"], span * 3), target=Vector((0, 0, 0)))
    scene = bpy.context.scene
    scene.cycles.max_bounces = 2
    scene.camera.data.type = "ORTHO"
    scene.camera.data.ortho_scale = span
    scene.camera.data.clip_end = span * 8
    ground = bpy.data.objects["ground"]
    ground.scale = (span, span, 1)
    ground.location.z = -0.03
    coastal = category in ("sea", "energy_port")
    path = HERE.parent / ("java_cerah.png" if coastal else "work/shots/crop_new.png")
    uk_batch_preview.backdrop(path, "port" if category == "energy_port" else coastal)
    if category == "sea":
        nodes = ground.data.materials[0].node_tree.nodes
        scale = next(node for node in nodes if node.type == "VECT_MATH" and node.operation == "MULTIPLY_ADD")
        scale.inputs[1].default_value = (0.087, 0.094, 1)
        scale.inputs[2].default_value = (0.1, 0.706, 0)
    return scene


def ease(value):
    unit = min(1, max(0, value))
    return unit * unit * (3 - 2 * unit)


def arc(distance, radius):
    angle = distance / radius
    return radius * math.sin(angle), radius * (1 - math.cos(angle)), angle
