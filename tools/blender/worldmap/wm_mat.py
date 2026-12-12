import bpy

from wm_nodes import Graph
from wm_util import lin


def stops(table):
    return [(x, lin(code)) for x, code in table]


def rgba(code):
    return (*lin(code), 1.0)


def contour_width(g, a, shot, interval, factor=1.0):
    return g.math("MINIMUM", g.math("MULTIPLY", a["grad"], shot["ink_km"] * factor), interval * 0.025)


def terrain_inputs(g):
    return {name: g.attr(name) for name in ("elev", "coast", "forest", "farm", "grad", "urban")}


def edge_ink(g, a, shot, factor):
    return g.remap(g.math("ABSOLUTE", a["coast"]), shot["ink_km"] * factor, shot["ink_km"] * 0.5)


def contours(g, a, shot):
    inland = g.remap(a["elev"], 6.0, 40.0)
    minor = g.math("MULTIPLY", g.lines(a["elev"], shot["contour_minor"], contour_width(g, a, shot, shot["contour_minor"])), inland)
    index = g.math("MULTIPLY", g.lines(a["elev"], shot["contour_index"], contour_width(g, a, shot, shot["contour_index"], 1.6)), inland)
    return minor, index


def ink_land(g, a, pal, shot):
    pos = g.position()
    ink = rgba(pal["ink"])
    base = g.ramp(a["elev"], stops(pal["land"]), 0.0, 3200.0)
    base = g.mix(g.math("MULTIPLY", a["forest"], 0.55), base, rgba(pal["forest"]))
    base = g.mix(g.math("MULTIPLY", a["farm"], 0.5), base, rgba(pal["field"]))
    base = g.mix(g.math("MULTIPLY", g.remap(a["urban"], 0.06, 0.3), 0.9), base, rgba(pal["urban"]))
    for name, code in pal.get("extra", {}).items():
        base = g.mix(g.remap(g.attr(name), 0.15, 0.7), base, rgba(code))
    minor, index = contours(g, a, shot)
    base = g.mix(g.math("MAXIMUM", g.math("MULTIPLY", minor, 0.5), g.math("MULTIPLY", index, 0.9)), base, ink)
    base = g.mix(g.math("MULTIPLY", edge_ink(g, a, shot, 1.3), 0.95), base, ink)
    grain = g.remap(g.noise(pos, 6.0 / max(shot["ink_km"], 0.05), 2.0), 0.2, 0.8, 0.96, 1.03)
    return g.principled(Base_Color=g.multiply_color(base, grain), Roughness=1.0, Specular_IOR_Level=0.0)


def stipple(g, shot, weight):
    node = g.node("ShaderNodeTexVoronoi")
    g.put(node.inputs["Vector"], g.position())
    g.put(node.inputs["Scale"], shot["stipple_scale"])
    return g.math("MULTIPLY", g.remap(node.outputs["Distance"], 0.2, 0.1), weight)


def ink_sea(g, a, pal, shot):
    _, py, _ = g.split(g.position())
    depth = g.math("MULTIPLY", a["elev"], -1.0)
    base = g.ramp(depth, stops(pal["sea"]), 0.0, 6500.0)
    blue = rgba(pal["ink_blue"])
    near = g.remap(a["coast"], shot["coast_lines_km"] * 7, 0.0)
    rings = g.lines(a["coast"], shot["coast_lines_km"], shot["ink_km"] * 0.6)
    base = g.mix(g.math("MULTIPLY", g.math("MULTIPLY", rings, near), 0.65), base, blue)
    depth_weight = g.math("ADD", 0.35, g.math("MULTIPLY", g.remap(depth, 50.0, 2500.0), 0.4))
    base = g.mix(g.math("MULTIPLY", g.lines(py, shot["hatch_km"], shot["hatch_hw"]), depth_weight), base, blue)
    base = g.mix(g.math("MULTIPLY", stipple(g, shot, g.remap(a["coast"], shot["stipple_band_km"], 0.0)), 0.55), base, blue)
    base = g.mix(g.math("MULTIPLY", edge_ink(g, a, shot, 1.3), 0.95), base, rgba(pal["ink"]))
    return g.principled(Base_Color=base, Roughness=1.0, Specular_IOR_Level=0.0)


def kind_mask(g, kind, code):
    return g.remap(g.math("ABSOLUTE", g.math("SUBTRACT", kind, code)), 0.5, 0.2)


def ink_props(g, col, kind, pal):
    sepia = g.multiply_color(rgba(pal["tint"]), g.math("MULTIPLY", g.luma(col), 1.25))
    base = g.mix(0.12, col, sepia)
    base = g.mix(g.math("MULTIPLY", kind_mask(g, kind, 3.0), 0.92), base, rgba(pal["paper"]))
    base = g.mix(kind_mask(g, kind, 4.0), base, rgba(pal["ink"]))
    base = g.mix(kind_mask(g, kind, 5.0), base, rgba(pal["ink_blue"]))
    flat = g.math("MAXIMUM", kind_mask(g, kind, 4.0), kind_mask(g, kind, 5.0))
    outline = g.math("MULTIPLY", g.remap(g.edge(), 0.6, 0.95), g.math("SUBTRACT", 1.0, flat))
    base = g.mix(g.math("MULTIPLY", outline, 0.85), base, rgba(pal["outline"]))
    return g.principled(Base_Color=base, Roughness=1.0, Specular_IOR_Level=0.0)


def terrain_material(pal, shot, finish=None):
    material = bpy.data.materials.new("terrain")
    g = Graph(material)
    a = terrain_inputs(g)
    mix = g.node("ShaderNodeMixShader")
    g.put(mix.inputs[0], g.remap(a["elev"], 1.0, -1.0))
    g.tree.links.new(ink_land(g, a, pal, shot).outputs[0], mix.inputs[1])
    g.tree.links.new(ink_sea(g, a, pal, shot).outputs[0], mix.inputs[2])
    g.out(finish(g, mix.outputs[0]) if finish else mix.outputs[0])
    return material


def prop_material(pal):
    material = bpy.data.materials.new("props")
    g = Graph(material)
    g.out(ink_props(g, g.color_attr("col"), g.attr("kind"), pal).outputs[0])
    return material
