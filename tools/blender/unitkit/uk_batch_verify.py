import json
import sys
from pathlib import Path
from xml.etree import ElementTree

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
OUT = HERE / "results"
STYLE = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))


def check_mesh(path, count, stats):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path), use_custom_normals=True)
    meshes = {obj.name: obj for obj in bpy.context.scene.objects if obj.type == "MESH"}
    from uk_batch_mesh import parent_name
    from uk_batch_motion import check_parts

    objects = bpy.context.scene.objects
    assert {obj.name for obj in objects} == set(stats["parts"]), (path, list(meshes))
    for part in meshes.values():
        if part.name != "body":
            assert part.parent.name == parent_name(part.name, stats["parts"]), (path, part.name)
    assert sum(len(obj.data.polygons) for obj in meshes.values()) == count, path
    assert all(obj.data.uv_layers.active for obj in meshes.values()), path
    assert objects["body"].location.length < 0.001, path
    check_parts(meshes, stats, path)
    points = [obj.matrix_world @ Vector(point) for obj in meshes.values() for point in obj.bound_box]
    lowest = min(point.z for point in points)
    if abs(lowest) > 0.05:
        print("BASE", path.stem, lowest, flush=True)


def check_textures(prefix, size):
    for kind in ("normal", "ao", "mask", "matid"):
        path = prefix.parent / f"{prefix.name}_{kind}.png"
        with path.open("rb") as stream:
            header = stream.read(26)
        assert header[:8] == b"\x89PNG\r\n\x1a\n", path
        assert int.from_bytes(header[16:20], "big") == size, path
        assert int.from_bytes(header[20:24], "big") == size, path
        if kind == "mask":
            assert header[25] == 6, path


def verify(category):
    from uk_batch import budget_for

    for name, spec in STYLE["catalog"][category].items():
        budget = budget_for({**spec, "category": category})
        folder = OUT / name
        stats = json.loads((folder / "stats.json").read_text(encoding="utf-8"))
        teams = ("neutral", "mask") if category not in STYLE["budgets"] else (*STYLE["team_examples"], "mask")
        for team in teams:
            ElementTree.parse(folder / f"token_{name}_{team}.svg")
        for index, size in enumerate(budget["tex"]):
            key = f"lod{index}"
            prefix = folder / f"{name}_{key}"
            count = stats["tris"][key]
            assert count <= budget[key][1], prefix
            check_mesh(prefix.with_suffix(".fbx"), count, stats)
            check_textures(prefix, size)
        views = ["turn_front34", "top", "lods", "crop"]
        if category in STYLE["budgets"]:
            views.extend(["team_orange", "team_blue", "team_purple"])
        for view in views:
            assert (OUT / "shots" / f"{name}_{view}.png").is_file()
        print("PASS", name, flush=True)


if __name__ == "__main__":
    sys.path.insert(0, str(HERE))
    verify(sys.argv[-1])
