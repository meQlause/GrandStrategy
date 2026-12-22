import sys
from pathlib import Path

import bpy
import numpy as np


def encode(frames, output, fps):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = bpy.data.images.load(str(frames[0])).size
    scene.render.resolution_percentage = 100
    scene.render.fps = fps
    scene.frame_start, scene.frame_end = 1, len(frames)
    scene.view_settings.view_transform = "Standard"
    editor = scene.sequence_editor_create()
    strip = editor.strips.new_image("Sea", str(frames[0]), 1, 1)
    for path in frames[1:]:
        strip.elements.append(path.name)
    strip.frame_final_duration = len(frames)
    scene.render.image_settings.media_type = "VIDEO"
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.filepath = str(output)
    bpy.ops.render.render(animation=True)


def main():
    sys.path.insert(0, str(Path(__file__).resolve().parent))
    import cc_sea as sea

    if sea.ROOT.resolve() not in sea.HERE.parents:
        raise RuntimeError("Khusus laptop render")
    name = sea.VIEW["movie"]
    variant = sea.CONFIG["variants"][name]
    base = sea.map_image()
    normal = sea.unit(np.dstack((sea.surface() * variant["slope"], np.ones((sea.CONFIG["size"],) * 2))))
    work = sea.HERE / "frames" / name
    work.mkdir(parents=True, exist_ok=True)
    frames = []
    fps = sea.VIEW["fps"]
    for index in range(fps * sea.VIEW["duration"]):
        path = work / f"sea_{index:04}.png"
        sea.save(path, sea.preview(base, normal[..., :2], variant, index / fps))
        frames.append(path)
    encode(frames, sea.HERE / "results" / name / "current.mp4", fps)


if __name__ == "__main__":
    main()
