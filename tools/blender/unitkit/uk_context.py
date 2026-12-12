import argparse
import json
import math
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import bpy  # noqa: E402
from mathutils import Vector  # noqa: E402

SHOT = {"target": [761, 291], "width": 100.0, "tilt": 40.0, "focal": 36.0, "tank_px": 9.0,
        "orange": [[744, 280, 0.05], [740, 291, -0.04], [746, 301, 0.1]],
        "purple": [[777, 284, 3.05], [780, 297, 3.2]]}
TANK_LEN_M = 11.2


def parse():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--work", required=True)
    parser.add_argument("--concepts", required=True)
    parser.add_argument("--kit", required=True)
    parser.add_argument("--samples", type=int, default=64)
    return parser.parse_args(argv)


def load_tank(work, name):
    with bpy.data.libraries.load(str(work / "tank.blend"), link=False) as (src, dst):
        dst.objects = [name]
    return dst.objects[0]


def shadow_material(cfg):
    import uk_bake
    mat = uk_bake.new_material("contact_shadow")
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out = nodes.new("ShaderNodeOutputMaterial")
    coord, grad = nodes.new("ShaderNodeTexCoord"), nodes.new("ShaderNodeTexGradient")
    grad.gradient_type = "SPHERICAL"
    links.new(coord.outputs["Object"], grad.inputs["Vector"])
    alpha = uk_bake.math_node(nodes, links, "MULTIPLY", uk_bake.math_node(nodes, links, "POWER", grad.outputs["Fac"], 0.6), cfg["alpha"])
    mix = nodes.new("ShaderNodeMixShader")
    dark = nodes.new("ShaderNodeEmission")
    dark.inputs["Color"].default_value = (0.02, 0.03, 0.03, 1.0)
    links.new(alpha, mix.inputs["Fac"])
    links.new(nodes.new("ShaderNodeBsdfTransparent").outputs[0], mix.inputs[1])
    links.new(dark.outputs[0], mix.inputs[2])
    links.new(mix.outputs[0], out.inputs["Surface"])
    return mat


def shadow(at, heading, size, mat):
    mesh = bpy.data.meshes.new("shadow")
    mesh.from_pydata([(-1, -1, 0), (1, -1, 0), (1, 1, 0), (-1, 1, 0)], [], [(0, 1, 2, 3)])
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("shadow", mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.location = at
    obj.rotation_euler = (0, 0, heading)
    obj.scale = (size[0], size[1], 1)
    return obj


def place_new(style, work, scale, sun_dir):
    import uk_shader
    import war_core
    paths = json.loads((work / "stats.json").read_text(encoding="utf-8"))["paths"]["lod0"]
    base = load_tank(work, style["tank"]["name"] + "_lod0")
    cfg = style["rim"]["contact_shadow"]
    smat = shadow_material(cfg)
    placed = []
    for team in ("orange", "purple"):
        mat = uk_shader.preview("ctx_" + team, paths, style, style["tank"]["era"],
                                style["team_examples"][team]["colour"], "field")
        for px, py, yaw in SHOT[team]:
            obj = base.copy()
            obj.data = base.data.copy()
            obj.data.materials.clear()
            obj.data.materials.append(mat)
            bpy.context.scene.collection.objects.link(obj)
            spot = war_core.on_ground(px, py, 0.05)
            obj.location, obj.rotation_euler, obj.scale = spot, (0, 0, yaw), (scale,) * 3
            off = Vector((-sun_dir.x, -sun_dir.y, 0)).normalized() * cfg["offset"][0] * 7.6 * scale
            shadow(spot + off + Vector((0, 0, 0.0004)), yaw, (3.8 * scale * cfg["scale"][0], 1.8 * scale * cfg["scale"][1]), smat)
            placed.append(obj)
    return placed


def place_toys(cfg_war):
    import war_core
    import war_units
    for team_key, owner in (("orange", "Netherlands"), ("purple", "Germany")):
        for i, (px, py, yaw) in enumerate(SHOT[team_key]):
            obj = war_units.make("tank", f"toy_{team_key}_{i}", cfg_war["countries"][owner])
            obj.location = war_core.on_ground(px, py, 0.1)
            obj.rotation_euler = (0, 0, yaw)


def lights(sun_dir):
    scene = bpy.context.scene
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN"))
    scene.collection.objects.link(sun)
    sun.data.energy, sun.data.angle = 3.6, math.radians(4.0)
    sun.rotation_euler = sun_dir.to_track_quat("Z", "Y").to_euler()
    bg = scene.world.node_tree.nodes.get("Background") if scene.world.node_tree else None
    if bg is not None:
        bg.inputs["Color"].default_value = (0.55, 0.6, 0.68, 1.0)
        bg.inputs["Strength"].default_value = 0.75


def main():
    args = parse()
    sys.path.insert(0, args.concepts)
    import cc_scene
    import war_core
    import war_render
    concepts = Path(args.concepts)
    style = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
    cfg = json.loads((concepts / "war.json").read_text(encoding="utf-8"))
    cstyle = json.loads((concepts / "styles.json").read_text(encoding="utf-8"))[cfg["style"]]
    region_cfg = {**json.loads((concepts / "regions.json").read_text(encoding="utf-8"))[cfg["region"]], **cfg["map"]}
    zfield = war_render.build_map(cfg, cstyle, region_cfg, args.kit)
    war_core.setup(zfield, cfg["fps"], SHOT["tilt"])
    for obj in bpy.data.objects:
        if obj.type in ("FONT", "CURVE"):
            obj.hide_render = True
    cam = war_render.camera_rig()
    war_render.aim(cam, {"tilt": SHOT["tilt"], "focal": SHOT["focal"]}, SHOT["width"], SHOT["target"])
    war_render.settings(cfg, cstyle, (1920, 1080), args.samples)
    bpy.context.scene.cycles.use_denoising = True
    sun_dir = Vector((-0.45, 0.4, 0.8)).normalized()
    lights(sun_dir)
    out = Path(args.work) / "shots"
    out.mkdir(parents=True, exist_ok=True)
    scale = SHOT["tank_px"] * cc_scene.UNIT / TANK_LEN_M
    placed = place_new(style, Path(args.work), scale, sun_dir)
    war_render.shoot(out / "ctx_new.png")
    for obj in bpy.data.objects:
        if obj in placed or obj.name.startswith("shadow"):
            obj.hide_render = True
    place_toys(cfg)
    war_render.shoot(out / "ctx_toy.png")


if __name__ == "__main__":
    main()
