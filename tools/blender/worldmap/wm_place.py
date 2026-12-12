
import numpy as np

import wm_city
import wm_net
from wm_geo import box, instance, merge
from wm_props import (borobudur, borobudur_icon, broadleaf, conifer, factory, factory_icon, harbour, harbour_icon, monas, monas_icon, palm,
                      smoke)


def bounds(hf):
    return hf.x[0], hf.x[-1], hf.y[0], hf.y[-1]


def candidate_grid(hf, rng, spacing):
    x0, x1, y0, y1 = bounds(hf)
    gx, gy = np.meshgrid(np.arange(x0, x1, spacing), np.arange(y0, y1, spacing))
    return (gx + rng.uniform(-0.45, 0.45, gx.shape) * spacing).ravel(), (gy + rng.uniform(-0.45, 0.45, gy.shape) * spacing).ravel()


def tree_parts(hf, rng, pc, shot, blocked):
    cfg = shot["trees"]
    x, y = candidate_grid(hf, rng, cfg["spacing"])
    land = hf.elev_at(x, y) > 0
    x, y = x[land], y[land]
    elev, forest, coast = hf.elev_at(x, y), hf.sample(hf.forest, x, y), hf.sample(hf.coast, x, y)
    free = ~blocked(x, y)
    keep = (rng.random(len(x)) < forest ** cfg["thin"]) & free
    palm_mask = (coast > -cfg["palm_coast_km"]) & (elev < 40) & (rng.random(len(x)) < cfg["palm_chance"]) & free & (hf.sample(hf.farm, x, y) < 0.5) & (hf.sample(hf.urban, x, y) < 0.2)
    pine_mask = keep & (elev > cfg["pine_elev"]) & ~palm_mask
    out = []
    for part, mask in ((broadleaf(pc), keep & ~pine_mask & ~palm_mask), (conifer(pc), pine_mask), (palm(pc), palm_mask)):
        n = int(mask.sum())
        if n:
            px, py = x[mask], y[mask]
            pos = np.stack([px, py, hf.z_at(px, py) - 0.02 * cfg["height"]], -1)
            h = cfg["height"] * rng.uniform(0.75, 1.3, n)
            scale = np.stack([h, h, h * rng.uniform(0.9, 1.2, n)], -1)
            out.append(instance(part, pos, rng.uniform(0, 6.28, n), scale, rng.uniform(0.82, 1.15, (n, 3))))
    return out


def farm_parts(hf, rng, pc, shot, blocked):
    cfg = shot["farms"]
    x, y, _, _ = wm_city.lattice(hf, cfg["pitch"], cfg["grid_yaw"])
    keep = (hf.sample(hf.farm, x, y) > 0.5) & (hf.elev_at(x, y) > 3) & ~blocked(x, y) & (hf.sample(hf.urban, x, y) < 0.25)
    x, y = x[keep], y[keep]
    if not len(x):
        return []
    zg = hf.z_at(x, y)
    top = np.round(zg / cfg["terrace"]) * cfg["terrace"] + cfg["thickness"]
    base = np.stack([x, y, zg - cfg["terrace"]], -1)
    height = top - base[:, 2]
    yaw = np.full(len(x), cfg["grid_yaw"])
    pitch = cfg["pitch"]
    out = [instance(box((0, 0, 0), 1, 1, 1, pc["dyke"]), base, yaw, np.stack([np.full(len(x), pitch * 1.0), np.full(len(x), pitch * 1.0), height], -1))]
    tones = ["paddy_green", "paddy_light", "paddy_gold", "paddy_brown", "paddy_water"]
    pick = rng.integers(0, len(tones), len(x))
    for i, tone in enumerate(tones):
        sel = pick == i
        if sel.any():
            lifted = base[sel] + [0, 0, 0.0]
            sc = np.stack([np.full(sel.sum(), pitch * 0.82), np.full(sel.sum(), pitch * 0.82), height[sel] + cfg["thickness"] * 0.5], -1)
            out.append(instance(box((0, 0, 0), 1, 1, 1, pc[tone]), lifted, yaw[sel], sc, rng.uniform(0.92, 1.08, (sel.sum(), 3))))
    return out


def landmark_parts(hf, rng, pc, shot, proj, cfg, world):
    full = {"monas": monas, "borobudur": borobudur, "factory": factory}
    icons = {"monas": monas_icon, "borobudur": borobudur_icon, "factory": factory_icon}
    builders = full if shot["draw"]["landmarks"] == "full" else icons
    out, spots = [], []
    for mark in cfg["landmarks"]:
        x, y = proj.xy(mark["lon"], mark["lat"])
        if mark["name"] not in world["landmarks"] or not hf.inside(x, y, shot["props_margin"]):
            continue
        z, scale = float(hf.z_at(x, y)), shot["landmark_scale"][mark["name"]]
        out.append(instance(builders[mark["name"]](pc), [(x, y, z - 0.02 * scale)], np.zeros(1), scale))
        spots.append((x, y, scale * 0.9))
        if mark["name"] == "factory" and shot["draw"]["smoke"]:
            out += factory_smoke(pc, cfg["factory_smoke"], (x, y, z), scale, shot["smoke_scale"]["factory"])
    return out, spots


def factory_smoke(pc, cfg, base, scale, puff_scale):
    out = []
    for i, (cx, cy) in enumerate(cfg["chimneys"]):
        top = (base[0] + cx * scale, base[1] + cy * scale, base[2] + cfg["top"] * scale)
        out.append(smoke(pc, top, cfg["puffs"], cfg["radius"] * scale * puff_scale, cfg["growth"], cfg["rise"] * scale * puff_scale, cfg["drift"], cfg["seed"] + i))
    return out


def harbour_parts(hf, pc, shot, proj, world):
    out, spots = [], []
    for item in world["harbours"]:
        x, y = proj.xy(item["lon"], item["lat"])
        if hf.inside(x, y, shot["props_margin"]):
            scale = shot["landmark_scale"]["harbour"]
            part = harbour(pc, item["piers"]) if shot["draw"]["landmarks"] == "full" else harbour_icon(pc)
            out.append(instance(part, [(x, y, 0.02 * scale)], np.zeros(1), scale))
            spots.append((x, y, scale * 0.9))
    return out, spots


def smoke_parts(hf, pc, shot, proj, cfg):
    out = []
    for item in cfg["smoke"]:
        x, y = proj.xy(item["lon"], item["lat"])
        if hf.inside(x, y, shot["props_margin"]):
            scale = shot["smoke_scale"][item["kind"]]
            base = (x, y, float(hf.z_at(x, y)) + item["lift"] * scale)
            out.append(smoke(pc, base, item["puffs"], item["radius"] * scale, item["growth"], item["rise"] * scale, item["drift"], item["seed"]))
    return out


def blocker(spots):
    def test(x, y):
        hit = np.zeros(np.shape(x), bool)
        for cx, cy, r in spots:
            hit |= np.hypot(x - cx, y - cy) < r
        return hit
    return test


def build_props(hf, pc, shot, proj, cfg, world):
    rng = np.random.default_rng(cfg["seed"])
    draw = shot["draw"]
    marks, mark_spots = landmark_parts(hf, rng, pc, shot, proj, cfg, world) if draw["landmarks"] else ([], [])
    ports, port_spots = harbour_parts(hf, pc, shot, proj, world) if draw["harbours"] else ([], [])
    blocked = blocker(mark_spots + port_spots)
    parts = marks + ports
    if draw["trees"]:
        parts += tree_parts(hf, rng, pc, shot, blocked)
    if draw["farms"]:
        parts += farm_parts(hf, rng, pc, shot, blocked)
    if draw["buildings"]:
        parts += wm_city.building_parts(hf, rng, pc, shot, world)
    if draw["smoke"]:
        parts += smoke_parts(hf, pc, shot, proj, cfg)
    if draw["networks"]:
        parts += wm_net.network_parts(hf, proj, pc, shot, world)
    if draw["dyke"]:
        parts += wm_net.dyke_parts(hf, proj, pc, shot, world)
    return merge(parts) if parts else None
