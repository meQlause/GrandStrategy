import json
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import bpy

import gs_common as gs

TAU = 2 * math.pi


def load_provinces():
    path = os.path.join(gs.ROOT, "data", "countries.json")
    with open(path, encoding="utf-8") as handle:
        countries = json.load(handle)
    return {p["id"]: set(p["neighbours"]) for c in countries for p in c["provinces"]}


def ring_order(adjacency):
    for province, neighbours in adjacency.items():
        if len(neighbours) != 2 or any(province not in adjacency[n] for n in neighbours):
            raise ValueError("province %s is not part of a simple ring" % province)
    order = [next(iter(adjacency))]
    while len(order) < len(adjacency):
        following = sorted(adjacency[order[-1]] - set(order[-2:]))
        if not following:
            raise ValueError("adjacency is not a single ring")
        order.append(following[0])
    if order[0] not in adjacency[order[-1]]:
        raise ValueError("adjacency does not close into a ring")
    return order


def coast_radius(angle, base, phases, amplitudes):
    wobble = sum(a * math.sin(k * angle + p) for k, p, a in zip((2, 3, 5, 7), phases, amplitudes))
    return base + wobble


def height_at(x, y, taper, relief):
    hills = 0.5 + 0.3 * math.sin(1.3 * x + 0.7) * math.cos(1.1 * y) + 0.2 * math.sin(2.7 * y - 1.1 * x)
    return relief * taper * max(hills, 0.0)


class RingGeometry:
    def __init__(self, cfg, count):
        rnd = random.Random(cfg["seed"])
        self.cfg = cfg
        self.count = count
        self.rows = cfg["radial_cells"]
        self.cols = cfg["angular_cells"]
        width = TAU / count
        self.offsets = [[rnd.uniform(-1, 1) * cfg["border_wobble"] * width for _ in range(self.rows + 1)] for _ in range(count)]
        self.inner = ([rnd.uniform(0, TAU) for _ in range(4)], (0.3, 0.2, 0.1, 0.06))
        self.outer = ([rnd.uniform(0, TAU) for _ in range(4)], (0.45, 0.3, 0.2, 0.1))

    def border_angle(self, index, row):
        return (index % self.count) * TAU / self.count + self.offsets[index % self.count][row]

    def vertex(self, index, col, row):
        start = self.border_angle(index, row)
        end = self.border_angle(index + 1, row) + (TAU if index + 1 == self.count else 0.0)
        angle = start if col == 0 else end if col == self.cols else start + (end - start) * col / self.cols
        inner = coast_radius(angle, self.cfg["inner_radius"], *self.inner)
        outer = coast_radius(angle, self.cfg["outer_radius"], *self.outer)
        fraction = row / self.rows
        radius = inner + (outer - inner) * fraction
        x, y = radius * math.cos(angle), radius * math.sin(angle)
        z = height_at(x, y, math.sin(math.pi * fraction) ** 0.7, self.cfg["relief"])
        return (round(x, 5), round(y, 5), round(z, 5))

    def sector(self, index):
        verts = [self.vertex(index, c, r) for r in range(self.rows + 1) for c in range(self.cols + 1)]
        stride = self.cols + 1
        faces = [
            (r * stride + c, (r + 1) * stride + c, (r + 1) * stride + c + 1, r * stride + c + 1)
            for r in range(self.rows)
            for c in range(self.cols)
        ]
        return verts, faces


def province_colors(order, cfg):
    seen = {}
    colors = {}
    for province in order:
        country = province.split("_")[0]
        step = seen.get(country, 0)
        seen[country] = step + 1
        factor = cfg["shade_steps"][step % len(cfg["shade_steps"])]
        colors[province] = gs.hex_to_linear(cfg["country_colors"][country], factor)
    return colors


def mask_colors(order):
    rgb = {p: (30 + n * 20, 40 + (n * 67) % 180, 40 + (n * 131) % 180) for n, p in enumerate(order, 1)}
    if len(set(rgb.values())) != len(rgb):
        raise ValueError("mask colours are not unique")
    return rgb


def build_land(cfg, order):
    geometry = RingGeometry(cfg, len(order))
    colors = province_colors(order, cfg)
    objects = []
    for index, province in enumerate(order):
        verts, faces = geometry.sector(index)
        material = gs.make_material(province, colors[province])
        objects.append(gs.mesh_object(province, verts, faces, [material]))
    return objects


def build_sea(cfg):
    half = cfg["sea_size"] / 2
    verts = [(-half, -half, cfg["sea_level"]), (half, -half, cfg["sea_level"]), (half, half, cfg["sea_level"]), (-half, half, cfg["sea_level"])]
    material = gs.make_material("sea", gs.hex_to_linear(cfg["sea_color"]))
    return gs.mesh_object("sea", verts, [(0, 1, 2, 3)], [material])


def check_adjacency(objects, adjacency):
    owners = {}
    for obj in objects:
        for vert in obj.data.vertices:
            owners.setdefault(tuple(round(c, 4) for c in vert.co), set()).add(obj.name)
    touching = {name: set() for name in adjacency}
    for names in owners.values():
        for name in names:
            touching[name] |= names - {name}
    if touching != adjacency:
        raise ValueError("generated borders differ from data/countries.json: %s" % touching)


def set_flat_mask_look(scene):
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.render_aa = "OFF"
    shading = scene.display.shading
    shading.light = "FLAT"
    shading.color_type = "OBJECT"
    shading.show_object_outline = False
    shading.show_cavity = False
    shading.show_shadows = False
    shading.show_specular_highlight = False
    gs.set_world(scene, (0.0, 0.0, 0.0, 1.0), 1.0)


def write_mask(scene, cfg, objects, sea, out_dir):
    rgb = mask_colors([o.name for o in objects])
    for obj in objects:
        obj.color = gs.hex_to_linear("#%02X%02X%02X" % rgb[obj.name])
    sea.hide_render = True
    set_flat_mask_look(scene)
    gs.render_to(scene, os.path.join(out_dir, "province_mask.png"))
    lookup = {
        "image": "province_mask.png",
        "width": cfg["image_size"],
        "height": cfg["image_size"],
        "background": "#000000",
        "camera": {"projection": "top-down orthographic", "center": [0, 0], "world_width": cfg["ortho_scale"], "x": "right", "y": "up"},
        "provinces": {"#%02X%02X%02X" % c: name for name, c in rgb.items()},
    }
    with open(os.path.join(out_dir, "province_mask.json"), "w", encoding="utf-8") as handle:
        json.dump(lookup, handle, indent=2)


def main():
    config = gs.load_config()
    cfg = config["map"]
    adjacency = load_provinces()
    order = ring_order(adjacency)
    out_dir = gs.output_dir("map")
    scene = gs.reset_scene()
    land = build_land(cfg, order)
    check_adjacency(land, adjacency)
    sea = build_sea(cfg)
    size = cfg["image_size"]
    gs.configure_render(scene, size, size, False)
    gs.configure_eevee(scene, config["render"]["samples"])
    gs.set_world(scene, (1.0, 1.0, 1.0, 1.0), cfg["ambient"])
    gs.add_sun(cfg["sun"]["strength"], cfg["sun"]["tilt"], cfg["sun"]["turn"])
    gs.add_camera(scene, cfg["ortho_scale"], 0, 0, 30, (0, 0, 0))
    gs.render_to(scene, os.path.join(out_dir, "map_topdown.png"))
    gs.export_glb(os.path.join(out_dir, "map.glb"), land + [sea])
    write_mask(scene, cfg, land, sea, out_dir)
    print("MAP triangles:", sum(gs.triangle_count(o) for o in land), "provinces:", len(land))


main()
