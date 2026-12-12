import math

import bpy
import numpy as np

from cc_np import F32, hex_rgb
from cc_scene import UNIT, emission_material, lambert_material, sample_bilinear, srgb_to_linear, to_world


def house_sites(base, urban, cfg, seed):
    weight = base["built"] ** cfg["power"] * (urban >= cfg["min_class"])
    flat = weight.ravel() / weight.sum()
    count = int(cfg["count"])
    rng = np.random.default_rng(seed)
    idx = rng.choice(flat.size, size=count, p=flat)
    py, px = np.divmod(idx, weight.shape[1])
    px = px + rng.random(count)
    py = py + rng.random(count)
    core = base["built"].ravel()[idx]
    return px.astype(F32), py.astype(F32), core.astype(F32), rng


def house_geometry(cx, cy, z0, dims, yaw):
    w, d, h, r = dims
    c, s = math.cos(yaw), math.sin(yaw)
    corners = [(-w, -d), (w, -d), (w, d), (-w, d)]
    pts = [(cx + x * c - y * s, cy + x * s + y * c) for x, y in corners]
    verts = [(x, y, z0) for x, y in pts] + [(x, y, z0 + h) for x, y in pts]
    ridge = [(cx - w * c, cy - w * s), (cx + w * c, cy + w * s)]
    verts += [(x, y, z0 + h + r) for x, y in ridge]
    faces = [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 9, 8), (6, 7, 8, 9), (5, 6, 9), (7, 4, 8)]
    return verts, faces


def houses(base, urban, zfield, style, cfg):
    px, py, core, rng = house_sites(base, urban, cfg, 17)
    zs = sample_bilinear(zfield, px - 0.5, py - 0.5)
    pal = style["house"]
    roofs = [hex_rgb(c) for c in pal["roofs"]]
    wall = hex_rgb(pal["wall"])
    verts, faces, colours = [], [], []
    size = cfg["size"] * UNIT
    for i in range(len(px)):
        wx, wy = to_world(px[i], py[i], base["built"].shape)
        tall = 1.0 + cfg["tall"] * max(core[i] - 0.45, 0.0) * rng.random()
        dims = (size * (0.7 + 0.5 * rng.random()), size * (0.5 + 0.3 * rng.random()), size * 0.9 * tall, size * 0.7)
        v, f = house_geometry(wx, wy, float(zs[i]), dims, rng.random() * math.pi)
        offset = len(verts)
        verts += v
        faces += [tuple(k + offset for k in face) for face in f]
        roof = roofs[int(rng.random() * len(roofs))]
        colours += [wall] * 4 + [roof] * 2 + [wall] * 2
    return build_mesh("houses", verts, faces, colours, style)


def build_mesh(name, verts, faces, face_colours, style):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    attr = mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER")
    loop_cols = []
    for poly, colour in zip(mesh.polygons, face_colours):
        loop_cols += [(*srgb_to_linear(colour), 1.0)] * poly.loop_total
    attr.data.foreach_set("color", np.array(loop_cols, F32).ravel())
    obj = bpy.data.objects.new(name, mesh)
    obj.data.materials.append(lambert_material("house", style["house"].get("light", (-0.45, -0.35, 0.82))))
    bpy.context.scene.collection.objects.link(obj)
    return obj


def text_object(body, font, size, colour):
    curve = bpy.data.curves.new(body + "_c", "FONT")
    curve.body = body
    curve.font = font
    curve.size = size
    curve.align_x, curve.align_y = "CENTER", "CENTER"
    curve.space_character = 1.12
    obj = bpy.data.objects.new(body, curve)
    obj.data.materials.append(emission_material("t", colour=colour))
    bpy.context.scene.collection.objects.link(obj)
    return obj


def label(body, pos, size, style_label, kind):
    font = bpy.data.fonts.load(style_label.get(kind + "_font", style_label["font"]), check_existing=True)
    tilt = math.radians(style_label.get("tilt", 22))
    edge = size * style_label.get("outline", 0.07)
    angles = np.linspace(0, 2 * math.pi, 12, endpoint=False)
    shifts = [(math.cos(a) * edge, math.sin(a) * edge, -0.001) for a in angles] + [(0.0, 0.0, 0.003)]
    for ex, ey, en in shifts:
        colour = style_label[kind + ("_fill" if en > 0 else "_outline")]
        obj = text_object(body, font, size, hex_rgb(colour))
        dy = ey * math.cos(tilt) - en * math.sin(tilt)
        dz = ey * math.sin(tilt) + en * math.cos(tilt)
        obj.location = (pos[0] + ex, pos[1] + dy, pos[2] + dz)
        obj.rotation_euler = (tilt, 0.0, 0.0)


def local_top(zfield, spot, radius):
    x, y = int(spot[0]), int(spot[1])
    window = zfield[max(y - radius // 3, 0):y + radius // 3 + 1, max(x - radius, 0):x + radius + 1]
    return float(window.max()) if window.size else 0.0


def labels(meta, zfield, style, cfg):
    shape = zfield.shape
    for country in meta["countries"]:
        spot = cfg.get("country_at", {}).get(country["name"], (country["x"], country["y"]))
        if country["px"] < cfg.get("min_country_px", 5000) or country["name"] in cfg.get("hide", []):
            continue
        size = float(np.clip(0.001 * math.sqrt(country["px"]), 0.14, 0.36))
        wx, wy = to_world(spot[0], spot[1], shape)
        label(cfg.get("rename", {}).get(country["name"], country["name"]).upper(),
              (wx, wy, local_top(zfield, spot, 60) + 0.05), size, style["label"], "country")
    for city in meta["cities"]:
        if city["name"] in cfg["city_labels"]:
            dx, dy = cfg.get("city_offset", {}).get(city["name"], (0, -11))
            wx, wy = to_world(city["x"] + dx, city["y"] + dy, shape)
            z = local_top(zfield, (city["x"], city["y"] + 12), 30) + 0.03
            label(city["name"], (wx, wy, z), 0.15 if city["capital"] else 0.125, style["label"], "city")
    for sea in cfg.get("sea_labels", []):
        wx, wy = to_world(sea["at"][0], sea["at"][1], shape)
        label(sea["name"], (wx, wy, 0.02), 0.13, style["label"], "sea")
