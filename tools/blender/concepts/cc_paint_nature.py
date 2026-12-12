import numpy as np

from cc_np import F32, fbm, grid_coords, hash01, hex_rgb, lerp, smoothstep

COVER_KEYS = ("grass", "crop", "broadleaf", "needle", "shrub", "bare", "wetland", "snow")


def water_masks(big, scale):
    land = np.clip(big["coast"] * scale + 0.5, 0.0, 1.0)
    lake = np.clip(big["lake"] * scale + 0.5, 0.0, 1.0) * land
    return land, lake


def sea_colour(big, sea):
    depth = np.clip(big["sea_dist"] / 48.0, 0.0, 1.0) ** 0.55
    bathy = np.clip(-big["height"] / 3500.0, 0.0, 1.0)
    t = np.clip(0.7 * depth + 0.5 * bathy, 0.0, 1.0)
    col = lerp(np.broadcast_to(hex_rgb(sea["shallow"]), t.shape + (3,)), hex_rgb(sea["mid"]), smoothstep(0.0, 0.4, t))
    col = lerp(col, hex_rgb(sea["deep"]), smoothstep(0.35, 1.0, t))
    swell = fbm(t.shape, 96, 5, 3) - 0.5
    return col * (1.0 + sea.get("swell", 0.06) * swell)[..., None], t


def ripples(shape, depth_t, sea):
    yy, xx = grid_coords(shape)
    cw, ch = 9.0, 5.0
    cy = np.floor(yy / ch)
    cx = np.floor(xx / cw + 0.5 * (cy % 2))
    jx, jy = hash01(cx, cy, 3), hash01(cx, cy, 4)
    lx = xx / cw + 0.5 * (cy % 2) - cx - (0.3 + 0.4 * jx)
    ly = yy / ch - cy - (0.3 + 0.4 * jy)
    arc = (ly * ch + 0.35 * (lx * cw) ** 2 / 4.0)
    dash = (1.0 - smoothstep(0.35, 0.8, np.abs(arc))) * (1.0 - smoothstep(1.4, 2.2, np.abs(lx * cw)))
    keep = hash01(cx, cy, 6) < sea.get("ripple_density", 0.35)
    fade = smoothstep(0.03, 0.15, depth_t) * (1.0 - smoothstep(0.75, 1.0, depth_t) * 0.6)
    return dash * keep * fade


def foam(big, scale):
    dsea = -big["coast"]
    line = (1.0 - smoothstep(0.2, 0.75, dsea)) * smoothstep(-0.25, 0.05, dsea)
    broken = fbm(dsea.shape, 14, 21, 2)
    band = np.exp(-((dsea - 1.7) / 0.32) ** 2) * smoothstep(0.45, 0.6, broken)
    band2 = np.exp(-((dsea - 3.2) / 0.3) ** 2) * smoothstep(0.55, 0.68, broken) * 0.6
    glow = (1.0 - smoothstep(0.0, 3.0, dsea)) * (dsea > 0)
    return line, np.maximum(band, band2), glow


def paint_sea(big, style, scale):
    sea = style["sea"]
    col, depth_t = sea_colour(big, sea)
    line, band, glow = foam(big, scale)
    col = lerp(col, hex_rgb(sea["shallow"]), glow * sea.get("shore_glow", 0.5))
    col = lerp(col, hex_rgb(sea["ripple"]), ripples(depth_t.shape, depth_t, sea) * sea.get("ripple_amt", 0.35))
    col = lerp(col, hex_rgb(sea["foam"]), band * sea.get("foam_band", 0.55))
    return lerp(col, hex_rgb(sea["foam"]), line * sea.get("foam_line", 0.85))


def biome_colour(big, land_pal):
    total = np.zeros(big["grass"].shape, F32) + 1e-3
    col = np.zeros(big["grass"].shape + (3,), F32)
    for key in COVER_KEYS:
        weight = big[key]
        col += weight[..., None] * hex_rgb(land_pal[key])
        total += weight
    col = col / total[..., None]
    empty = 1.0 - np.clip(total * 2.0, 0.0, 1.0)
    return lerp(col, hex_rgb(land_pal["grass"]), empty)


def land_base(big, style):
    land_pal = style["land"]
    col = biome_colour(big, land_pal)
    tint = big["tint"]
    tint_n = tint * (col.mean(axis=2) / (tint.mean(axis=2) + 0.02))[..., None]
    col = lerp(col, np.clip(tint_n, 0.0, 1.0), land_pal.get("tint_mix", 0.1))
    col = lerp(col, hex_rgb(land_pal["high"]), smoothstep(250.0, 1500.0, big["height"]) * 0.7)
    col = lerp(col, hex_rgb(land_pal["rock"]), smoothstep(0.3, 0.7, big["slope"]) * 0.6)
    patches = fbm(big["height"].shape, 64, 9, 3) - 0.5
    return col * (1.0 + land_pal.get("patch_var", 0.08) * patches)[..., None]


def canopy(shape, density, cell, seed):
    yy, xx = grid_coords(shape)
    cx, cy = np.floor(xx / cell), np.floor(yy / cell)
    jx = 0.3 + 0.4 * hash01(cx, cy, seed)
    jy = 0.3 + 0.4 * hash01(cx, cy, seed + 1)
    lx, ly = (xx / cell - cx - jx) * cell, (yy / cell - cy - jy) * cell
    radius = cell * (0.36 + 0.1 * hash01(cx, cy, seed + 2))
    present = hash01(cx, cy, seed + 3) < density
    dot = (1.0 - smoothstep(radius - 0.6, radius + 0.2, np.hypot(lx, ly))) * present
    shade = (1.0 - smoothstep(radius - 0.6, radius + 0.2, np.hypot(lx - 0.7, ly - 0.7))) * present
    return dot, shade


def paint_forest(col, big, style):
    pal = style["canopy"]
    forest = np.clip((big["broadleaf"] + big["needle"]) * 1.2, 0.0, 1.0)
    forest = forest * (1.0 - style.get("forest_thin", 0.7) * big["influence"])
    floor = smoothstep(0.12, 0.55, forest)
    col = lerp(col, hex_rgb(pal["floor"]), floor * 0.9)
    dot, shade = canopy(forest.shape, forest * 1.15, pal.get("cell", 3.2), 31)
    col = lerp(col, hex_rgb(pal["shadow"]), np.clip(shade - dot, 0.0, 1.0) * 0.8)
    return lerp(col, hex_rgb(pal["dot"]), dot * 0.9)


def paint_relief(col, big, style):
    shade = style["shade"]
    s = big["swiss"] * shade["gain"] + big["sun"] * shade.get("sun_gain", 0.0)
    lit = np.clip(s, 0.0, 1.0) * shade["light_amt"]
    dark = np.clip(-s, 0.0, 1.0) * shade["dark_amt"]
    col = lerp(col, hex_rgb(shade["light"]), lit)
    col = lerp(col, col * hex_rgb(shade["dark"]) * 1.3, dark)
    return col * (shade.get("ao_floor", 0.8) + (1 - shade.get("ao_floor", 0.8)) * big["ao"])[..., None]
