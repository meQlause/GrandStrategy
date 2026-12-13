import bpy
import numpy as np

import uk_bake
import uk_batch_mesh


def layout(sizes, gap):
    first, second, third = sizes
    total = first + second + gap
    return total, [(0, 0, first), (first + gap, 0, second), (first + gap, second + gap, third)]


def tile_mesh(original, bounds, width, shift):
    obj = original.copy()
    obj.data = original.data.copy()
    obj.hide_render = False
    bpy.context.collection.objects.link(obj)
    obj.location.x += shift
    layer = obj.data.uv_layers.active.data
    values = np.empty(len(layer) * 2, dtype=np.float32)
    layer.foreach_get("uv", values)
    values *= bounds[2] / width
    values[0::2] += bounds[0] / width
    values[1::2] += bounds[1] / width
    layer.foreach_set("uv", values)
    return obj


def combine(meshes, tiles, width, dest):
    pieces = []
    separation = 3 * max(meshes["lod0"].dimensions) + 20
    for index, bounds in enumerate(tiles):
        key = "lod" + str(index)
        obj = meshes[key]
        uk_bake.unwrap(obj)
        uk_batch_mesh.export(obj, dest["pivots"][key], dest["folder"] / f"{dest['name']}_{key}.fbx")
        pieces.append(tile_mesh(obj, bounds, width, index * separation))
        obj.hide_render = True
    bpy.ops.object.select_all(action="DESELECT")
    for part in pieces:
        part.select_set(True)
    bpy.context.view_layer.objects.active = pieces[0]
    bpy.ops.object.join()
    return pieces[0]


def bake_maps(target, width, config):
    source = target.copy()
    source.data = target.data.copy()
    bpy.context.collection.objects.link(source)
    mat, emit, sockets = uk_bake.source_material(config)
    source.data.materials.append(mat)
    tree = mat.node_tree
    packed = tree.nodes.new("ShaderNodeCombineColor")
    for index, kind in enumerate(("matid", "dirt", "ao")):
        tree.links.new(sockets[kind], packed.inputs[index])
    surface = tree.nodes["Material Output"].inputs["Surface"]
    result = {}
    for kind, samples in (("normal", 4), ("mask", 24), ("packed", config["ao_samples"])):
        image = uk_bake.new_image("atlas_" + kind, width)
        if kind == "normal":
            tree.links.new(sockets[kind], surface)
        else:
            tree.links.new(emit.outputs[0], surface)
            tree.links.new(sockets[kind] if kind == "mask" else packed.outputs[0], emit.inputs["Color"])
        uk_bake.bake(source, target, "NORMAL" if kind == "normal" else "EMIT", image, config, samples)
        result[kind] = uk_bake.pixels(image)
    bpy.data.objects.remove(source, do_unlink=True)
    bpy.data.objects.remove(target, do_unlink=True)
    return result


def save_tile(images, bounds, folder, prefix):
    left, bottom, size = bounds
    region = np.s_[bottom : bottom + size, left : left + size]
    mask = images["mask"][region].copy()
    packed = images["packed"][region]
    mask[..., 3] = packed[..., 1]
    paths = {}
    for name in ("normal", "mask", "ao", "matid"):
        array = images["normal"][region] if name == "normal" else mask
        if name in ("ao", "matid"):
            array = np.ones_like(mask)
            channel = 2 if name == "ao" else 0
            array[..., :3] = packed[..., channel, None]
        tex = uk_bake.new_image(prefix + "_" + name, size, alpha=name == "mask")
        tex.pixels.foreach_set(array.ravel())
        if name == "mask":
            tex.alpha_mode = "CHANNEL_PACKED"
        paths[name] = folder / f"{prefix}_{name}.png"
        uk_bake.save(tex, paths[name])
    return paths


def bake(meshes, sizes, config, dest):
    width, tiles = layout(sizes, 3 * config["margin_px"])
    meshes["src"].hide_render = True
    target = combine(meshes, tiles, width, dest)
    images = bake_maps(target, width, config)
    return {
        f"lod{index}": save_tile(images, bounds, dest["folder"], f"{dest['name']}_lod{index}")
        for index, bounds in enumerate(tiles)
    }
