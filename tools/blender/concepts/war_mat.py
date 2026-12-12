import bpy

from cc_scene import srgb_to_linear


def fresh(name):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.node_tree.nodes.clear()
    return mat, mat.node_tree.nodes, mat.node_tree.links


def math_node(nodes, links, op, left, right):
    node = nodes.new("ShaderNodeMath")
    node.operation = op
    for slot, value in ((0, left), (1, right)):
        if isinstance(value, float):
            node.inputs[slot].default_value = value
        else:
            links.new(value, node.inputs[slot])
    return node.outputs[0]


def colour_mul(nodes, links, left, right):
    node = nodes.new("ShaderNodeVectorMath")
    node.operation = "MULTIPLY"
    links.new(left, node.inputs[0])
    links.new(right, node.inputs[1])
    return node.outputs[0]


def finish(nodes, links, colour, alpha, additive, gain=1.0):
    out = nodes.new("ShaderNodeOutputMaterial")
    emit = nodes.new("ShaderNodeEmission")
    clear = nodes.new("ShaderNodeBsdfTransparent")
    links.new(colour, emit.inputs["Color"])
    if additive:
        links.new(math_node(nodes, links, "MULTIPLY", alpha, gain), emit.inputs["Strength"])
        join = nodes.new("ShaderNodeAddShader")
        links.new(clear.outputs[0], join.inputs[0])
        links.new(emit.outputs[0], join.inputs[1])
    else:
        join = nodes.new("ShaderNodeMixShader")
        links.new(alpha, join.inputs[0])
        links.new(clear.outputs[0], join.inputs[1])
        links.new(emit.outputs[0], join.inputs[2])
    links.new(join.outputs[0], out.inputs["Surface"])


def sprite(name, image, additive, gain=1.0):
    mat, nodes, links = fresh(name)
    tex = nodes.new("ShaderNodeTexImage")
    tex.image = image
    tex.extension = "CLIP"
    info = nodes.new("ShaderNodeObjectInfo")
    colour = colour_mul(nodes, links, tex.outputs["Color"], info.outputs["Color"])
    alpha = math_node(nodes, links, "MULTIPLY", tex.outputs["Alpha"], info.outputs["Alpha"])
    finish(nodes, links, colour, alpha, additive, gain)
    return mat


def ribbon(name, additive, foam=0.0, gain=1.0):
    mat, nodes, links = fresh(name)
    attr = nodes.new("ShaderNodeVertexColor")
    attr.layer_name = "Col"
    info = nodes.new("ShaderNodeObjectInfo")
    colour = colour_mul(nodes, links, attr.outputs["Color"], info.outputs["Color"])
    alpha = math_node(nodes, links, "MULTIPLY", attr.outputs["Alpha"], info.outputs["Alpha"])
    if foam > 0:
        alpha = math_node(nodes, links, "MULTIPLY", alpha, foam_mask(nodes, links, foam))
    finish(nodes, links, colour, alpha, additive, gain)
    return mat


def foam_mask(nodes, links, scale):
    geo = nodes.new("ShaderNodeNewGeometry")
    noise = nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = scale
    noise.inputs["Detail"].default_value = 3.0
    links.new(geo.outputs["Position"], noise.inputs["Vector"])
    remap = nodes.new("ShaderNodeMapRange")
    remap.inputs["From Min"].default_value, remap.inputs["From Max"].default_value = 0.38, 0.62
    links.new(noise.outputs["Fac"], remap.inputs["Value"])
    return remap.outputs["Result"]


def outline(name, colour):
    mat, nodes, links = fresh(name)
    geo = nodes.new("ShaderNodeNewGeometry")
    emit = nodes.new("ShaderNodeEmission")
    emit.inputs["Color"].default_value = (*srgb_to_linear(colour), 1.0)
    clear = nodes.new("ShaderNodeBsdfTransparent")
    mix = nodes.new("ShaderNodeMixShader")
    out = nodes.new("ShaderNodeOutputMaterial")
    links.new(geo.outputs["Backfacing"], mix.inputs[0])
    links.new(emit.outputs[0], mix.inputs[1])
    links.new(clear.outputs[0], mix.inputs[2])
    links.new(mix.outputs[0], out.inputs["Surface"])
    return mat


def build_all(images):
    mats = {
        "smoke": sprite("m_smoke", images["puff"], False),
        "dust": sprite("m_dust", images["puff"], False),
        "flash": sprite("m_flash", images["flash"], True, 3.0),
        "fire": sprite("m_fire", images["fire"], True, 2.2),
        "glow": sprite("m_glow", images["glow"], True, 1.4),
        "splash": sprite("m_splash", images["splash"], False),
        "ring": sprite("m_ring", images["ring"], False),
        "shadow": sprite("m_shadow", images["shadow"], False),
        "wake": ribbon("m_wake", False, foam=70.0),
        "trail": ribbon("m_trail", False),
        "tracer": ribbon("m_tracer", True, gain=4.0),
        "band": ribbon("m_band", False),
    }
    return mats
