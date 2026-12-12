import math
from pathlib import Path

import numpy as np
from PIL import Image


def periodic_fbm(size: int, octaves: list, seed: int) -> np.ndarray:
    rng = np.random.default_rng(seed)
    y = np.linspace(0.0, 2.0 * math.pi, size, endpoint=False)
    x = np.linspace(0.0, 2.0 * math.pi, size, endpoint=False)
    xg, yg = np.meshgrid(x, y)
    acc = np.zeros((size, size), dtype=np.float64)
    for freq, amp, count in octaves:
        for _ in range(count):
            kx = int(rng.integers(-freq, freq + 1))
            ky = int(rng.integers(-freq, freq + 1))
            if kx == 0 and ky == 0:
                kx = freq
            phase = float(rng.uniform(0.0, 2.0 * math.pi))
            acc += amp * np.sin(kx * xg + ky * yg + phase) / math.sqrt(count)
    acc -= acc.min()
    acc /= max(acc.max(), 1e-6)
    return acc


def build_water_normal(size: int = 512) -> Image.Image:
    h = periodic_fbm(
        size,
        [(3, 1.0, 10), (6, 0.55, 14), (12, 0.28, 18), (24, 0.14, 22)],
        seed=42,
    )
    dx = (np.roll(h, -1, axis=1) - np.roll(h, 1, axis=1)) * 4.5
    dy = (np.roll(h, -1, axis=0) - np.roll(h, 1, axis=0)) * 4.5
    dz = np.ones_like(h)
    inv_len = 1.0 / np.sqrt(dx * dx + dy * dy + dz * dz)
    nx = (-dx * inv_len) * 0.5 + 0.5
    ny = (-dy * inv_len) * 0.5 + 0.5
    nz = (dz * inv_len) * 0.5 + 0.5
    rgb = np.stack([nx, ny, nz], axis=-1)
    return Image.fromarray(np.clip(rgb * 255.0, 0, 255).astype(np.uint8), mode="RGB")


def build_foam_noise(size: int = 512) -> Image.Image:
    rng = np.random.default_rng(108)
    n_pts = 48
    pts = rng.uniform(0.0, 1.0, size=(n_pts, 2))
    u = np.linspace(0.0, 1.0, size, endpoint=False)
    ug, vg = np.meshgrid(u, u)
    d1 = np.full((size, size), 10.0, dtype=np.float64)
    d2 = np.full((size, size), 10.0, dtype=np.float64)
    for px, py in pts:
        dx = np.abs(ug - px)
        dx = np.minimum(dx, 1.0 - dx)
        dy = np.abs(vg - py)
        dy = np.minimum(dy, 1.0 - dy)
        dist = np.sqrt(dx * dx + dy * dy)
        closer = dist < d1
        d2 = np.where(closer, d1, np.minimum(d2, dist))
        d1 = np.where(closer, dist, d1)
    edge = 1.0 - np.clip((d2 - d1) * 14.0, 0.0, 1.0)
    fbm = periodic_fbm(size, [(4, 1.0, 8), (10, 0.5, 12), (20, 0.25, 14)], seed=77)
    foam = np.clip(edge * 0.62 + fbm * 0.55 - 0.12, 0.0, 1.0)
    return Image.fromarray((foam * 255.0).astype(np.uint8), mode="L")


def main():
    out_dir = Path("unity/Assets/Resources/Map")
    out_dir.mkdir(parents=True, exist_ok=True)
    build_water_normal(512).save(out_dir / "water_normal.png")
    build_foam_noise(512).save(out_dir / "water_foam_noise.png")
    print(f"Generated custom seamless water_normal.png & water_foam_noise.png in {out_dir}.")


if __name__ == "__main__":
    main()
