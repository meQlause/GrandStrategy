import sys
from pathlib import Path

import bpy

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))

import uk_anim_routes
import uk_anim_trails
import uk_anim_units
from uk_anim_scene import CONFIG, PREVIEW, stage


def movie(scene, path):
    settings = scene.render.image_settings
    settings.media_type = "VIDEO"
    settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.filepath = str(path.with_suffix(".mp4"))
    scene.render.use_file_extension = True
    scene.render.use_persistent_data = True
    scene.render.use_motion_blur = True
    scene.render.motion_blur_shutter = 0.44
    bpy.ops.render.render(animation=True)


def animate(scene, update, category):
    scene.render.fps = PREVIEW["fps"]
    scene.frame_start = 1
    scene.frame_end = PREVIEW["seconds"] * PREVIEW["fps"]
    transforms = ("location", "rotation_euler", "scale", "hide_render")
    previous = {}
    for frame in range(1, scene.frame_end + 1):
        update((frame - 1) * CONFIG["game_time_scale"] / scene.render.fps)
        if category in ("air", "land", "sea"):
            uk_anim_trails.save_layer(category, frame)
        for obj in scene.objects:
            for prop in transforms:
                value = getattr(obj, prop)
                state = value if isinstance(value, bool) else tuple(value)
                key = (obj, prop)
                if frame > 1 and previous[key] != state:
                    setattr(obj, prop, previous[key])
                    obj.keyframe_insert(data_path=prop, frame=frame - 1)
                    setattr(obj, prop, state)
                    obj.keyframe_insert(data_path=prop, frame=frame)
                previous[key] = state
    scene.frame_set(1)


def render(category, mode):
    scene = stage(category)
    module = uk_anim_units if category in ("air", "land") else uk_anim_routes
    update = getattr(module, category)()
    animate(scene, update, category)
    if category in ("air", "land", "sea"):
        uk_anim_trails.attach(scene, category)
    path = HERE / "anim" / ("anim_" + category)
    path.parent.mkdir(exist_ok=True)
    if mode == "movie":
        movie(scene, path)
    else:
        for frame in (1, 72, 93, 120, scene.frame_end):
            scene.frame_set(frame)
            scene.render.filepath = str(path) + f"_{frame}.png"
            bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    render(*sys.argv[sys.argv.index("--") + 1 :])
