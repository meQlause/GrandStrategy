import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import bpy  # noqa: E402
import uk_shader  # noqa: E402
import uk_studio as st  # noqa: E402


def variant(obj, paths, style, era, team, wear):
    obj.data.materials.clear()
    obj.data.materials.append(uk_shader.preview(f"v_{era}_{team}_{wear}", paths, style, era,
                                                style["team_examples"][team]["colour"], wear))


def check(style, work, name):
    bpy.ops.wm.open_mainfile(filepath=str(work / "tank_mesh.blend"))
    st.stage((1280, 720), 32)
    for key in ("src", "lod0"):
        obj = bpy.data.objects[f"{name}_{key}"]
        st.clay(obj)
        st.only(obj.name)
        for view in ("front34", "game"):
            st.camera(st.VIEWS[view])
            st.shoot(work / "shots" / f"check_{key}_{view}.png")


def load(work, name, style):
    bpy.ops.wm.open_mainfile(filepath=str(work / "tank.blend"))
    paths = json.loads((work / "stats.json").read_text(encoding="utf-8"))["paths"]
    for key, item in paths.items():
        variant(bpy.data.objects[f"{name}_{key}"], item, style, style["tank"]["era"], "orange", "field")
    return paths


def turntable(style, work, name, samples):
    load(work, name, style)
    st.stage((1200, 800), samples)
    st.only(f"{name}_lod0")
    for view in ("front34", "side", "rear34", "game"):
        st.camera(st.VIEWS[view])
        st.shoot(work / "shots" / f"turn_{view}.png")


def lods(style, work, name, samples):
    load(work, name, style)
    st.stage((900, 600), samples)
    for key in ("lod0", "lod1", "lod2"):
        st.only(f"{name}_{key}")
        st.camera(st.VIEWS["front34"])
        st.shoot(work / "shots" / f"lod_{key}.png")
        st.camera((-58, 52, 60.0))
        st.shoot(work / "shots" / f"lodfar_{key}.png")


def teams(style, work, name, samples):
    paths = load(work, name, style)
    st.stage((900, 700), samples)
    obj = bpy.data.objects[f"{name}_lod0"]
    st.only(obj.name)
    for team in style["team_examples"]:
        variant(obj, paths["lod0"], style, style["tank"]["era"], team, "field")
        st.camera(st.VIEWS["game"])
        st.shoot(work / "shots" / f"team_{team}.png")


def eras(style, work, name, samples):
    paths = load(work, name, style)
    st.stage((800, 560), samples)
    obj = bpy.data.objects[f"{name}_lod0"]
    st.only(obj.name)
    st.camera(st.VIEWS["front34"])
    for era in style["eras"]:
        variant(obj, paths["lod0"], style, era, "blue", "fresh")
        st.shoot(work / "shots" / f"era_{era}.png")
    for wear in style["wear_levels"]:
        variant(obj, paths["lod0"], style, style["tank"]["era"], "blue", wear)
        st.camera((25, 14, 7.5), target=st.Vector((2.2, -0.6, 1.2)))
        st.shoot(work / "shots" / f"wear_{wear}.png")


def main():
    args = st.parse()
    style, work, name = st.context(args)
    (work / "shots").mkdir(parents=True, exist_ok=True)
    if args.mode == "check":
        check(style, work, name)
        return
    {"turntable": turntable, "lods": lods, "teams": teams, "eras": eras}[args.mode](style, work, name, args.samples)


if __name__ == "__main__":
    main()
