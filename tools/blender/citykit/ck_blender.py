import os
import sys

import bpy
import numpy as np

def script_args():
    argv = sys.argv
    return argv[argv.index("--") + 1:] if "--" in argv else []


def mesh_object(name, part):
    mesh = bpy.data.meshes.new(name)
    mesh.vertices.add(len(part.v))
    mesh.vertices.foreach_set("co", np.asarray(part.v, np.float32).ravel())
    mesh.loops.add(part.tris * 3)
    mesh.loops.foreach_set("vertex_index", np.asarray(part.t, np.int32).ravel())
    mesh.polygons.add(part.tris)
    mesh.polygons.foreach_set("loop_start", np.arange(part.tris, dtype=np.int32) * 3)
    loops = np.asarray(part.t, np.int64).ravel()
    uv = np.stack([part.mat[loops] / 16.0 + 1.0 / 32.0, part.kind[loops]], -1).astype(np.float32)
    mesh.uv_layers.new(name="mat_rank").data.foreach_set("uv", uv.ravel())
    mesh.update()
    mesh.validate()
    attr = mesh.color_attributes.new("col", "FLOAT_COLOR", "POINT")
    rgba = np.hstack([part.col, part.kind[:, None]]).astype(np.float32)
    attr.data.foreach_set("color", rgba.ravel())
    mesh.color_attributes.active_color = attr
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    return obj


def vertex_material():
    mat = bpy.data.materials.new("citykit_vertex")
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    node = nodes.new("ShaderNodeVertexColor")
    node.layer_name = "col"
    bsdf = nodes["Principled BSDF"]
    mat.node_tree.links.new(node.outputs["Color"], bsdf.inputs["Base Color"])
    bsdf.inputs["Roughness"].default_value = 0.85
    return mat


def export_fbx(objs, path):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, colors_type="SRGB", axis_forward="-Z", axis_up="Y",
                             apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True, mesh_smooth_type="FACE",
                             use_mesh_modifiers=False, add_leaf_bones=False, bake_anim=False)
