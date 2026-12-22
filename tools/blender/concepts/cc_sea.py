import hashlib
import json
import math
import struct
import zlib
from pathlib import Path

import numpy as np

ROOT = Path("C:/Users/ardial/gs_unitkit")
HERE = Path(__file__).resolve().parent
CONFIG = json.loads((HERE / "sea_style.json").read_text(encoding="utf-8"))
VIEW = CONFIG["preview"]


def unit(vector):
    return vector / np.linalg.norm(vector, axis=-1, keepdims=True).clip(min=1e-8)


def field(seed, frequency, spread, aspect):
    size = CONFIG["size"]
    axis = np.fft.fftfreq(size) * size
    east, north = np.meshgrid(axis, -axis)
    angle = math.radians(CONFIG["wind_degrees"])
    along = east * math.cos(angle) + north * math.sin(angle)
    across = north * math.cos(angle) - east * math.sin(angle)
    radius = np.hypot(along, across / aspect)
    envelope = np.exp(-0.5 * ((radius - frequency) / (frequency * spread)) ** 2)
    envelope[radius > size / 3] = 0
    noise = np.random.default_rng(seed).standard_normal((size, size))
    signal = np.fft.ifft2(np.fft.fft2(noise) * envelope).real
    return (signal - signal.mean()) / max(signal.std(), 1e-8)


def gradient(height):
    east = np.roll(height, 1, 1) - np.roll(height, -1, 1)
    north = np.roll(height, -1, 0) - np.roll(height, 1, 0)
    slopes = np.stack((east, north), axis=-1)
    return slopes / np.sqrt(np.mean(east**2 + north**2))


def surface():
    slopes = []
    for index, band in enumerate(CONFIG["bands"]):
        height = field(CONFIG["seed"] + index, band["frequency"], 0.32, band["spread"])
        slopes.append(gradient(height) * band["slope"])
    current = field(CONFIG["seed"] + 7, 3, 0.52, 0.86)
    return slopes[0] + sum(slopes[1:]) * (1 + 0.34 * np.tanh(current[..., None]))


def breaker():
    coast = field(CONFIG["seed"] + 11, 8, 0.46, 0.85)
    detail = field(CONFIG["seed"] + 12, 31, 0.41, 0.63)
    return np.clip(0.45 + 0.15 * coast + 0.12 * detail + 0.18 * np.exp(-abs(coast + detail * 0.4) * 6), 0, 1)


def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))


def save(path, values):
    pixels = np.rint(np.clip(values, 0, 1) * 255).astype(np.uint8)
    height, width = pixels.shape[:2]
    header = struct.pack(">IIBBBBB", width, height, 8, 2 if pixels.ndim == 3 else 0, 0, 0, 0)
    data = b"".join(bytes(1) + row.tobytes() for row in pixels)
    payload = chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(data)) + chunk(b"IEND", b"")
    path.write_bytes(bytes.fromhex("89504e470d0a1a0a") + payload)


def sample(tile, coords, scale, drift):
    east, north = coords
    size = len(tile)
    cols = (east * scale + drift[0]) * size
    rows = (north * scale - drift[1]) * size
    left, top = np.floor(cols).astype(int), np.floor(rows).astype(int)
    horizontal = (cols - left)[..., None]
    vertical = (rows - top)[..., None]
    upper = tile[top % size, left % size] * (1 - horizontal) + tile[top % size, (left + 1) % size] * horizontal
    lower = tile[(top + 1) % size, left % size] * (1 - horizontal)
    lower += tile[(top + 1) % size, (left + 1) % size] * horizontal
    return upper * (1 - vertical) + lower * vertical


def lighting(tile, coords, seconds):
    first = sample(tile, coords, 1, (0.018 * seconds, 0.011 * seconds))
    second = sample(tile, coords, 1.55, (-0.013 * seconds, 0.016 * seconds))
    swell = sample(tile, coords, 0.28, (0.004 * seconds, -0.003 * seconds))
    tilt = ((first + second) * 0.5 + swell * VIEW["swell"]) * VIEW["strength"]
    return unit(np.stack((tilt[..., 0], np.ones(tilt.shape[:2]), tilt[..., 1]), axis=-1))


def map_image():
    import bpy

    path = HERE / VIEW["source"]
    if hashlib.sha256(path.read_bytes()).hexdigest() != VIEW["sha256"]:
        raise ValueError("Gambar sumber berbeda dari tangkapan yang dipilih")
    image = bpy.data.images.load(str(path), check_existing=False)
    image.colorspace_settings.name = "Non-Color"
    width, height = image.size
    rgba = np.empty((height, width, 4), dtype=np.float32)
    image.pixels.foreach_get(rgba.ravel())
    return rgba[::-1, :, :3]


def preview(base, tile, variant, seconds):
    height, width = base.shape[:2]
    rows, cols = np.indices((height, width), dtype=np.float32)
    coords = (cols / VIEW["tile_px"], rows / VIEW["tile_px"])
    normals = lighting(tile, coords, seconds)
    view = np.broadcast_to(np.array(VIEW["view"]), normals.shape).copy()
    view[..., 0] += (0.5 - cols / width) * VIEW["field"]
    view[..., 2] += (0.5 - rows / height) * VIEW["field"]
    sun = unit(np.array(VIEW["sun"]))
    half = unit(sun + unit(view))
    glint = np.sum(normals * half, axis=-1).clip(0, 1) ** variant["gloss"]
    red, green, blue = base.transpose(2, 0, 1)
    water = np.clip((blue - green - 0.036) * 10, 0, 1) * np.clip((green - red) * 6, 0, 1)
    diffuse = 0.88 + 0.2 * np.sum(normals * sun, axis=-1)
    diffuse += VIEW["sky_ripple"] * np.tanh(normals[..., 1] * 7) * (1 - glint)
    linear = base**2.2 * diffuse[..., None] + (glint * variant["sun"])[..., None] * np.array([1, 0.98, 0.92])
    return base + (linear ** (1 / 2.2) - base) * water[..., None]


def main():
    if ROOT.resolve() not in HERE.parents:
        raise RuntimeError("Khusus laptop render")
    base = map_image()
    slopes = surface()
    foam = breaker()
    panels = [base]
    for name, variant in CONFIG["variants"].items():
        folder = HERE / "results" / name
        folder.mkdir(exist_ok=True, parents=True)
        normal = unit(np.dstack((slopes * variant["slope"], np.ones(foam.shape))))
        save(folder / "water_normal.png", normal * 0.5 + 0.5)
        save(folder / "water_foam_noise.png", foam)
        for index, seconds in enumerate(VIEW["seconds"]):
            frame = preview(base, normal[..., :2], variant, seconds)
            save(folder / f"current_{index}.png", frame)
            if index == 0:
                panels.append(frame)
    save(HERE / "results" / "sheet_sea.png", np.vstack([np.hstack(panels[:2]), np.hstack(panels[2:])]))


if __name__ == "__main__":
    main()
