from dataclasses import dataclass

import numpy as np
from PIL import Image

from terrain_kit import noise


@dataclass
class Surface:
    albedo: np.ndarray
    height: np.ndarray
    roughness: float = 0.85


def ramp(field, stops):
    positions = np.array([stop[0] for stop in stops], dtype=np.float64)
    colors = np.array([stop[1] for stop in stops], dtype=np.float64) / 255.0
    channels = [np.interp(field, positions, colors[:, channel]) for channel in range(3)]
    return np.stack(channels, axis=-1)


def mix(base, overlay, weight):
    mask = np.clip(weight, 0.0, 1.0)[..., None]
    return base * (1.0 - mask) + overlay * mask


def tint(color, amount):
    return np.clip(color * (1.0 + (amount[..., None] - 0.5) * 0.5), 0.0, 1.0)


def macro_variation(rng, albedo, strength):
    size = albedo.shape[0]
    brightness = noise.spectral_noise(rng, size, (1, 6), 1.5) - 0.5
    warmth = noise.spectral_noise(rng, size, (1, 5), 1.5) - 0.5
    shift = np.stack([warmth * 0.6, -warmth * 0.15, -warmth * 0.6], axis=-1) + brightness[..., None]
    return np.clip(albedo * (1.0 + shift * strength * 2.0), 0.0, 1.0)


def cavity(height, sigma, strength):
    local = height - noise.blur(height, sigma)
    return np.clip(1.0 + local * strength, 0.0, 1.2)


def normal_map(height, strength):
    grad_x, grad_y = noise.gradient(noise.blur(height, 0.6) * strength)
    length = np.sqrt(grad_x * grad_x + grad_y * grad_y + 1.0)
    return np.stack([-grad_x / length, grad_y / length, 1.0 / length], axis=-1)


def finish(surface, normal_strength):
    shade = cavity(surface.height, 6.0, 1.4) * cavity(surface.height, 1.5, 0.8)
    albedo = np.clip(surface.albedo * np.clip(shade, 0.72, 1.04)[..., None], 0.0, 1.0)
    normals = normal_map(surface.height, normal_strength)
    return albedo, normals


def to_srgb_bytes(linear_rgb):
    return (np.clip(linear_rgb, 0.0, 1.0) * 255.0 + 0.5).astype(np.uint8)


def save(path_stem, surface, normal_strength):
    albedo, normals = finish(surface, normal_strength)
    height_bytes = (noise.normalize(surface.height) * 255.0 + 0.5).astype(np.uint8)
    rgba = np.dstack([to_srgb_bytes(albedo), height_bytes])
    Image.fromarray(rgba, mode="RGBA").save(f"{path_stem}_albedo_height.png")
    normal_bytes = to_srgb_bytes(normals * 0.5 + 0.5)
    Image.fromarray(normal_bytes, mode="RGB").save(f"{path_stem}_normal.png")
    return albedo


def preview_tile(albedo, size):
    image = Image.fromarray(to_srgb_bytes(albedo), mode="RGB")
    return image.resize((size, size), Image.LANCZOS)
