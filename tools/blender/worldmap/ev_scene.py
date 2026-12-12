import copy
import ctypes
import math
import os

import bpy
import numpy as np

import ev_lights
import ev_mesh
import ev_paint
import ev_util
import wm_city
import wm_lod
import wm_scene
import wm_state
import wm_world
from world_proj import EqualEarth
from ev_util import lerp
from wm_field import Heightfield
from wm_geo import merge
from wm_place import build_props
from wm_util import Projection, lin, load_json, palette


def peak_ram_mb():
    class Counters(ctypes.Structure):
        _fields_ = [("cb", ctypes.c_ulong), ("PageFaultCount", ctypes.c_ulong)] + [(n, ctypes.c_size_t) for n in (
            "PeakWorkingSetSize", "WorkingSetSize", "QuotaPeakPagedPoolUsage", "QuotaPagedPoolUsage",
            "QuotaPeakNonPagedPoolUsage", "QuotaNonPagedPoolUsage", "PagefileUsage", "PeakPagefileUsage")]
    info = Counters()
    info.cb = ctypes.sizeof(info)
    ctypes.windll.psapi.GetProcessMemoryInfo(ctypes.c_void_p(ctypes.windll.kernel32.GetCurrentProcess()), ctypes.byref(info), info.cb)
    return info.PeakWorkingSetSize / 1048576


def event_config(cfg, ev):
    cfg = copy.deepcopy(cfg)
    night = cfg["events"]["night"] if ev.get("night") else {"palette": {}, "look": {}, "dim": 1.0}
    cfg["palette"].update(night["palette"])
    cfg["prop_colors"] = {k: dim(v, night["dim"]) for k, v in cfg["prop_colors"].items()} if ev.get("night") else cfg["prop_colors"]
    cfg["zoom"]["label_color"] = night.get("label", cfg["zoom"]["label_color"])
    if "world_view" in ev:
        world = load_json(os.path.join(os.path.dirname(os.path.abspath(__file__)), ev.get("world_config", "world.json")))
        extra = {k: (dim(v, night["dim"]) if ev.get("night") else v) for k, v in world["palette_extra"].items()}
        cfg["palette"]["extra"] = extra
        if not ev.get("night"):
            cfg["look"]["world"] = copy.deepcopy(world["look_override"]["world"])
    cfg["palette"].update(ev.get("palette", {}))
    cfg["look"] = _merge(_merge(cfg["look"], night["look"]), ev.get("look", {}))
    return cfg


def dim(code, k):
    r, g, b = (int(code.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
    return "#%02X%02X%02X" % (int(r * k * 0.85), int(g * k * 0.95), int(b * k * 1.1))


def _merge(base, extra):
    out = copy.deepcopy(base)
    for key, value in extra.items():
        out[key] = _merge(out[key], value) if isinstance(value, dict) and isinstance(out.get(key), dict) else value
    return out


def world_shot(base, world, view):
    shot = copy.deepcopy(base["shots"]["wide"])
    shot.update({k: view[k] for k in ("exaggeration", "ink_km", "contour_minor", "contour_index", "coast_lines_km", "hatch_km", "hatch_hw", "stipple_scale", "stipple_band_km")})
    shot["camera"], shot["render"] = view["camera"], view["render"]
    return shot


def downsample_field(hf, stride):
    if stride <= 1:
        return
    hf.x, hf.y = hf.x[::stride], hf.y[::stride]
    for attr in ("elev", "coast", "forest", "farm", "grad", "urban", "valley"):
        setattr(hf, attr, getattr(hf, attr)[::stride, ::stride])
    hf.extra = {k: v[::stride, ::stride] for k, v in hf.extra.items()}
    hf.step = float(hf.x[1] - hf.x[0])


def build_world_terrain(cfg, ev):
    base_dir = os.path.dirname(os.path.abspath(__file__))
    world = load_json(os.path.join(base_dir, ev.get("world_config", "world.json")))
    view_name = ev["world_view"]
    view = world["views"][view_name]
    bundle = ev.get("world_bundle") or os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(base_dir))), "art", "worldmap_world", "work")
    proj = EqualEarth(view["lon0"])
    shot = world_shot(cfg, world, view)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    hf = wm_world.WorldField(os.path.join(bundle, f"{view_name}_fields.npz"), ev.get("world_exaggeration", view["exaggeration"]), world["sea_flatten"])
    downsample_field(hf, ev.get("world_stride", 2))
    vec = load_json(os.path.join(bundle, f"{view_name}_vec.json"))
    step, lift = view["ribbon_step"], view["lift_km"]
    b_km = ev.get("world_border_km", view["border_km"])
    parts = wm_world.line_parts(hf, vec["borders"], b_km, step, lift * 1.5, 4.0)
    parts += wm_world.line_parts(hf, vec["dependent_borders"], b_km, step, lift * 1.5, 4.0, (b_km * 3, b_km * 2.5))
    props = merge(parts) if parts else None
    wm = wm_scene.WorldMap(cfg, shot, hf, props, proj, wm_world.frame_finish(cfg["palette"], shot))
    return wm, hf, proj, shot, vec


def build_terrain(cfg, ev, dem):
    shot = wm_lod.level_shot(cfg, ev["level"])
    shot.update(copy.deepcopy(ev.get("terrain", {})))
    shot["draw"].update(ev.get("draw", {}))
    proj = Projection(cfg["origin"]["lon"], cfg["origin"]["lat"])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    world = wm_state.resolve(cfg, ev.get("state", cfg["zoom"]["state"]))
    hf = Heightfield(cfg, dem, proj, shot)
    wm_city.apply_state(hf, cfg, proj, shot, world)
    props = build_props(hf, palette(cfg["prop_colors"]), shot, proj, cfg, world)
    return wm_scene.WorldMap(cfg, shot, hf, props, proj), hf, proj, shot


def add_labels(cfg, hf, proj, km):
    if not km:
        return
    mat = bpy.data.materials.new("label_ink")
    mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*lin(cfg["zoom"]["label_color"]), 1.0)
    for text, x, y, size in wm_lod.label_specs(cfg, proj, km):
        if hf.inside(x, y, size):
            wm_scene.add_text(text, (x, y, float(hf.z_at(x, y)) + km * 0.3), size, mat)


def emission_material(name, color_node, gain):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    tree = mat.node_tree
    tree.nodes.clear()
    emit, clear, mix, out = (tree.nodes.new(k) for k in ("ShaderNodeEmission", "ShaderNodeBsdfTransparent", "ShaderNodeMixShader", "ShaderNodeOutputMaterial"))
    emit.inputs["Strength"].default_value = gain
    mat.surface_render_method = "DITHERED"
    src_c, src_a = color_node(tree)
    tree.links.new(src_c, emit.inputs["Color"])
    tree.links.new(src_a, mix.inputs[0])
    tree.links.new(clear.outputs[0], mix.inputs[1])
    tree.links.new(emit.outputs[0], mix.inputs[2])
    tree.links.new(mix.outputs[0], out.inputs["Surface"])
    return mat


def skin_nodes(image, hf):
    def build(tree):
        geo, mapping, tex = tree.nodes.new("ShaderNodeNewGeometry"), tree.nodes.new("ShaderNodeMapping"), tree.nodes.new("ShaderNodeTexImage")
        tex.image, tex.interpolation, tex.extension = image, "Linear", "CLIP"
        w, h = hf.x[-1] - hf.x[0], hf.y[-1] - hf.y[0]
        mapping.inputs["Scale"].default_value = (1 / w, 1 / h, 1)
        mapping.inputs["Location"].default_value = (-hf.x[0] / w, -hf.y[0] / h, 0)
        tree.links.new(geo.outputs["Position"], mapping.inputs["Vector"])
        tree.links.new(mapping.outputs["Vector"], tex.inputs["Vector"])
        return tex.outputs["Color"], tex.outputs["Alpha"]
    return build


def vertex_nodes(ink):
    def build(tree):
        col = tree.nodes.new("ShaderNodeVertexColor")
        col.layer_name = "col"
        if not ink:
            return col.outputs["Color"], col.outputs["Alpha"]
        geo, mul = tree.nodes.new("ShaderNodeNewGeometry"), tree.nodes.new("ShaderNodeMath")
        mul.operation = "MULTIPLY"
        tree.links.new(geo.outputs["Backfacing"], mul.inputs[0])
        tree.links.new(col.outputs["Alpha"], mul.inputs[1])
        return col.outputs["Color"], mul.outputs[0]
    return build


def skin_object(hf, material, lift):
    ny, nx = hf.elev.shape
    gx, gy = np.meshgrid(hf.x, hf.y)
    verts = np.stack([gx, gy, hf.z(hf.elev) + lift], -1).reshape(-1, 3)
    idx = np.arange(ny * nx).reshape(ny, nx)
    a, b, c, d = idx[:-1, :-1].ravel(), idx[:-1, 1:].ravel(), idx[1:, 1:].ravel(), idx[1:, :-1].ravel()
    tris = np.concatenate([np.stack([a, b, c], -1), np.stack([a, c, d], -1)])
    obj = wm_scene.new_mesh_object("skin", verts, tris, np.ones(len(tris), bool))
    obj.data.materials.append(material)
    return obj


def fill_mesh(obj, verts, tris, cols):
    mesh = bpy.data.meshes.new("ov")
    n, m = len(verts), len(tris)
    if m:
        mesh.vertices.add(n)
        mesh.vertices.foreach_set("co", np.asarray(verts, np.float32).ravel())
        mesh.loops.add(m * 3)
        mesh.loops.foreach_set("vertex_index", np.asarray(tris, np.int32).ravel())
        mesh.polygons.add(m)
        mesh.polygons.foreach_set("loop_start", np.arange(m, dtype=np.int32) * 3)
        mesh.polygons.foreach_set("use_smooth", np.zeros(m, bool))
        mesh.update()
        attr = mesh.attributes.new("col", "FLOAT_COLOR", "POINT")
        attr.data.foreach_set("color", np.asarray(cols, np.float32).ravel())
    old = obj.data
    mats = list(old.materials)
    obj.data = mesh
    for mat in mats:
        mesh.materials.append(mat)
    bpy.data.meshes.remove(old)


class Stage:
    def __init__(self, cfg, ev, dem):
        self.base_cfg = cfg
        self.cfg = event_config(cfg, ev)
        self.ev = ev
        if "world_view" in ev:
            self.wm, self.hf, self.proj, self.shot, vec = build_world_terrain(self.cfg, ev)
            self.world = {"networks": [], "harbours": []}
            self.cities = {c["name"]: (c["x"], c["y"]) for c in vec["cities"]}
        else:
            self.wm, self.hf, self.proj, self.shot = build_terrain(self.cfg, ev, dem)
            self.world = wm_state.resolve(self.cfg, ev.get("state", self.cfg["zoom"]["state"]))
            add_labels(self.cfg, self.hf, self.proj, ev.get("label_km", self.cfg["zoom"]["levels"][ev["level"]]["label_km"]))
            self.cities = {c["name"]: self.proj.xy(c["lon"], c["lat"]) for c in self.cfg["cities"]}
        night = self.cfg["events"]["night"]["colors"] if ev.get("night") else {}
        self.colors = {k: lin(v) for k, v in {**self.cfg["events"]["palette"], **night, **ev.get("colors", {})}.items()}
        self.build_overlay()
        self.land = self.hf.sample(self.hf.elev, self.canvas.X, self.canvas.Y) > 0
        self.solids = ev_mesh.Solids(self.colors["ink"])
        self.lights = ev_lights.Lights(self) if "lights" in ev else None

    def build_overlay(self):
        hf, ov = self.hf, self.cfg["events"]
        self.canvas = ev_paint.Canvas(hf.x[0], hf.y[0], hf.x[-1] - hf.x[0], hf.y[-1] - hf.y[0], self.ev.get("px_km", ov["px_km"]))
        self.image = bpy.data.images.new("paint", self.canvas.w, self.canvas.h, alpha=True, float_buffer=True)
        self.image.colorspace_settings.name = "Non-Color"
        self.image.alpha_mode = "STRAIGHT"
        gain = self.ev.get("emission_gain", ov["emission_gain"])
        lift = self.ev.get("skin_lift", ov["skin_lift"])
        self.skin = skin_object(hf, emission_material("skin", skin_nodes(self.image, hf), gain), lift)
        self.solid_obj, self.ink_obj = (self.mesh_object(name, ink, gain) for name, ink in (("solid", False), ("inkhull", True)))

    def mesh_object(self, name, ink, gain):
        obj = bpy.data.objects.new(name, bpy.data.meshes.new(name))
        obj.data.materials.append(emission_material(name, vertex_nodes(ink), gain))
        bpy.context.scene.collection.objects.link(obj)
        return obj

    def color(self, name):
        return self.colors[name]

    def urban_at(self, x, y):
        return float(self.hf.sample(self.hf.urban, x, y))

    def point(self, lon_lat):
        return self.proj.xy(*lon_lat)

    def ground(self, x, y):
        return float(self.hf.z_at(x, y)) + self.ev.get("skin_lift", self.cfg["events"]["skin_lift"])

    def camera_at(self, t):
        cam = self.ev["camera"]
        f = ev_util.smooth(t / self.ev["duration"])
        a, b = cam["from"], cam.get("to", cam["from"])
        out = {k: lerp(a[k], b[k], f) for k in ("lon", "lat", "width_km")}
        out["tilt"] = lerp(a.get("tilt", wm_lod.tilt_for(self.cfg, a["width_km"])), b.get("tilt", wm_lod.tilt_for(self.cfg, b["width_km"])), f)
        out.update(focal=self.cfg["zoom"]["focal"], fstop=0)
        return out

    def update(self, module, t):
        self.canvas.clear()
        self.solids = ev_mesh.Solids(self.colors["ink"])
        module.draw(self, t)
        self.image.pixels.foreach_set(self.canvas.pixels())
        self.image.update()
        for obj, batch in ((self.solid_obj, self.solids.main), (self.ink_obj, self.solids.ink)):
            fill_mesh(obj, *batch.arrays())
        wm_scene.place_camera(self.wm.camera, self.camera_at(t), self.proj)
        if hasattr(module, "look"):
            module.look(self, t)


def configure_render(scene, ev, scale):
    r = ev["render"]
    wm_scene.setup_eevee(scene, int(r["width"] * scale), int(r["height"] * scale), r["samples"])
    scene.render.fps = r["fps"]
    scene.frame_start, scene.frame_end = 1, int(round(ev["duration"] * r["fps"]))


def contact_sheet(paths, out):
    tiles = []
    for p in paths:
        img = bpy.data.images.load(p)
        w, h = img.size
        px = np.empty(w * h * 4, np.float32)
        img.pixels.foreach_get(px)
        px = px.reshape(h, w, 4)
        tiles.append(px.reshape(h // 2, 2, w // 2, 2, 4).mean(axis=(1, 3)))
        bpy.data.images.remove(img)
    rows = [np.concatenate(tiles[i:i + 2], axis=1) for i in range(0, len(tiles), 2)]
    sheet = np.concatenate(rows[::-1], axis=0)
    out_img = bpy.data.images.new("sheet", sheet.shape[1], sheet.shape[0], alpha=False)
    out_img.pixels.foreach_set(sheet.ravel())
    out_img.filepath_raw, out_img.file_format = out, "PNG"
    out_img.save()
