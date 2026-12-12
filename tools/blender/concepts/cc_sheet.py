import json
import sys
from pathlib import Path

import bpy

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

from cc_scene import emission_material, render_settings, reset  # noqa: E402

TILE_W, TILE_H, GAP, MARGIN, HEAD, ROW_HEAD = 960, 540, 16, 24, 70, 54
PX = 0.01
FONT = "C:/Windows/Fonts/segoeuib.ttf"


def sheet_size(cols, rows):
    width = 2 * MARGIN + cols * TILE_W + (cols - 1) * GAP
    height = 2 * MARGIN + HEAD + rows * (ROW_HEAD + TILE_H) + (rows - 1) * GAP
    return width, height


def place_rect(name, left, top, size, material, sheet):
    width, height = sheet
    bpy.ops.mesh.primitive_plane_add(size=1.0)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = (size[0] * PX, size[1] * PX, 1.0)
    obj.location = ((left + size[0] / 2 - width / 2) * PX, (height / 2 - top - size[1] / 2) * PX, 0.0)
    obj.data.materials.append(material)


def place_text(body, left, top, size_px, sheet):
    width, height = sheet
    curve = bpy.data.curves.new(body, "FONT")
    curve.body = body
    curve.font = bpy.data.fonts.load(FONT, check_existing=True)
    curve.size = size_px * PX
    curve.align_y = "TOP"
    obj = bpy.data.objects.new(body, curve)
    obj.location = ((left - width / 2) * PX, (height / 2 - top) * PX, 0.01)
    obj.data.materials.append(emission_material("txt", colour=(0.93, 0.94, 0.96)))
    bpy.context.scene.collection.objects.link(obj)


def camera(sheet):
    cam_data = bpy.data.cameras.new("cam")
    cam_data.type = "ORTHO"
    cam_data.ortho_scale = sheet[0] * PX
    cam = bpy.data.objects.new("cam", cam_data)
    cam.location = (0.0, 0.0, 10.0)
    bpy.context.scene.collection.objects.link(cam)
    bpy.context.scene.camera = cam


def build(out_dir, styles, regions):
    sheet = sheet_size(len(styles), len(regions))
    for col, (key, style) in enumerate(styles.items()):
        place_text(style["title"], MARGIN + col * (TILE_W + GAP), MARGIN, 40, sheet)
    for row, (region, cfg) in enumerate(regions.items()):
        top = MARGIN + HEAD + row * (ROW_HEAD + TILE_H + GAP)
        place_text(cfg.get("title", region), MARGIN, top + 6, 30, sheet)
        for col, key in enumerate(styles):
            image = bpy.data.images.load(str(Path(out_dir) / f"{region}_{key}.png"))
            left = MARGIN + col * (TILE_W + GAP)
            place_rect(key, left, top + ROW_HEAD, (TILE_W, TILE_H), emission_material(key, image=image), sheet)
    camera(sheet)
    return sheet


def main():
    out_dir = sys.argv[sys.argv.index("--") + 1]
    styles = json.loads((HERE / "styles.json").read_text(encoding="utf-8"))
    regions = json.loads((HERE / "regions.json").read_text(encoding="utf-8"))
    reset()
    sheet = build(out_dir, styles, regions)
    render_settings(str(Path(out_dir) / "sheet.png"), sheet, 16, (0.11, 0.13, 0.16))
    bpy.ops.render.render(write_still=True)
    print("[cc] sheet", sheet, flush=True)


if __name__ == "__main__":
    main()
