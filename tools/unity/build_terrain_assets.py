import json
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter
from scipy.ndimage import gaussian_filter

sys.path.insert(0, str(Path("tools/blender/worldmap").resolve()))
from world_proj import EqualEarth

TEX_W, TEX_H = 2048, 1024
SENSOR_W = 36.0


def make_blender_camera(view_cfg, proj):
    cam = view_cfg["camera"]
    ren = view_cfg["render"]
    cx, cy = proj.xy(cam["lon"], cam["lat"])
    aspect = ren["width"] / ren["height"]
    focal = float(cam["focal"])
    tan_hx = (SENSOR_W * 0.5) / focal
    tan_hy = tan_hx / aspect
    dist = cam["width_km"] / (2.0 * tan_hx)
    tilt = math.radians(cam["tilt"])
    cos_t = math.cos(tilt)
    sin_t = math.sin(tilt)
    cam_pos = (cx, cy - sin_t * dist, cos_t * dist)

    def unproject_z0(u_grid, v_grid):
        ndc_x = (u_grid - 0.5) * 2.0 * tan_hx
        ndc_y = (0.5 - v_grid) * 2.0 * tan_hy
        dir_x = ndc_x
        dir_y = cos_t * ndc_y + sin_t
        dir_z = sin_t * ndc_y - cos_t
        t = -cam_pos[2] / dir_z
        return cam_pos[0] + dir_x * t, cam_pos[1] + dir_y * t

    return unproject_z0


def periodic_noise(size: int, octaves: list, seed: int) -> np.ndarray:
    rng = np.random.default_rng(seed)
    axis = np.linspace(0.0, 2.0 * math.pi, size, endpoint=False)
    xg, yg = np.meshgrid(axis, axis)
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


def warped_voronoi(size: int, grid: int, seed: int, warp: np.ndarray):
    rng = np.random.default_rng(seed)
    cell = size / grid
    points = (np.stack(np.meshgrid(np.arange(grid), np.arange(grid)), axis=-1) + rng.random((grid, grid, 2))) * cell
    axis = np.arange(size, dtype=np.float64) + 0.5
    xg, yg = np.meshgrid(axis, axis)
    xg = (xg + (warp - 0.5) * cell * 1.6) % size
    yg = (yg + (np.roll(warp, size // 3, axis=1) - 0.5) * cell * 1.6) % size
    gx = (xg // cell).astype(np.int64)
    gy = (yg // cell).astype(np.int64)
    best = np.full((size, size), 1e18)
    second = np.full((size, size), 1e18)
    best_id = np.zeros((size, size), dtype=np.int64)
    for dy in range(-1, 2):
        for dx in range(-1, 2):
            cx = (gx + dx) % grid
            cy = (gy + dy) % grid
            px = points[cy, cx, 0] + (gx + dx - cx) * cell
            py = points[cy, cx, 1] + (gy + dy - cy) * cell
            dist = np.hypot(xg - px, yg - py)
            closer = dist < best
            second = np.where(closer, best, np.minimum(second, dist))
            best_id = np.where(closer, cy * grid + cx, best_id)
            best = np.where(closer, dist, best)
    return best_id, second - best


def patch_texture(size: int, grid: int, seed: int, base: tuple, spread: float, noise: np.ndarray, edge: float):
    rng = np.random.default_rng(seed)
    cell_shift = rng.uniform(-1.0, 1.0, (grid * grid, 3)) * 0.3
    cell_shift += rng.uniform(-1.0, 1.0, (grid * grid, 1)) * np.array([1.0, 0.95, 0.7])
    best_id, margin = warped_voronoi(size, grid, seed, noise)
    shift = cell_shift[best_id] * spread
    soft_edge = 1.0 - 0.07 * edge * (1.0 - np.clip(margin / (size / grid * 0.12), 0.0, 1.0))
    grain = (noise[:, :, None] - 0.5) * spread * 0.9
    rgb = (np.array(base) + shift + grain) * soft_edge[:, :, None]
    return np.clip(rgb, 0.0, 1.0)


def country_blurs(ids: np.ndarray, sigma: float):
    pad = int(sigma * 4)
    for country in np.unique(ids[ids > 0]):
        rows, cols = np.nonzero(ids == country)
        y0, y1 = max(rows.min() - pad, 0), min(rows.max() + pad + 1, ids.shape[0])
        x0, x1 = max(cols.min() - pad, 0), min(cols.max() + pad + 1, ids.shape[1])
        crop = (ids[y0:y1, x0:x1] == country).astype(np.float32)
        yield int(country), (slice(y0, y1), slice(x0, x1)), gaussian_filter(crop, sigma=sigma)


def top_two_blurs(ids: np.ndarray, sigma: float):
    best = np.zeros(ids.shape, dtype=np.float32)
    second = np.zeros(ids.shape, dtype=np.float32)
    best_id = np.zeros(ids.shape, dtype=np.int32)
    second_id = np.zeros(ids.shape, dtype=np.int32)
    for country, window, blur in country_blurs(ids, sigma):
        cur_best, cur_second = best[window], second[window]
        cur_best_id, cur_second_id = best_id[window], second_id[window]
        beats_best = blur > cur_best
        beats_second = ~beats_best & (blur > cur_second)
        second[window] = np.where(beats_best, cur_best, np.where(beats_second, blur, cur_second))
        second_id[window] = np.where(beats_best, cur_best_id, np.where(beats_second, country, cur_second_id))
        best[window] = np.where(beats_best, blur, cur_best)
        best_id[window] = np.where(beats_best, country, cur_best_id)
    return best, second, best_id, second_id


def build_border_field(out_dir: Path, scale: int = 2, sigma: float = 3.5, reach: float = 0.35):
    id_arr = np.asarray(Image.open(out_dir / "world_z0_id.png").convert("RGB"), dtype=np.int32)
    ids = id_arr[:, :, 0] + id_arr[:, :, 1] * 256
    ids = np.repeat(np.repeat(ids, scale, axis=0), scale, axis=1)
    best, second, best_id, second_id = top_two_blurs(ids, sigma)
    sign = np.where(best_id < second_id, 1.0, -1.0)
    signed = np.clip(sign * (best - second) / reach, -1.0, 1.0)
    unsigned = np.abs(signed)
    field = np.zeros(ids.shape + (3,), dtype=np.uint8)
    field[:, :, 0] = np.round((signed * 0.5 + 0.5) * 255.0).astype(np.uint8)
    field[:, :, 1] = np.round(unsigned * 255.0).astype(np.uint8)
    Image.fromarray(field, mode="RGB").save(out_dir / "world_z0_border.png")


def build_detail_textures(out_dir: Path, size: int = 512):
    n1 = periodic_noise(size, [(4, 1.0, 10), (10, 0.6, 14), (24, 0.35, 18), (48, 0.2, 20)], seed=11)
    n2 = periodic_noise(size, [(6, 1.0, 10), (16, 0.5, 14), (36, 0.28, 16)], seed=22)

    forest_rgb = np.zeros((size, size, 3), dtype=np.float64)
    forest_rgb[:, :, 0] = 0.24 + 0.14 * n1 + 0.06 * n2
    forest_rgb[:, :, 1] = 0.44 + 0.18 * n1 + 0.08 * n2
    forest_rgb[:, :, 2] = 0.22 + 0.10 * n1
    Image.fromarray(np.clip(forest_rgb * 255, 0, 255).astype(np.uint8), mode="RGB").save(
        out_dir / "detail_forest.png"
    )

    farm_rgb = patch_texture(size, 9, 33, (0.575, 0.655, 0.395), 0.075, n2, 0.7)
    Image.fromarray((farm_rgb * 255).astype(np.uint8), mode="RGB").save(out_dir / "detail_farm.png")

    rock_rgb = np.zeros((size, size, 3), dtype=np.float64)
    rock_rgb[:, :, 0] = 0.68 + 0.16 * n1 + 0.08 * n2
    rock_rgb[:, :, 1] = 0.61 + 0.15 * n1 + 0.07 * n2
    rock_rgb[:, :, 2] = 0.46 + 0.12 * n1 + 0.05 * n2
    Image.fromarray(np.clip(rock_rgb * 255, 0, 255).astype(np.uint8), mode="RGB").save(
        out_dir / "detail_rock_desert.png"
    )

    urb_rgb = patch_texture(size, 16, 44, (0.665, 0.615, 0.525), 0.05, n1, 0.5)
    Image.fromarray((urb_rgb * 255).astype(np.uint8), mode="RGB").save(out_dir / "detail_urban.png")


def main():
    out_dir = Path("unity/Assets/Resources/Map")
    world_cfg = json.loads(Path("tools/blender/worldmap/world.json").read_text(encoding="utf-8"))
    view_cfg = world_cfg["views"]["world_z0"]
    proj = EqualEarth(view_cfg["lon0"])
    unproject_z0 = make_blender_camera(view_cfg, proj)

    npz = np.load("art/worldmap_world/work/world_z0_fields.npz")
    x_arr = np.asarray(npz["x"], dtype=np.float32)
    y_arr = np.asarray(npz["y"], dtype=np.float32)
    flip = y_arr[0] > y_arr[-1]
    if flip:
        y_arr = y_arr[::-1]

    def load_field(key: str) -> np.ndarray:
        arr = np.asarray(npz[key], dtype=np.float32)
        return np.flipud(arr) if flip else arr

    elev_src = load_field("elev")
    forest_src = load_field("forest")
    desert_src = load_field("desert")
    urban_src = load_field("urban")
    ice_src = load_field("ice")

    us = (np.arange(TEX_W, dtype=np.float32) + 0.5) / TEX_W
    vs = (np.arange(TEX_H, dtype=np.float32) + 0.5) / TEX_H
    ug, vg = np.meshgrid(us, vs)
    wx, wy = unproject_z0(ug, vg)
    ix = np.interp(wx, x_arr, np.arange(len(x_arr), dtype=np.float32), left=-1, right=-1)
    iy = np.interp(wy, y_arr, np.arange(len(y_arr), dtype=np.float32), left=-1, right=-1)
    valid = (ix >= 0) & (iy >= 0)
    xi = np.clip(np.round(ix[valid]).astype(np.int32), 0, len(x_arr) - 1)
    yi = np.clip(np.round(iy[valid]).astype(np.int32), 0, len(y_arr) - 1)

    def sample_map(src: np.ndarray, default_val: float = 0.0) -> np.ndarray:
        out = np.full((TEX_H, TEX_W), default_val, dtype=np.float32)
        out[valid] = src[yi, xi]
        return out

    sampled_elev = sample_map(elev_src, -2000.0)
    sampled_forest = np.clip(sample_map(forest_src, 0.0), 0.0, 1.0)
    sampled_desert = np.clip(sample_map(desert_src, 0.0), 0.0, 1.0)
    sampled_urban = np.clip(sample_map(urban_src, 0.0), 0.0, 1.0)
    sampled_ice = np.clip(sample_map(ice_src, 0.0), 0.0, 1.0)

    id_img = Image.open(out_dir / "world_z0_id.png").convert("RGB")
    id_arr = np.asarray(id_img, dtype=np.uint8)
    is_land = ((id_arr[:, :, 0] > 0) | (id_arr[:, :, 1] > 0)).astype(np.float32)

    land_h = np.power(np.clip(sampled_elev, 0.0, 5500.0) / 5500.0, 0.58)
    land_h_smooth = (
        np.asarray(
            Image.fromarray((land_h * 255.0).astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=3.0)),
            dtype=np.float32,
        )
        / 255.0
    )
    land_mask_smooth = (
        np.asarray(
            Image.fromarray((is_land * 255.0).astype(np.uint8), mode="L").filter(ImageFilter.GaussianBlur(radius=1.5)),
            dtype=np.float32,
        )
        / 255.0
    )

    sculpted = land_mask_smooth * (0.44 + 0.56 * land_h_smooth)
    Image.fromarray(np.clip(sculpted * 255.0, 0, 255).astype(np.uint8), mode="L").save(
        out_dir / "world_z0_sculpt.png"
    )

    dx = (np.roll(land_h_smooth, -1, axis=1) - np.roll(land_h_smooth, 1, axis=1)) * 14.0 * land_mask_smooth
    dy = (np.roll(land_h_smooth, -1, axis=0) - np.roll(land_h_smooth, 1, axis=0)) * 14.0 * land_mask_smooth
    dz = np.ones_like(dx)
    inv = 1.0 / np.sqrt(dx * dx + dy * dy + dz * dz)
    n_rgb = np.stack([(-dx * inv) * 0.5 + 0.5, (-dy * inv) * 0.5 + 0.5, (dz * inv) * 0.5 + 0.5], axis=-1)
    Image.fromarray(np.clip(n_rgb * 255.0, 0, 255).astype(np.uint8), mode="RGB").save(
        out_dir / "world_z0_normal.png"
    )

    mount_ice = np.clip(sampled_ice + np.clip((sampled_elev - 1800.0) / 3000.0, 0.0, 1.0), 0.0, 1.0)
    biomes = np.zeros((TEX_H, TEX_W, 4), dtype=np.uint8)
    biomes[:, :, 0] = np.clip(sampled_forest * is_land * 255.0, 0, 255).astype(np.uint8)
    biomes[:, :, 1] = np.clip(sampled_desert * is_land * 255.0, 0, 255).astype(np.uint8)
    biomes[:, :, 2] = np.clip(sampled_urban * is_land * 255.0, 0, 255).astype(np.uint8)
    biomes[:, :, 3] = np.clip(mount_ice * is_land * 255.0, 0, 255).astype(np.uint8)
    Image.fromarray(biomes, mode="RGBA").save(out_dir / "world_z0_biomes.png")

    eroded_land = (
        np.asarray(
            Image.fromarray((is_land * 255.0).astype(np.uint8), mode="L").filter(ImageFilter.MinFilter(size=3)),
            dtype=np.float32,
        )
        > 200.0
    )
    forests = []
    step_y, step_x = 12, 13
    rng = np.random.default_rng(2026)
    for py in range(10, TEX_H - 10, step_y):
        for px in range(10, TEX_W - 10, step_x):
            jy = min(TEX_H - 4, max(4, py + int(rng.integers(-4, 5))))
            jx = min(TEX_W - 4, max(4, px + int(rng.integers(-4, 5))))
            if not eroded_land[jy, jx]:
                continue
            f_val = float(sampled_forest[jy, jx])
            if f_val < 0.26 or float(sampled_urban[jy, jx]) > 0.42:
                continue
            lat_approx = (0.5 - jy / TEX_H) * 160.0
            el_m = float(sampled_elev[jy, jx])
            kind = 0 if abs(lat_approx) < 22.0 else (2 if (abs(lat_approx) > 48.0 or el_m > 1300.0) else 1)
            forests.append(
                {
                    "uvX": round(jx / TEX_W, 4),
                    "uvY": round(1.0 - jy / TEX_H, 4),
                    "kind": kind,
                    "density": round(f_val, 2),
                }
            )
    (out_dir / "world_forests.json").write_text(json.dumps({"forests": forests}, indent=2), encoding="utf-8")

    build_detail_textures(out_dir, 512)
    build_border_field(out_dir)
    print(f"Built world_z0_biomes.png, 4 HD detail textures, and {len(forests)} land-verified forest clusters.")


if __name__ == "__main__":
    main()
