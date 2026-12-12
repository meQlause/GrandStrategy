import argparse
import os
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "unity", "terrain_kit"))

import noise

SIZE = 1024
NAMES = ["plain", "facade", "window", "roof_tile", "roof_flat", "leaf", "bark", "asphalt", "concrete", "glass", "paint"]


def coords(size=SIZE):
    y, x = np.mgrid[0:size, 0:size] / size
    return x, y


def grain(rng, bands=((60, 400), (8, 60))):
    return sum(noise.spectral_noise(rng, SIZE, b) * w for b, w in zip(bands, (0.6, 0.4)))


def lines(t, count, width):
    f = (t * count) % 1.0
    return np.clip(1 - np.minimum(f, 1 - f) / width, 0, 1)


def plain(rng):
    return np.full((SIZE, SIZE), 0.5), np.zeros((SIZE, SIZE))


def facade(rng):
    x, y = coords()
    rows = (y * 48).astype(int)
    mortar = np.maximum(lines(y, 48, 0.08), lines(x + 0.5 * (rows % 2) / 24, 24, 0.04))
    g = grain(rng)
    height = (1 - mortar) * 0.6 + g * 0.4
    return 0.5 + 0.12 * (g - 0.5) - 0.12 * mortar, height


def window(rng):
    x, y = coords()
    frame = np.maximum(lines(x, 16, 0.06), lines(y, 4, 0.08))
    sky = 0.35 + 0.35 * y + 0.08 * noise.spectral_noise(rng, SIZE, (2, 12))
    return np.where(frame > 0.5, 0.62, sky), 1 - frame


def roof_tile(rng):
    x, y = coords()
    rows = (y * 40).astype(int)
    shift = (rows % 2) * 0.5 / 40
    barrel = np.abs(np.sin(np.pi * ((x + shift) * 40 % 1.0)))
    course = (y * 40) % 1.0
    height = barrel * 0.7 + course * 0.3
    tone = 0.42 + 0.18 * height + 0.08 * (grain(rng) - 0.5) + 0.06 * (noise.spectral_noise(rng, SIZE, (3, 10)) - 0.5)
    return tone, height


def roof_flat(rng):
    x, y = coords()
    seams = np.maximum(lines(x, 6, 0.01), lines(y, 3, 0.01))
    patches = noise.spectral_noise(rng, SIZE, (2, 8))
    g = noise.spectral_noise(rng, SIZE, (200, 500))
    return 0.5 + 0.1 * (patches - 0.5) + 0.1 * (g - 0.5) - 0.1 * seams, g * 0.5 + (1 - seams) * 0.5


def leaf(rng):
    dist, _ = noise.worley(noise.jittered_points(rng, 48), SIZE)
    blobs = 1 - noise.normalize(dist[..., 0])
    fine = noise.spectral_noise(rng, SIZE, (120, 400))
    height = blobs * 0.7 + fine * 0.3
    return 0.32 + 0.4 * height, height


def bark(rng):
    fibres = noise.streaks(rng, SIZE, (20, 300), 8.0)
    return 0.35 + 0.3 * fibres, fibres


def asphalt(rng):
    agg = noise.spectral_noise(rng, SIZE, (250, 512))
    stains = noise.spectral_noise(rng, SIZE, (2, 10))
    cracks = noise.ridged(noise.spectral_noise(rng, SIZE, (6, 30)))
    crack = np.clip((cracks - 0.96) * 10, 0, 1)
    return 0.5 + 0.12 * (agg - 0.5) + 0.1 * (stains - 0.5) - 0.1 * crack, agg * 0.8 - crack * 0.3


def concrete(rng):
    x, y = coords()
    joints = np.maximum(lines(x, 8, 0.012), lines(y, 8, 0.012))
    g = grain(rng)
    stains = noise.spectral_noise(rng, SIZE, (2, 12))
    return 0.5 + 0.1 * (g - 0.5) + 0.1 * (stains - 0.5) - 0.15 * joints, g * 0.6 + (1 - joints) * 0.4


def glass(rng):
    x, y = coords()
    frame = np.maximum(lines(x, 12, 0.05), lines(y, 24, 0.07))
    panel = (np.floor(x * 12) * 7 + np.floor(y * 24) * 13) % 5 / 5
    sky = 0.4 + 0.25 * y + 0.12 * panel
    return np.where(frame > 0.5, 0.7, sky), 1 - frame


def paint(rng):
    g = noise.spectral_noise(rng, SIZE, (30, 300))
    return 0.5 + 0.05 * (g - 0.5), g * 0.3


BUILDERS = {"plain": plain, "facade": facade, "window": window, "roof_tile": roof_tile, "roof_flat": roof_flat,
            "leaf": leaf, "bark": bark, "asphalt": asphalt, "concrete": concrete, "glass": glass, "paint": paint}


def normal_bytes(height, strength):
    gx, gy = noise.gradient(noise.blur(height, 0.8) * strength)
    length = np.sqrt(gx * gx + gy * gy + 1.0)
    n = np.stack([-gx / length, gy / length, 1.0 / length], -1)
    return (np.clip(n * 0.5 + 0.5, 0, 1) * 255 + 0.5).astype(np.uint8)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", required=True)
    parser.add_argument("--seed", type=int, default=2000)
    args = parser.parse_args()
    os.makedirs(args.out, exist_ok=True)
    for idx, name in enumerate(NAMES):
        rng = np.random.default_rng(args.seed + idx * 101)
        tone, height = BUILDERS[name](rng)
        gray = (np.clip(tone, 0, 1) * 255 + 0.5).astype(np.uint8)
        Image.fromarray(gray, mode="L").save(os.path.join(args.out, f"detail_{idx:02d}_{name}_mod.png"))
        Image.fromarray(normal_bytes(noise.normalize(height), 6.0), mode="RGB").save(
            os.path.join(args.out, f"detail_{idx:02d}_{name}_normal.png"))
        print(name, float(tone.mean()))


if __name__ == "__main__":
    main()
