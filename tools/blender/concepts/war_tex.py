import bpy
import numpy as np

from cc_np import F32, fbm

SIZE = 128


def grid():
    axis = (np.arange(SIZE, dtype=F32) + 0.5) / SIZE * 2.0 - 1.0
    yy, xx = np.meshgrid(axis, axis, indexing="ij")
    return xx, yy


def to_image(name, rgb, alpha):
    img = bpy.data.images.new("tex_" + name, SIZE, SIZE, alpha=True)
    img.alpha_mode = "STRAIGHT"
    px = np.ones((SIZE, SIZE, 4), F32)
    px[..., :3] = np.clip(rgb, 0.0, 1.0)
    px[..., 3] = np.clip(alpha, 0.0, 1.0)
    img.pixels.foreach_set(px.ravel())
    img.pack()
    return img


def gauss(xx, yy, cx, cy, radius):
    return np.exp(-((xx - cx) ** 2 + (yy - cy) ** 2) / (2.0 * radius * radius))


def puff():
    xx, yy = grid()
    rng = np.random.default_rng(5)
    dens = gauss(xx, yy, 0.0, 0.0, 0.42)
    for _ in range(7):
        cx, cy = rng.uniform(-0.38, 0.38, 2)
        dens = np.maximum(dens, gauss(xx, yy, cx, cy, rng.uniform(0.18, 0.28)))
    noise = fbm((SIZE, SIZE), 16, 3, 3)
    alpha = np.clip((dens * (0.75 + 0.5 * noise) - 0.18) * 1.9, 0.0, 1.0)
    shade = np.clip(0.78 + 0.32 * (yy - xx) * 0.5 + 0.2 * (noise - 0.5), 0.45, 1.0)
    return np.stack([shade] * 3, axis=-1), alpha


def flash():
    xx, yy = grid()
    radius = np.hypot(xx, yy)
    angle = np.arctan2(yy, xx)
    rays = np.clip(np.cos(angle * 3.0) ** 16 + np.cos(angle * 3.0 + 0.5) ** 24 * 0.6, 0.0, 1.0)
    alpha = np.clip(np.exp(-radius * 4.0) * 1.4 + rays * np.exp(-radius * 2.2), 0.0, 1.0)
    return np.ones((SIZE, SIZE, 3), F32), alpha


def fire():
    xx, yy = grid()
    noise = fbm((SIZE, SIZE), 12, 9, 3)
    width = 0.5 * np.clip(1.0 - yy, 0.0, 2.0) ** 0.7 * (0.8 + 0.4 * noise)
    body = np.clip(1.0 - np.abs(xx) / np.maximum(width, 1e-3), 0.0, 1.0) * np.clip((0.95 - yy) * 1.4, 0.0, 1.0)
    alpha = np.clip(body * 2.2 * (0.6 + 0.6 * noise), 0.0, 1.0) * np.clip((yy + 0.95) * 3.0, 0.0, 1.0)
    heat = np.clip(body * 1.6 - 0.1, 0.0, 1.0)
    rgb = np.stack([np.ones_like(heat), 0.35 + 0.65 * heat, 0.08 + 0.7 * heat ** 2], axis=-1)
    return rgb, alpha


def glow():
    xx, yy = grid()
    return np.ones((SIZE, SIZE, 3), F32), gauss(xx, yy, 0.0, 0.0, 0.38) ** 1.2


def splash():
    xx, yy = grid()
    noise = fbm((SIZE, SIZE), 10, 21, 3)
    top = 0.55 + 0.35 * noise - 0.3 * np.abs(xx)
    column = np.clip(1.0 - np.abs(xx) / (0.16 + 0.3 * (yy + 1.0)), 0.0, 1.0)
    alpha = np.clip(column * 2.0, 0.0, 1.0) * (yy < top) * np.clip((yy + 1.0) * 6.0, 0.0, 1.0)
    shade = 0.8 + 0.2 * (yy + 1.0) / 2.0
    return np.stack([shade * 0.92, shade * 0.97, shade], axis=-1), alpha * (0.6 + 0.4 * noise)


def ring():
    xx, yy = grid()
    radius = np.hypot(xx, yy)
    alpha = np.exp(-((radius - 0.78) / 0.09) ** 2)
    return np.ones((SIZE, SIZE, 3), F32), alpha


def shadow():
    xx, yy = grid()
    return np.zeros((SIZE, SIZE, 3), F32), gauss(xx, yy, 0.0, 0.0, 0.42)


def build_all():
    makers = {"puff": puff, "flash": flash, "fire": fire, "glow": glow, "splash": splash, "ring": ring,
              "shadow": shadow}
    return {name: to_image(name, *make()) for name, make in makers.items()}
