import importlib
import json
import math
import re
import sys
from pathlib import Path

import bpy

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import uk_bake
import uk_batch_mesh
import uk_tank
import uk_token

STYLE = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
OUT = HERE / "results"
skins = {}


def tokens(spec, folder):
    teams = ["neutral", "mask"] if spec["category"] not in STYLE["budgets"] else [*STYLE["team_examples"], "mask"]
    for team in teams:
        config = STYLE["token"]
        if team == "mask":
            config = {**config, "symbol": "#000000"}
        colour = STYLE["team_examples"].get(team, {"colour": "#FFFFFF"})["colour"]
        if team == "neutral":
            colour = STYLE["eras"][STYLE["tank"]["era"]]["sensor"]
        token = uk_token.token(colour, config, 24, 3)
        symbol = f'<path d="{spec["symbol"]}" stroke="{config["symbol"]}" stroke-width="3" fill="none"/>'
        token = re.sub("<ellipse.*?<line.*?/>", symbol, token)
        (folder / f"token_{spec['name']}_{team}.svg").write_text(token, encoding="utf-8")


def models(spec, builder):
    meshes = {}
    pivots = {}
    skins.clear()
    for key, level in STYLE["tank"]["levels"].items():
        model = fitted(key, level, spec, builder)
        if "gear" in spec:
            from uk_air_gear import gear

            gear(model)
        meshes[key] = model.finish(key, STYLE)
        pivots[key] = model.pivots
        cover = model.skin_mesh(key)
        if cover:
            cover.hide_render = True
            skins[key] = cover
    return meshes, pivots


def fitted(key, level, spec, builder):
    limit = budget_for(spec)[key][1] if key != "src" else math.inf
    for thrift in range(6 if spec["category"] in ("city", "rural") else 1):
        model = uk_batch_mesh.Model(level, spec)
        model.thrift = thrift
        builder(model)
        if model.tris() <= limit:
            break
    return model


def bake_surface(spec, high, obj, size, config, folder, prefix):
    if spec["category"] in STYLE["budgets"]:
        return uk_bake.bake_all(high, obj, size, config, folder, prefix)
    high.hide_render = True
    source = obj.copy()
    source.data = obj.data.copy()
    bpy.context.collection.objects.link(source)
    try:
        return uk_bake.bake_all(source, obj, size, config, folder, prefix)
    finally:
        bpy.data.objects.remove(source, do_unlink=True)


def bake_config(spec, group):
    config = {**STYLE["bake"], **STYLE["catalog"]["bake"].get(group, {})}
    if spec["category"] not in STYLE["budgets"]:
        moving = spec["category"] == "civil"
        config["engine_max"] = STYLE["engine_max"]
        if moving:
            config["wear_bevel_radius"] = min(config["wear_bevel_radius"], spec["length"] * 0.008)
        config["ground_dust"] = (spec["length"] * 0.03, 0.0) if moving else (-1.0, -2.0)
    return {**config, **STYLE["bake_cpu"]} if spec["on_cpu"] else config


def bake(spec, folder, meshes, pivots):
    from uk_batch_preview import shots

    if spec["category"] not in STYLE["budgets"] and spec["category"] != "sample":
        from uk_batch_atlas import bake as bake_tiles

        destination = {"name": spec["name"], "folder": folder, "pivots": pivots, "skins": skins}
        config = bake_config(spec, spec.get("budget", "structure"))
        paths = bake_tiles(meshes, budget_for(spec)["tex"], config, destination)
        if not spec["on_cpu"]:
            shots(OUT, STYLE, spec, (meshes, paths))
        return
    paths = {}
    high = meshes["src"]
    for index, size in enumerate(budget_for(spec)["tex"]):
        key = "lod" + str(index)
        prefix = spec["name"] + "_" + key
        obj = meshes[key]
        for other in meshes.values():
            other.hide_render = other not in (high, obj)
        uk_bake.unwrap(obj)
        config = bake_config(spec, spec.get("budget", spec["category"]))
        paths[key] = bake_surface(spec, high, obj, size, config, folder, prefix)
        obj.data.materials.clear()
        uk_batch_mesh.export(obj, pivots[key], folder / (prefix + ".fbx"))
        print("baked", prefix, flush=True)
    if not spec["on_cpu"]:
        shots(OUT, STYLE, spec, (meshes, paths))


def budget_for(spec):
    category = spec["category"]
    if category not in STYLE["budgets"] and category != "civil":
        return STYLE["budgets"]["structure"]
    if category != "civil":
        return STYLE["budgets"][category]
    group = spec["budget"]
    return {**STYLE["budgets"][group], "tex": STYLE["catalog"]["civil_tex"][group]}


def travel(spec):
    kind = "helicopter" if "blades" in spec else "plane"
    return spec["radius"] * STYLE["catalog"]["gear_travel"][kind]


def run(spec, builder, mode):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    budget = budget_for(spec)
    name = spec["name"]
    if mode in ("crop", "preview"):
        from uk_batch_preview import refresh

        refresh(OUT, STYLE, spec, mode)
        if "gear" in spec:
            path = OUT / name / "stats.json"
            stats = json.loads(path.read_text(encoding="utf-8"))
            stats["gear_retract_up_m"] = travel(spec)
            path.write_text(json.dumps(stats, indent=2), encoding="utf-8")
        return
    meshes, pivots = models(spec, builder)
    tris = {key: uk_tank.tri_count(obj) for key, obj in meshes.items()}
    print(name, tris, list(meshes["lod0"].dimensions), flush=True)
    overs = [key for key in tris if key != "src" and tris[key] > budget[key][1]]
    if overs:
        print("OVER", name, overs, flush=True)
        if mode != "check":
            raise ValueError(name)
    if mode == "check":
        return
    spec = {**spec, "on_cpu": mode == "make-cpu"}
    if uk_bake.use_gpu() != "GPU" and not spec["on_cpu"]:
        raise RuntimeError("CUDA")
    folder = OUT / name
    folder.mkdir(exist_ok=True, parents=True)
    stats = {
        "tris": tris,
        "tex": dict(zip(("lod0", "lod1", "lod2"), budget["tex"])),
        "size_m": list(meshes["lod0"].dimensions),
        "parts": list(pivots["lod0"]),
    }
    if "gear" in spec:
        stats["gear_retract_up_m"] = travel(spec)
    if mode == "export":
        for key in stats["tex"]:
            obj = meshes[key]
            uk_bake.unwrap(obj)
            uk_batch_mesh.export(obj, pivots[key], folder / f"{name}_{key}.fbx")
        return
    if spec["category"] not in STYLE["budgets"]:
        stats["mask"] = STYLE["catalog"]["sample_palette"]["mask"]
    tokens(spec, folder)
    bake(spec, folder, meshes, pivots)
    (folder / "stats.json").write_text(json.dumps(stats, indent=2), encoding="utf-8")


def main():
    category, mode, *names = sys.argv[sys.argv.index("--") + 1 :]
    builder = importlib.import_module("uk_" + category + "_model").build
    for name, spec in STYLE["catalog"][category].items():
        if not names or name in names:
            run({**spec, "name": name, "category": category}, builder, mode)


if __name__ == "__main__":
    main()
