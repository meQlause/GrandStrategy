import numpy as np

import ev_fx
import ev_util
from ev_util import ramp, smooth
from wm_field import fbm


def prepare(stage):
    cv, hf = stage.canvas, stage.hf
    stage.urban = hf.sample(hf.urban, cv.X, cv.Y).astype(np.float32)
    stage.forest = hf.sample(hf.forest, cv.X, cv.Y).astype(np.float32)
    stage.coast = hf.sample(hf.coast, cv.X, cv.Y).astype(np.float32)
    stage.noise = fbm(cv.X.shape, stage.ev["noise_cells"], stage.ev["noise_seed"]).astype(np.float32)


def dist(stage, c):
    return np.hypot(stage.canvas.X - c[0], stage.canvas.Y - c[1])


def inside(stage, d, r, soft=1.0):
    return np.clip((r - d) / soft, 0, 1).astype(np.float32)


def footprint(stage, d, r):
    return np.clip(stage.urban * 4.0, 0, 1) * inside(stage, d, r)


def nuke(stage, c, years, cfg):
    cv = stage.canvas
    d = dist(stage, c)
    char, dead = np.exp(-years / cfg["tau_char"]), np.exp(-years / cfg["tau_dead"])
    cv.flat(inside(stage, d, cfg["scorch"], 4.0) * (1 - inside(stage, d, cfg["city"], 3.0)), stage.color("scorch"), 0.5 * char)
    cv.flat(stage.forest * inside(stage, d, cfg["forest"], 5.0), stage.color("dead"), 0.8 * dead)
    cv.flat(footprint(stage, d, cfg["city"] + 2), stage.color("char"), 0.9 * char)
    cv.hatch(footprint(stage, d, cfg["city"] + 2), stage.color("ink"), 0.7 * char, cfg["pitch"] * 0.8, cfg["pitch"] * 0.25, 45.0)
    excl = cfg["exclusion"] * np.exp(-years / cfg["tau_excl"])
    if excl > 1.0:
        zone = inside(stage, d, excl, 1.5)
        cv.flat(zone, stage.color("fallout"), 0.22)
        cv.hatch(zone, stage.color("fallout"), 0.85, cfg["pitch"], cfg["pitch"] * 0.35, 35.0)
        cv.ring(c, excl, cfg["pitch"] * 0.3, stage.color("ink"), 0.9)
        cv.line([(c[0] + excl * np.cos(a), c[1] + excl * np.sin(a)) for a in np.linspace(0, 6.3, 80)], cfg["pitch"] * 0.25, stage.color("fallout"), 0.9, dash=(cfg["pitch"], cfg["pitch"]))


def regrowth(stage, c, years, cfg):
    cv = stage.canvas
    d = dist(stage, c)
    k = smooth(ramp(years, cfg["regrow"][0], cfg["regrow"][1]))
    edge = cfg["forest"] * (1 - k)
    cv.flat(stage.forest * inside(stage, d, cfg["forest"], 5.0) * (d > edge), stage.color("regrow"), 0.75 * k)


def rebuild(stage, c, years, cfg):
    d = dist(stage, c)
    k = smooth(ramp(years, cfg["rebuild"][0], cfg["rebuild"][1]))
    if k <= 0:
        return
    cell = cfg["cell"]
    n = int(cfg["city"] / cell)
    for i in range(-n, n + 1):
        for j in range(-n, n + 1):
            p = (c[0] + i * cell, c[1] + j * cell)
            if np.hypot(i * cell, j * cell) < cfg["city"] and stage.urban_at(*p) > 0.2 and (hash((i, j, 7)) % 100) / 100 < k:
                h = cfg["block_height"] * (0.4 + (hash((i, j)) % 60) / 100) * smooth(ramp(k * 3, 0, 1))
                stage.solids.prism((p[0], p[1], stage.ground(*p)), [(cell * .35, cell * .35), (-cell * .35, cell * .35), (-cell * .35, -cell * .35), (cell * .35, -cell * .35)], h, 0.35, (*stage.color("paper"), 1.0), outline=cell * 0.06)


def fire(stage, c, years, cfg):
    cv = stage.canvas
    d = dist(stage, c)
    burn = np.clip((stage.noise - 0.42) * 6, 0, 1) * inside(stage, d, cfg["radius"], 6.0) * np.clip(stage.forest * 3 + 0.25, 0, 1)
    cv.flat(burn, stage.color("burnt"), 0.8)
    cv.hatch(burn, stage.color("ink"), 0.5, 3.0, 1.0, -45.0)
    edge = np.clip(burn * (1 - burn) * 4, 0, 1)
    cv.flat(edge * 0.5, stage.color("fire"), 0.7)


def ash(stage, c, years, cfg):
    cv = stage.canvas
    wind = np.array(cfg["wind"], float)
    wind /= np.hypot(*wind)
    px, py = cv.X - c[0], cv.Y - c[1]
    s, n = px * wind[0] + py * wind[1], px * wind[1] - py * wind[0]
    half = cfg["width"] * (0.2 + 0.8 * np.clip(s / cfg["length"], 0, 1) ** 0.6)
    cover = ((s > -3) & (s < cfg["length"]) & (np.abs(n) < half)).astype(np.float32)
    soft = cv.blur(cover, 3.0)
    dens = np.clip(1 - s / cfg["length"], 0.2, 1) * (0.7 + 0.3 * stage.noise)
    cv.flat(soft * dens, stage.color("ash"), 0.75)
    cv.hatch(soft * dens, stage.color("ink"), 0.35, 2.0, 0.6, 20.0)


def flood(stage, c, years, cfg):
    cv = stage.canvas
    land = stage.coast < 0
    band = land & (stage.coast > -cfg["reach"] * (0.6 + 0.8 * stage.noise))
    mask = cv.blur(band.astype(np.float32), 1.5) * inside(stage, dist(stage, c), cfg["radius"], 8.0)
    cv.flat(mask, stage.color("mud"), 0.8)
    cv.hatch(mask, stage.color("ink"), 0.45, 2.0, 0.6, 10.0)
    wrecks = (mask > 0.5) & (stage.urban > 0.2) & (stage.noise > 0.5)
    cv.flat(wrecks.astype(np.float32), stage.color("char"), 0.8)


def war(stage, c, years, cfg):
    cv = stage.canvas
    d = dist(stage, c)
    patch = np.clip((stage.noise - 0.4) * 5, 0, 1) * footprint(stage, d, cfg["radius"])
    cv.flat(patch, stage.color("ruin"), 0.7)
    cv.hatch(patch, stage.color("ink"), 0.8, 2.6, 0.9, 45.0)
    cv.hatch(patch, stage.color("ink"), 0.6, 2.6, 0.9, -45.0)


KINDS = {"nuke": nuke, "fire": fire, "ash": ash, "flood": flood, "war": war}


def lights_mask(stage, c, ev):
    d = dist(stage, c)
    return 1.0 - inside(stage, d, ev["params"].get("city", ev["params"].get("radius", 0.0)) * ev["dark_scale"], 3.0)
