import numpy as np

import bpy
import wm_city
import wm_net
import wm_scene
from wm_field import Heightfield
from wm_geo import merge, ribbon
from wm_place import tree_parts
from wm_util import lin


class FlatProjection:
    def xy(self, x, y):
        return x, y


class WorldField(Heightfield):
    def __init__(self, path, exaggeration, sea_flatten):
        d = np.load(path)
        for name in ("x", "y", "elev", "coast", "forest", "farm", "grad", "urban"):
            setattr(self, name, d[name])
        self.extra = {name: d[name] for name in ("desert", "ice", "oval")}
        self.step = float(self.x[1] - self.x[0])
        self.exag, self.sea_flat = exaggeration, sea_flatten
        self.valley = self.elev


def frame_finish(pal, shot):
    def finish(g, body):
        d = g.attr("oval")
        paper = g.node("ShaderNodeEmission")
        paper.inputs["Color"].default_value = (*lin(pal["paper"]), 1.0)
        ink = g.principled(Base_Color=(*lin(pal["ink"]), 1.0), Roughness=1.0, Specular_IOR_Level=0.0)
        framed = g.node("ShaderNodeMixShader")
        g.put(framed.inputs[0], g.remap(d, shot["ink_km"] * 1.2, shot["ink_km"] * 0.4))
        g.tree.links.new(body, framed.inputs[1])
        g.tree.links.new(ink.outputs[0], framed.inputs[2])
        out = g.node("ShaderNodeMixShader")
        g.put(out.inputs[0], g.remap(d, 0.0, shot["ink_km"] * 0.4))
        g.tree.links.new(paper.outputs[0], out.inputs[1])
        g.tree.links.new(framed.outputs[0], out.inputs[2])
        return out.outputs[0]
    return finish


def dashes(pts, dash, gap):
    seg = np.hypot(*np.diff(pts, axis=0).T)
    along = np.concatenate([[0], np.cumsum(seg)])
    on = (along % (dash + gap)) < dash
    cuts = np.where(np.diff(on.astype(int)) != 0)[0] + 1
    return [r for r, flag in zip(np.split(pts, cuts), np.split(on, cuts)) if flag[0] and len(r) > 1]


def line_parts(hf, lines, width, step, lift, kind, dash=None):
    out = []
    flat = FlatProjection()
    for pts in lines:
        for run in wm_net.land_runs(hf, flat, [tuple(p) for p in pts], step, lift):
            for piece in ([run] if dash is None else dashes(run, *dash)):
                out.append(ribbon(piece, width, (0, 0, 0), kind))
    return out


def vector_parts(hf, vec, view):
    step, lift = view["ribbon_step"], view["lift_km"]
    parts = line_parts(hf, vec["provinces"], view["province_km"], step, lift, 5.0)
    parts += line_parts(hf, vec["borders"], view["border_km"], step, lift * 1.5, 4.0)
    parts += line_parts(hf, vec["dependent_borders"], view["border_km"], step, lift * 1.5, 4.0, (view["border_km"] * 3, view["border_km"] * 2.5))
    return parts


def prop_parts(hf, rng, pc, shot):
    world = {"kinds": {0, 1, 2}, "core_height": 1.0}
    keep = lambda x, y: np.zeros(np.shape(x), bool)
    return tree_parts(hf, rng, pc, shot, keep) + wm_city.building_parts(hf, rng, pc, shot, world)


def region_props(hf, pc, shot, seed):
    parts = prop_parts(hf, np.random.default_rng(seed), pc, shot)
    return merge(parts) if parts else None


def vector_props(hf, vec, view, props):
    parts = vector_parts(hf, vec, view)
    if props is not None:
        parts.append(props)
    return merge(parts) if parts else None


def label_material(code):
    material = bpy.data.materials.new("label")
    material.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*lin(code), 1.0)
    return material


def top_height(hf, x, y, size):
    near = np.linspace(-size * 2, size * 2, 5)
    xs = np.clip(x + near, hf.x[0], hf.x[-1])
    ys = np.clip(y + near, hf.y[0], hf.y[-1])
    return float(max(hf.z_at(a, b) for a in xs for b in ys))


def put_label(hf, text, x, y, size, lift, ink, halo, spacing):
    z = max(top_height(hf, x, y, size), 0.0) + lift
    back = wm_scene.add_text(text, (x, y, z - size * 0.13), size, halo)
    back.data.bevel_depth = size * 0.07
    back.data.bevel_resolution = 2
    back.data.space_character = spacing
    front = wm_scene.add_text(text, (x, y, z), size, ink)
    front.data.space_character = spacing


def add_labels(hf, vec, view, cfg):
    ink, halo = label_material(cfg["palette"]["ink"]), label_material(cfg["palette"]["paper"])
    for item in vec["labels"]:
        put_label(hf, item["text"], item["x"], item["y"], item["size"], view["label_lift_km"], ink, halo, view["label_spacing"])
    for item in vec["cities"][:view["city_labels"]]:
        put_label(hf, item["name"], item["x"], item["y"] + view["city_label_km"] * 0.9, view["city_label_km"], view["label_lift_km"], ink, halo, 1.0)
