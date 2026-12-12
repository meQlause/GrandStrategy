import bpy

from uk_bake import math_node, new_material, node, noise
from uk_geo import MATERIALS


def lin(hex_colour):
    value = hex_colour.lstrip("#")
    rgb = [int(value[i:i + 2], 16) / 255.0 for i in (0, 2, 4)]
    return tuple(c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in rgb) + (1.0,)


def image(nodes, path, closest=False):
    tex = node(nodes, "ShaderNodeTexImage")
    tex.image = bpy.data.images.load(str(path), check_existing=True)
    tex.image.colorspace_settings.name = "Non-Color"
    tex.image.alpha_mode = "CHANNEL_PACKED"
    tex.interpolation = "Closest" if closest else "Linear"
    return tex


def ramp(nodes, links, fac, values):
    item = node(nodes, "ShaderNodeValToRGB")
    elems = item.color_ramp.elements
    item.color_ramp.interpolation = "CONSTANT"
    while len(elems) < len(values):
        elems.new(0.5)
    for index, value in enumerate(values):
        elems[index].position = index / 8.0
        elems[index].color = value if isinstance(value, tuple) else (value, value, value, 1.0)
    links.new(fac, item.inputs["Fac"])
    return item.outputs["Color"]


def mix(nodes, links, fac, a, b, blend="MIX"):
    item = node(nodes, "ShaderNodeMix", data_type="RGBA", blend_type=blend, clamp_result=True)
    for slot, value in ((0, fac), (6, a), (7, b)):
        if isinstance(value, (int, float)):
            item.inputs[slot].default_value = value if slot == 0 else (value, value, value, 1.0)
        elif isinstance(value, tuple):
            item.inputs[slot].default_value = value
        else:
            links.new(value, item.inputs[slot])
    return item.outputs[2]


def preview(name, paths, style, era_key, team_hex, wear_key, rim=True):
    era, wear = style["eras"][era_key], style["wear_levels"][wear_key]
    mat = new_material(name)
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    nodes.clear()
    out, bsdf = node(nodes, "ShaderNodeOutputMaterial"), node(nodes, "ShaderNodeBsdfPrincipled")
    matid = image(nodes, paths["matid"], closest=True).outputs["Color"]
    mask_tex = image(nodes, paths["mask"])
    sep = node(nodes, "ShaderNodeSeparateColor")
    links.new(mask_tex.outputs["Color"], sep.inputs[0])
    prim, paint, edge, dirt = sep.outputs[0], sep.outputs[1], sep.outputs[2], mask_tex.outputs["Alpha"]
    base = ramp(nodes, links, matid, [lin(era[m]) for m in MATERIALS])
    blotch = noise(nodes, links, 0.6, 6.0, 0.62)
    shade = math_node(nodes, links, "ADD", math_node(nodes, links, "MULTIPLY", blotch, era["macro_var"] * 2), 1.0 - era["macro_var"])
    colour = mix(nodes, links, 1.0, base, shade, "MULTIPLY")
    team = lin(team_hex)
    tint = math_node(nodes, links, "MULTIPLY", paint, style["mask_slots"]["team_tint"]["strength"])
    colour = mix(nodes, links, tint, colour, team)
    colour = mix(nodes, links, math_node(nodes, links, "MULTIPLY", prim, style["mask_slots"]["team_primary"]["strength"]), colour, team)
    chip = node(nodes, "ShaderNodeMapRange")
    links.new(edge, chip.inputs["Value"])
    chip.inputs["From Min"].default_value = (1.0 - wear["wear"]) * 0.7
    chip.inputs["From Max"].default_value = (1.0 - wear["wear"]) * 0.7 + 0.15
    chip = chip.outputs["Result"]
    lift = math_node(nodes, links, "MULTIPLY", edge, style["edge_highlight"], True)
    colour = mix(nodes, links, lift, colour, lin(era["steel_bare"]))
    colour = mix(nodes, links, chip, colour, lin(era["steel_bare"]))
    grime = math_node(nodes, links, "MULTIPLY", dirt, wear["dirt"] * 0.85, True)
    colour = mix(nodes, links, grime, colour, lin(style["dust"]))
    ao = image(nodes, paths["ao"]).outputs["Color"]
    colour = mix(nodes, links, style["ao_strength"], colour, ao, "MULTIPLY")
    links.new(colour, bsdf.inputs["Base Color"])
    rough = ramp(nodes, links, matid, [era["roughness"][m] for m in MATERIALS])
    rough = mix(nodes, links, grime, mix(nodes, links, chip, rough, 0.4), 0.95)
    links.new(rough, bsdf.inputs["Roughness"])
    metal = ramp(nodes, links, matid, [era["metallic"][m] for m in MATERIALS])
    links.new(mix(nodes, links, chip, metal, 0.8), bsdf.inputs["Metallic"])
    emit = ramp(nodes, links, matid, [era["emit"].get(m, 0.0) for m in MATERIALS])
    links.new(base, bsdf.inputs["Emission Color"])
    links.new(emit, bsdf.inputs["Emission Strength"])
    nmap = node(nodes, "ShaderNodeNormalMap")
    links.new(image(nodes, paths["normal"]).outputs["Color"], nmap.inputs["Color"])
    links.new(nmap.outputs[0], bsdf.inputs["Normal"])
    shader = bsdf.outputs[0]
    if rim:
        shader = rim_shader(nodes, links, shader, style["rim"])
    links.new(shader, out.inputs["Surface"])
    return mat


def rim_shader(nodes, links, shader, cfg):
    weight = node(nodes, "ShaderNodeLayerWeight")
    weight.inputs["Blend"].default_value = 0.5
    power = math_node(nodes, links, "POWER", weight.outputs["Facing"], cfg["power"])
    glow = node(nodes, "ShaderNodeEmission")
    glow.inputs["Color"].default_value = lin(cfg["colour"])
    links.new(math_node(nodes, links, "MULTIPLY", power, cfg["strength"]), glow.inputs["Strength"])
    add = node(nodes, "ShaderNodeAddShader")
    links.new(shader, add.inputs[0])
    links.new(glow.outputs[0], add.inputs[1])
    return add.outputs[0]
