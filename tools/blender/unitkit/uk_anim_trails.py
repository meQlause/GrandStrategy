import math
import random
import struct
import zlib

import bpy
import numpy as np
from uk_anim_scene import CONFIG, HERE, MOTION, PREVIEW, RANDOM, arc, ease

LAYER = []
NOISE = random.Random(CONFIG["seed"])
FOAM = [NOISE.uniform(-1, 1) for index in range(96)]
WIDTH, HEIGHT = PREVIEW["resolution"]
WIND = math.radians(CONFIG["wind_heading_deg"])
TILT = math.radians(PREVIEW["view_deg"])


def mark(position, radii, colour, opacity):
    if opacity > 0.001:
        LAYER.append((position, radii, colour, opacity))


def plume(origin, duration, dust=False):
    seeds = [(RANDOM.uniform(-1, 1), RANDOM.uniform(0, math.tau), index / 52) for index in range(52)]
    colour = (0.83, 0.69, 0.47) if dust else (0.66, 0.66, 0.65)
    history = []

    def update(seconds):
        history.append(tuple(origin))
        for jitter, phase, fraction in seeds:
            delay = fraction * (duration if dust else MOTION["smoke_release_s"])
            age = seconds - delay
            if not 0 < age < duration:
                continue
            source = history[max(0, len(history) - 1 - round(age * PREVIEW["fps"]))] if dust else origin
            drift = age * CONFIG["wind_m_s"] * (0.38 if dust else 1)
            swing = (0.35 + age * 0.51) * (jitter + 0.43 * math.sin(phase + age * 2))
            east = source[0] + drift * math.cos(WIND) - swing * math.sin(WIND)
            north = source[1] + drift * math.sin(WIND) + swing * math.cos(WIND)
            alt = source[2] + (0.6 if dust else MOTION["smoke_rise_m_s"]) * age + 0.36 * math.sin(phase)
            size = (0.42 + age * 0.82) * (1 + jitter * 0.34)
            fade = ease(age / 0.24) * (1 - age / duration) ** 1.7
            mark((east, north, alt), (size * 1.35, size), colour, fade * (0.095 if dust else 0.13))

    return update


def wake(ship, index, seconds):
    length, beam = ship.stats["size_m"][:2]
    speed = ship.spec["speed_m_s"] * ship.rate
    radius = ship.spec["turn_radius_m"]
    heading = index * 2.6
    lifetime = MOTION["wake_lengths"] * length / speed
    travel = seconds * 96 / lifetime
    for sample in range(96):
        age = ((sample + travel) % 96) / 96
        east, north, angle = arc(speed * (seconds - 3 - age * lifetime), radius)
        yaw = heading + angle
        pos = east * math.cos(heading) - north * math.sin(heading) + index * 53
        lat = east * math.sin(heading) + north * math.cos(heading) + 24 - index * 114
        stern = (pos - 0.49 * length * math.cos(yaw), lat - 0.49 * length * math.sin(yaw))
        for side in (-1, 0, 1):
            ripple = FOAM[(sample + side * 13) % 96] + 0.6 * math.sin(age * 23 + side + ship.phase)
            spread = side * (beam * 0.27 + length * age * MOTION["wake_spread"]) + beam * 0.049 * ripple
            point = (stern[0] - spread * math.sin(yaw), stern[1] + spread * math.cos(yaw), 0)
            size = beam * (0.102 + age * 0.23) * (1 + 0.23 * ripple)
            alpha = ease(age / 0.04) * (1 - age) ** (2 if side else 4)
            mark(point, (size, size * 0.79), (0.8, 0.97, 1), alpha * (0.43 if side else 0.31))


def contrail(history, plane, progress, flight):
    altitude = flight * PREVIEW["cruise_altitude_m"]
    threshold = MOTION["contrail_altitude_m"]
    density = ease((altitude - threshold) / (PREVIEW["cruise_altitude_m"] - threshold))
    seconds = progress * PREVIEW["seconds"]
    if density > 0:
        history.append((seconds, tuple(plane.body.location), plane.body.rotation_euler.y, density))
    for stamp, center, bank, weight in history:
        age = seconds - stamp
        decay = max(0, 1 - age / MOTION["contrail_s"])
        if not decay:
            continue
        for side in (-1, 1):
            offset = side * plane.stats["size_m"][1] * 0.178
            east = center[0] - 10 - age * PREVIEW["air_scroll_m_s"]
            north = center[1] + offset * math.cos(bank) + age * CONFIG["wind_m_s"] * math.sin(WIND)
            alt = center[2] + offset * math.sin(bank) + 0.19 * math.sin(stamp * 13 + side)
            mark((east, north, alt), (2.95, 0.72 + age), (0.98, 0.99, 1), weight * decay * 0.74)


def composite(canvas, pixel_scale, record):
    (east, north, alt), (wide, tall), colour, opacity = record
    center = WIDTH / 2 + pixel_scale * east
    level = HEIGHT / 2 - pixel_scale * (north * math.sin(TILT) + alt * math.cos(TILT))
    wide, tall = max(1, wide * pixel_scale), max(1, tall * pixel_scale)
    left, right = max(0, int(center - wide)), min(WIDTH, math.ceil(center + wide))
    top, bottom = max(0, int(level - tall)), min(HEIGHT, math.ceil(level + tall))
    if right <= left or bottom <= top:
        return
    rows, cols = np.ogrid[top:bottom, left:right]
    radius = ((cols - center) / wide) ** 2 + ((rows - level) / tall) ** 2
    alpha = (opacity * np.maximum(0, 1 - radius) ** 2)[..., None]
    area = canvas[top:bottom, left:right]
    area *= 1 - alpha
    area += alpha * np.asarray((*colour, 1))


def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))


def save_layer(category, frame):
    path = HERE / "layers" / category
    path.mkdir(parents=True, exist_ok=True)
    canvas = np.zeros((HEIGHT, WIDTH, 4), dtype=np.float32)
    for record in LAYER:
        composite(canvas, WIDTH / PREVIEW["span_m"][category], record)
    LAYER.clear()
    canvas[:, :, :3] /= np.maximum(0.00001, canvas[:, :, 3:])
    pixels = np.clip(canvas * 255 + 0.5, 0, 255).astype(np.uint8)
    header = struct.pack(">IIBBBBB", WIDTH, HEIGHT, 8, 6, 0, 0, 0)
    data = b"".join(bytes(1) + row.tobytes() for row in pixels)
    payload = chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(data, 1)) + chunk(b"IEND", b"")
    (path / f"trail_{frame:04}.png").write_bytes(bytes.fromhex("89504e470d0a1a0a") + payload)


def attach(scene, category):
    tree = bpy.data.node_groups.new("Atmosphere", "CompositorNodeTree")
    scene.compositing_node_group = tree
    tree.interface.new_socket(name="Image", in_out="OUTPUT", socket_type="NodeSocketColor")
    output = tree.nodes.new("NodeGroupOutput")
    layers = tree.nodes.new("CompositorNodeRLayers")
    image = tree.nodes.new("CompositorNodeImage")
    image.image = bpy.data.images.load(str(HERE / "layers" / category / "trail_0001.png"))
    image.image.source = "SEQUENCE"
    user = getattr(image, "image_user", image)
    user.frame_duration = scene.frame_end
    user.frame_start = 1
    over = tree.nodes.new("CompositorNodeAlphaOver")
    inputs = [socket for socket in over.inputs if socket.type == "RGBA"]
    tree.links.new(layers.outputs["Image"], inputs[0])
    tree.links.new(image.outputs["Image"], inputs[1])
    tree.links.new(over.outputs[0], output.inputs[0])
