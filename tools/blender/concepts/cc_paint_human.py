import numpy as np

from cc_np import F32, blur, fbm, grid_coords, hash01, hex_rgb, lerp, resize, smoothstep


def field_cells(shape, cell_w, cell_h):
    yy, xx = grid_coords(shape)
    wx = xx + (fbm(shape, 48, 41, 2) - 0.5) * 22.0
    wy = yy + (fbm(shape, 48, 42, 2) - 0.5) * 22.0
    block = 56.0
    bx, by = np.floor(wx / block), np.floor(wy / block)
    angle = hash01(bx, by, 7) * np.pi
    lx, ly = wx - bx * block, wy - by * block
    rx = lx * np.cos(angle) + ly * np.sin(angle)
    ry = -lx * np.sin(angle) + ly * np.cos(angle)
    fy = np.floor(ry / cell_h)
    shift = 0.5 * (fy % 2)
    fx = np.floor(rx / cell_w + shift)
    edge_x = np.abs(((rx / cell_w + shift) % 1.0) - 0.5) * cell_w
    edge_y = np.abs(((ry / cell_h) % 1.0) - 0.5) * cell_h
    hedge = np.maximum(smoothstep(cell_w / 2 - 0.9, cell_w / 2 - 0.2, edge_x),
                       smoothstep(cell_h / 2 - 0.9, cell_h / 2 - 0.2, edge_y))
    return fx + bx * 131.0, fy + by * 977.0, hedge


def paint_fields(col, big, style):
    pal = style["fields"]
    strength = big["crop"] * (pal["base"] + pal["boost"] * big["influence"])
    strength = np.clip(strength * 1.3, 0.0, 1.0)
    ix, iy, hedge = field_cells(strength.shape, pal["cell_w"], pal["cell_h"])
    pick = hash01(ix, iy, 11)
    colours = np.stack([hex_rgb(c) for c in pal["colours"]])
    patch = colours[np.minimum((pick * len(colours)).astype(np.int32), len(colours) - 1)]
    patch = lerp(patch, col, pal.get("blend_base", 0.15))
    covered = (hash01(ix, iy, 12) < strength).astype(F32) * smoothstep(0.05, 0.25, strength)
    col = lerp(col, patch, covered * pal.get("amount", 0.9))
    return lerp(col, hex_rgb(pal["hedge"]), hedge * covered * pal.get("hedge_amt", 0.45))


def urban_masks(big):
    town = np.maximum(smoothstep(0.7, 0.85, big["urban"]), smoothstep(0.35, 0.6, big["built"]))
    core = np.maximum(smoothstep(0.72, 0.95, big["urban"]), smoothstep(0.35, 0.6, big["built"]))
    return town, core


def roof_blocks(shape, cell, roofs, seed):
    yy, xx = grid_coords(shape)
    cx, cy = np.floor(xx / cell), np.floor(yy / cell)
    pick = hash01(cx, cy, seed)
    colours = np.stack([hex_rgb(c) for c in roofs])
    blocks = colours[np.minimum((pick * len(colours)).astype(np.int32), len(colours) - 1)]
    gap = np.maximum(np.abs(xx / cell - cx - 0.5), np.abs(yy / cell - cy - 0.5))
    street = smoothstep(0.28, 0.42, gap)
    return blocks, street, hash01(cx, cy, seed + 1)


def paint_urban(col, big, style):
    pal = style["urban"]
    town, core = urban_masks(big)
    blocks, street, chance = roof_blocks(town.shape, pal.get("cell", 2.4), pal["roofs"], 51)
    blocks = lerp(blocks, hex_rgb(pal["street"]), np.maximum(street, (1.0 - core) * pal.get("village_fade", 0.5)))
    cover = town * (chance < 0.35 + 0.65 * core)
    col = lerp(col, hex_rgb(pal["street"]), town * pal.get("ground", 0.35))
    col = lerp(col, blocks, cover)
    glow = pal.get("glow_amt", 0.0)
    if glow > 0:
        halo = np.clip(blur(np.maximum(core, town * 0.5), pal.get("glow_px", 9)) * 2.2, 0.0, 1.0) * glow
        col = 1.0 - (1.0 - col) * (1.0 - hex_rgb(pal["glow"]) * halo[..., None])
    return col


def political(col, big, style, colour_index):
    pol = style["political"]
    palette = np.stack([hex_rgb(c) for c in pol["palette"]])
    lut = np.zeros((int(big["ids"].max()) + 1, 3), F32)
    for index, slot in colour_index.items():
        lut[index] = palette[slot % len(palette)]
    pcol = lut[big["ids"]]
    has = (big["ids"] > 0).astype(F32)
    band = (1.0 - smoothstep(0.0, pol.get("band_px", 3.0), np.abs(big["border"]))) * has
    col = lerp(col, pcol, has * pol["fill_amt"])
    return lerp(col, pcol, band * pol["band_amt"])


def lines(col, big, style, land, lake):
    ink = style["ink"]
    river = (1.0 - smoothstep(0.15, 0.4, big["river"])) * land * (1.0 - lake)
    col = lerp(col, hex_rgb(ink["river"]), river * ink.get("river_amt", 0.8))
    col = lerp(col, hex_rgb(style["sea"]["shallow"]), lake)
    coast = (1.0 - smoothstep(0.15, 0.55, big["coast"])) * land
    col = lerp(col, hex_rgb(ink["coast"]), coast * ink.get("coast_amt", 0.6))
    dist = np.abs(big["border"])
    width = ink.get("border_w", 0.4)
    casing = (1.0 - smoothstep(width, width * 2.4, dist)) * land
    line = (1.0 - smoothstep(width * 0.45, width, dist)) * land
    col = lerp(col, hex_rgb(ink["border_case"]), casing * ink.get("case_amt", 0.5))
    return lerp(col, hex_rgb(ink["border"]), line)


def adjust(col, style):
    post = style.get("post", {})
    lum = (col * np.array([0.3, 0.59, 0.11], F32)).sum(axis=2, keepdims=True)
    col = lum + (col - lum) * post.get("saturation", 1.0)
    if post.get("stroke", 0) > 0:
        h, w = col.shape[:2]
        rng = np.random.default_rng(77)
        streak = resize(rng.random((h // 3 + 2, w // 16 + 2)).astype(F32), h, w) - 0.5
        grain = rng.random((h, w)).astype(F32) - 0.5
        col = col * (1.0 + post["stroke"] * streak + post.get("grain", 0) * grain)[..., None]
    if "wash" in post:
        col = lerp(col, hex_rgb(post["wash"]), post.get("wash_amt", 0.06))
    return np.clip(col, 0.0, 1.0)
