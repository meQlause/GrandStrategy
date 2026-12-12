import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import gs_common as gs
from ui_glyphs import GLYPHS

RIM, FACE, GLYPH = 0, 1, 2


def signed_area(points):
    return sum(x1 * y2 - x2 * y1 for (x1, y1), (x2, y2) in zip(points, points[1:] + points[:1])) / 2


def prism(points, bottom, top, material):
    if signed_area(points) < 0:
        points = points[::-1]
    count = len(points)
    verts = [(x, y, bottom) for x, y in points] + [(x, y, top) for x, y in points]
    faces = [tuple(range(count, 2 * count))]
    faces += [(i, (i + 1) % count, count + (i + 1) % count, count + i) for i in range(count)]
    return verts, faces, [material] * len(faces)


def badge_parts():
    verts, faces, mats = [], [], []
    for radius, top, material in ((1.0, 0.0, RIM), (0.9, 0.04, FACE)):
        ring = [(radius * math.cos(a * math.pi / 16), radius * math.sin(a * math.pi / 16)) for a in range(32)]
        parts = prism(ring, -0.2, top, material)
        faces += [tuple(i + len(verts) for i in f) for f in parts[1]]
        mats += parts[2]
        verts += parts[0]
    return verts, faces, mats


def glyph_parts(shapes, height):
    verts, faces, mats = [], [], []
    for layer, (points, key) in enumerate(shapes):
        part = prism(points, 0.04, 0.04 + height + 0.01 * layer, GLYPH if key == "g" else FACE)
        faces += [tuple(i + len(verts) for i in f) for f in part[1]]
        mats += part[2]
        verts += part[0]
    return verts, faces, mats


def build_icon(name, colors, height):
    shapes = GLYPHS[name]()
    badge = badge_parts()
    glyph = glyph_parts(shapes, height)
    verts = badge[0] + glyph[0]
    faces = badge[1] + [tuple(i + len(badge[0]) for i in f) for f in glyph[1]]
    mats = badge[2] + glyph[2]
    materials = [
        gs.make_material(name + "_rim", gs.hex_to_linear(colors["badge"], 0.55)),
        gs.make_material(name + "_face", gs.hex_to_linear(colors["badge"])),
        gs.make_material(name + "_glyph", gs.hex_to_linear(colors["glyph"])),
    ]
    return gs.mesh_object(name, verts, faces, materials, mats)


def make_icon(config, name, colors, out_dir):
    cfg = config["ui"]
    scene = gs.reset_scene()
    obj = build_icon(name, colors, cfg["glyph_height"])
    size = cfg["icon_size"]
    gs.configure_render(scene, size, size, True)
    gs.configure_eevee(scene, config["render"]["samples"])
    gs.set_world(scene, (1.0, 1.0, 1.0, 1.0), cfg["ambient"])
    gs.add_sun(cfg["sun"]["strength"], cfg["sun"]["tilt"], cfg["sun"]["turn"])
    gs.add_camera(scene, cfg["ortho_scale"], 0, 0, 20, (0, 0, 0))
    big = os.path.join(out_dir, "%s_%d.png" % (name, size))
    gs.render_to(scene, big)
    gs.downscale(big, os.path.join(out_dir, "%s_%d.png" % (name, cfg["small_size"])), cfg["small_size"])
    return gs.triangle_count(obj)


def main():
    config = gs.load_config()
    out_dir = gs.output_dir("ui")
    for name, colors in config["ui"]["icons"].items():
        print("ICON", name, "triangles:", make_icon(config, name, colors, out_dir))


main()
