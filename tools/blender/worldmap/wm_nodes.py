import bpy


class Graph:
    def __init__(self, material):
        material.use_nodes = True
        self.tree = material.node_tree
        self.tree.nodes.clear()

    def node(self, idname, **props):
        node = self.tree.nodes.new(idname)
        for key, value in props.items():
            setattr(node, key, value)
        return node

    def put(self, socket, value):
        if isinstance(value, bpy.types.NodeSocket):
            self.tree.links.new(value, socket)
        else:
            socket.default_value = value

    def out(self, material_shader):
        node = self.node("ShaderNodeOutputMaterial")
        self.tree.links.new(material_shader, node.inputs["Surface"])

    def math(self, op, a, b=None, clamp=False):
        node = self.node("ShaderNodeMath", operation=op, use_clamp=clamp)
        self.put(node.inputs[0], a)
        if b is not None:
            self.put(node.inputs[1], b)
        return node.outputs[0]

    def remap(self, value, lo, hi, to_lo=0.0, to_hi=1.0):
        node = self.node("ShaderNodeMapRange", interpolation_type="SMOOTHSTEP", clamp=True)
        for i, v in enumerate((value, lo, hi, to_lo, to_hi)):
            self.put(node.inputs[i], v)
        return node.outputs[0]

    def attr(self, name):
        return self.node("ShaderNodeAttribute", attribute_name=name, attribute_type="GEOMETRY").outputs["Fac"]

    def color_attr(self, name):
        return self.node("ShaderNodeVertexColor", layer_name=name).outputs["Color"]

    def position(self):
        return self.node("ShaderNodeNewGeometry").outputs["Position"]

    def normal(self):
        return self.node("ShaderNodeNewGeometry").outputs["Normal"]

    def split(self, vector):
        node = self.node("ShaderNodeSeparateXYZ")
        self.tree.links.new(vector, node.inputs[0])
        return node.outputs[0], node.outputs[1], node.outputs[2]

    def ramp(self, value, stops, lo, hi):
        node = self.node("ShaderNodeValToRGB")
        elements = node.color_ramp.elements
        while len(elements) < len(stops):
            elements.new(0.5)
        for element, (x, color) in zip(elements, stops):
            element.position = (x - lo) / (hi - lo)
            element.color = (*color, 1.0)
        self.put(node.inputs[0], self.remap(value, lo, hi))
        return node.outputs["Color"]

    def mix(self, fac, a, b):
        node = self.node("ShaderNodeMix", data_type="RGBA")
        self.put(node.inputs[0], fac)
        self.put(node.inputs[6], a)
        self.put(node.inputs[7], b)
        return node.outputs[2]

    def multiply_color(self, color, factor):
        node = self.node("ShaderNodeMix", data_type="RGBA", blend_type="MULTIPLY")
        self.put(node.inputs[0], 1.0)
        self.put(node.inputs[6], color)
        self.put(node.inputs[7], (factor, factor, factor, 1.0) if isinstance(factor, (int, float)) else factor)
        return node.outputs[2]

    def noise(self, vector, scale, detail=3.0, distortion=0.0):
        node = self.node("ShaderNodeTexNoise", noise_dimensions="3D")
        self.put(node.inputs["Vector"], vector)
        self.put(node.inputs["Scale"], scale)
        self.put(node.inputs["Detail"], detail)
        self.put(node.inputs["Distortion"], distortion)
        return node.outputs["Fac"]

    def lines(self, value, interval, half_width):
        frac = self.math("FRACT", self.math("ADD", self.math("DIVIDE", value, interval), 0.5))
        dist = self.math("MULTIPLY", self.math("ABSOLUTE", self.math("SUBTRACT", frac, 0.5)), interval)
        return self.remap(dist, half_width, self.math("MULTIPLY", half_width, 0.45), 0.0, 1.0)

    def principled(self, **inputs):
        node = self.node("ShaderNodeBsdfPrincipled")
        for key, value in inputs.items():
            self.put(node.inputs[key.replace("_", " ")], value)
        return node

    def add(self, a, b):
        node = self.node("ShaderNodeMix", data_type="RGBA", blend_type="ADD")
        self.put(node.inputs[0], 1.0)
        self.put(node.inputs[6], a)
        self.put(node.inputs[7], b)
        return node.outputs[2]

    def luma(self, color):
        node = self.node("ShaderNodeRGBToBW")
        self.tree.links.new(color, node.inputs[0])
        return node.outputs[0]

    def edge(self):
        node = self.node("ShaderNodeLayerWeight")
        node.inputs["Blend"].default_value = 0.35
        return node.outputs["Fresnel"]

    def bump(self, height, strength, distance):
        node = self.node("ShaderNodeBump")
        self.put(node.inputs["Strength"], strength)
        self.put(node.inputs["Distance"], distance)
        self.put(node.inputs["Height"], height)
        return node.outputs["Normal"]
