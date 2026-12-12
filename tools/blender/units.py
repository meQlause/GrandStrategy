import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import bmesh

import gs_common as gs

BODY, ACCENT, DARK, BASE = 0, 1, 2, 3

MODELS = {
    "infantry": [
        ("cube", (0, 0.09, 0.17), (0.14, 0.12, 0.34), (0, 0, 0), DARK),
        ("cube", (0, -0.09, 0.17), (0.14, 0.12, 0.34), (0, 0, 0), DARK),
        ("cube", (0, 0, 0.54), (0.28, 0.4, 0.4), (0, 0, 0), BODY),
        ("sphere", (0, 0, 0.88), (0.3, 0.3, 0.3), (0, 0, 0), ACCENT),
        ("sphere", (0, 0, 0.94), (0.38, 0.38, 0.26), (0, 0, 0), BODY),
        ("cube", (0.05, -0.26, 0.55), (0.12, 0.1, 0.34), (0, 0, 0), BODY),
        ("cube", (0.3, -0.18, 0.58), (0.8, 0.06, 0.08), (0, 0, -12), DARK),
        ("cube", (-0.02, 0.26, 0.55), (0.12, 0.1, 0.34), (0, 0, 0), BODY),
    ],
    "armour": [
        ("cube", (0, 0.42, 0.17), (1.5, 0.26, 0.34), (0, 0, 0), DARK),
        ("cube", (0, -0.42, 0.17), (1.5, 0.26, 0.34), (0, 0, 0), DARK),
        ("cube", (0, 0, 0.3), (1.35, 0.62, 0.28), (0, 0, 0), BODY),
        ("cylinder", (-0.08, 0, 0.56), (0.6, 0.6, 0.24), (0, 0, 0), BODY),
        ("cylinder", (0.55, 0, 0.58), (0.09, 0.09, 0.8), (0, 90, 0), DARK),
        ("cube", (-0.12, 0, 0.7), (0.2, 0.2, 0.06), (0, 0, 0), ACCENT),
    ],
    "artillery": [
        ("cylinder", (0, 0.4, 0.22), (0.44, 0.44, 0.1), (90, 0, 0), DARK),
        ("cylinder", (0, -0.4, 0.22), (0.44, 0.44, 0.1), (90, 0, 0), DARK),
        ("cube", (-0.1, 0, 0.28), (0.6, 0.5, 0.2), (0, 0, 0), BODY),
        ("cube", (0.25, 0, 0.45), (0.06, 0.6, 0.4), (0, 0, 0), ACCENT),
        ("cylinder", (0.5, 0, 0.66), (0.14, 0.14, 1.1), (0, 65, 0), DARK),
        ("cube", (-0.55, 0.15, 0.1), (0.7, 0.08, 0.08), (0, 0, 20), BODY),
        ("cube", (-0.55, -0.15, 0.1), (0.7, 0.08, 0.08), (0, 0, -20), BODY),
    ],
    "air": [
        ("cylinder", (0, 0, 0.25), (0.1, 0.1, 0.5), (0, 0, 0), DARK),
        ("cylinder", (0, 0, 0.75), (0.22, 0.22, 1.5), (0, 90, 0), BODY),
        ("cone", (0.85, 0, 0.75), (0.22, 0.22, 0.35), (0, 90, 0), ACCENT),
        ("cube", (-0.1, 0.4, 0.75), (0.5, 0.85, 0.05), (0, 0, 25), BODY),
        ("cube", (-0.1, -0.4, 0.75), (0.5, 0.85, 0.05), (0, 0, -25), BODY),
        ("cube", (-0.65, 0, 0.95), (0.3, 0.04, 0.3), (0, 0, 0), ACCENT),
        ("cube", (-0.65, 0, 0.78), (0.25, 0.6, 0.04), (0, 0, 0), BODY),
        ("sphere", (0.3, 0, 0.87), (0.35, 0.2, 0.15), (0, 0, 0), DARK),
    ],
    "naval": [
        ("cube", (-0.2, 0, 0.18), (1.3, 0.45, 0.3), (0, 0, 0), BODY),
        ("wedge", (0.7, 0, 0.18), (0.3, 0.45, 0.5), (0, 90, 0), BODY),
        ("cube", (-0.15, 0, 0.45), (0.5, 0.3, 0.22), (0, 0, 0), ACCENT),
        ("cube", (-0.15, 0, 0.62), (0.28, 0.22, 0.16), (0, 0, 0), BODY),
        ("cylinder", (-0.4, 0, 0.65), (0.14, 0.14, 0.25), (0, 0, 0), DARK),
        ("cylinder", (0.4, 0, 0.38), (0.22, 0.22, 0.1), (0, 0, 0), DARK),
        ("cylinder", (0.6, 0, 0.4), (0.05, 0.05, 0.35), (0, 90, 0), DARK),
    ],
}


def build_unit(name, palette, dark):
    bm = bmesh.new()
    for kind, location, size, rotation, material in MODELS[name]:
        gs.add_primitive(bm, kind, gs.transform(location, rotation, size), material)
    gs.add_primitive(bm, "cylinder", gs.transform((0, 0, -0.05), (0, 0, 0), (2.0, 2.0, 0.1)), BASE)
    materials = [
        gs.make_material(name + "_" + key, gs.hex_to_linear(code))
        for key, code in (("body", palette["body"]), ("accent", palette["accent"]), ("dark", dark), ("base", palette["base"]))
    ]
    return gs.bmesh_object(name, bm, materials)


def render_icon(scene, cfg, out_dir, name):
    big = os.path.join(out_dir, "%s_%d.png" % (name, cfg["icon_size"]))
    gs.render_to(scene, big)
    gs.downscale(big, os.path.join(out_dir, "%s_%d.png" % (name, cfg["small_size"])), cfg["small_size"])


def make_unit_assets(config, name, palette, out_dir):
    cfg = config["units"]
    scene = gs.reset_scene()
    obj = build_unit(name, palette, cfg["dark"])
    size = cfg["icon_size"]
    gs.configure_render(scene, size, size, True)
    gs.configure_eevee(scene, config["render"]["samples"])
    gs.set_world(scene, (1.0, 1.0, 1.0, 1.0), 0.6)
    gs.add_sun(1.3, 50, 35)
    cam = cfg["camera"]
    gs.add_camera(scene, cfg["ortho_scale"], cam["tilt"], cam["turn"], cam["distance"], (0, 0, cam["target_z"]))
    render_icon(scene, cfg, out_dir, name)
    gs.export_glb(os.path.join(out_dir, name + ".glb"), [obj])
    return gs.triangle_count(obj)


def main():
    config = gs.load_config()
    out_dir = gs.output_dir("units")
    for name, palette in config["units"]["types"].items():
        print("UNIT", name, "triangles:", make_unit_assets(config, name, palette, out_dir))


main()
