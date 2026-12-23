import json
import shutil
import sys
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import bpy
import numpy as np
from mathutils import Vector
from PIL import Image

HERE = Path(__file__).resolve().parent
MODELS = HERE.parents[2] / "unity" / "Assets" / "Resources" / "Models"
STYLE = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
CATALOG = STYLE["catalog"]
PACK = CATALOG["pack"]
GREY = ("_ao.png", "_matid.png")


def old_model(name):
    for folder, prefix in (("PropKit", ""), ("PropKit", "hub_"), ("CityKit", "")):
        path = MODELS / folder / f"{prefix}{name}.fbx"
        if path.is_file():
            return path
    return None


def extent(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path))
    meshes = [obj for obj in bpy.context.scene.objects if obj.type == "MESH" and not obj.name.endswith("_LOD1")]
    points = [obj.matrix_world @ Vector(point) for obj in meshes for point in obj.bound_box]
    return [max(point[axis] for point in points) - min(point[axis] for point in points) for axis in range(3)]


def copy_texture(source, target):
    image = Image.open(source)
    if source.name.endswith(GREY):
        values = np.asarray(image)
        if (values[..., 0] != values[..., 1]).any() or (values[..., 0] != values[..., 2]).any():
            raise ValueError(source.name)
        image = Image.fromarray(values[..., 0])
    image.save(target, "PNG", optimize=True)


def copy_asset(folder, target, pool):
    for source in sorted(folder.glob(folder.name + "_lod?*")):
        copy = copy_texture if source.suffix == ".png" else shutil.copyfile
        yield pool.submit(copy, source, target / source.name)


def base_name(name):
    for suffix in PACK["variants"]:
        if name.endswith(suffix) and name != "net_bridge":
            return name.removesuffix(suffix)
    return name


def map_length(category, name, sizes):
    if category in PACK["unscaled"]:
        return 0
    if name in PACK["fixed_length"]:
        return PACK["fixed_length"][name]
    rules = PACK["by_height"]
    if name in rules or category in rules:
        base = rules.get(name) or name
        scale = extent(old_model(base))[2] / sizes(base)[2]
    else:
        base = base_name(name)
        scale = max(extent(old_model(base))[:2]) / max(sizes(base)[:2])
    return round(max(sizes(name)[:2]) * scale, 5)


def entry(category, name, results):
    spec = CATALOG[category][name]
    old = old_model(name)

    def stats(asset):
        return json.loads((results / asset / "stats.json").read_text(encoding="utf-8"))

    def sizes(asset):
        return stats(asset)["size_m"]

    yaw = PACK["yaw"]
    return {
        "id": name,
        "category": category,
        "replaces": f"{old.parent.name}/{old.stem}" if old else "",
        "length": map_length(category, name, sizes),
        "yawOffset": yaw.get(name, yaw.get(category, yaw["other"])),
        "sizeMetres": [round(value, 3) for value in sizes(name)],
        "triangles": [stats(name)["tris"][f"lod{index}"] for index in range(3)],
        "parts": stats(name)["parts"],
        "colors": [spec.get(material, CATALOG["sample_palette"][material]) for material in STYLE["materials"]],
    }


def merge(path, entries):
    known = json.loads(path.read_text(encoding="utf-8")) if path.is_file() else {}
    fresh = {item["id"]: item for item in entries}
    models = [
        {**fresh.pop(item["id"], {}), "yawOffset": item["yawOffset"]} if item["id"] in fresh else item
        for item in known.get("models", [])
    ]
    accent = CATALOG["sample_palette"]["accent"]
    return {**PACK["look"], "accent": accent, **known, "models": [*models, *fresh.values()]}


def main():
    results, target, *names = sys.argv[1:]
    results, target = Path(results), Path(target)
    target.mkdir(parents=True, exist_ok=True)
    entries = []
    with ThreadPoolExecutor() as pool:
        jobs = []
        for category in PACK["categories"]:
            for name in CATALOG[category]:
                if names and name not in names:
                    continue
                jobs.extend(copy_asset(results / name, target, pool))
                entries.append(entry(category, name, results))
        for job in jobs:
            job.result()
    path = target / "civil_kit.json"
    path.write_text(json.dumps(merge(path, entries), indent=2) + "\n", encoding="utf-8")
    print("PACK", len(entries), flush=True)


if __name__ == "__main__":
    main()
