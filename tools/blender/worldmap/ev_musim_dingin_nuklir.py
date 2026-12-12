import math

import numpy as np

import ev_fx
import ev_ruin
from ev_util import lerp, ramp, smooth
from wm_field import fbm


def setup(stage):
    ev_ruin.prepare(stage)
    cv, hf = stage.canvas, stage.hf
    stage.farm = hf.sample(hf.farm, cv.X, cv.Y).astype(np.float32)
    stage.soot_a = fbm(cv.X.shape, 7, 17).astype(np.float32)
    stage.soot_b = fbm(cv.X.shape, 13, 31).astype(np.float32)
    stage.prop_mix = hook_prop_wither(stage)


def hook_prop_wither(stage):
    mat = stage.wm.prop_material
    tree = mat.node_tree
    bsdf = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    src = bsdf.inputs["Base Color"].links[0].from_socket
    mix = tree.nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    mix.inputs[0].default_value = 0.0
    mix.inputs[7].default_value = (*stage.color("wither"), 1.0)
    tree.links.new(src, mix.inputs[6])
    tree.links.new(mix.outputs[2], bsdf.inputs["Base Color"])
    return mix


def cold_factor(stage, t):
    return smooth(ramp(t, *stage.ev["freeze_time"]))


def sweep_mask(stage, t):
    ev, cv = stage.ev, stage.canvas
    prog = smooth(ramp(t, *ev["sweep_time"]))
    d = np.array(ev["sweep_dir"], float)
    d /= np.hypot(*d)
    proj = cv.X * d[0] + cv.Y * d[1]
    lo, hi = float(proj.min()), float(proj.max())
    front = lerp(lo - 15.0, hi + 20.0, prog)
    band = np.clip((front - proj) / 22.0, 0, 1).astype(np.float32)
    return band, proj, front


def draw(stage, t):
    ev = stage.ev
    cold = cold_factor(stage, t)
    band, proj, front = sweep_mask(stage, t)
    wither_land(stage, band, cold)
    soot_clouds(stage, band, cold, t)
    ev_fx.veil(stage, lerp(ev["veil"], ev["veil_cold"], cold), "winter_veil")
    cold_front(stage, band, proj, front, cold, t)
    crop_failures(stage, cold, t)


def wither_land(stage, band, cold):
    cv = stage.canvas
    wither = band * (0.25 + 0.75 * cold)
    dead_forest = stage.forest * wither
    cv.flat(dead_forest, stage.color("dead"), 0.88)
    cv.hatch(dead_forest, stage.color("frost"), 0.35 * cold, 2.8, 0.8, 30.0)
    dead_farm = stage.farm * wither
    cv.flat(dead_farm, stage.color("scorch"), 0.86)
    cv.hatch(dead_farm, stage.color("ink"), 0.72 * cold, 2.4, 0.8, 45.0)
    cv.hatch(dead_farm, stage.color("ink"), 0.55 * cold, 2.4, 0.8, -45.0)


def sample_shift(field, dy, dx):
    h, w = field.shape
    iy = (np.arange(h) - dy) % (2 * h - 2)
    ix = (np.arange(w) - dx) % (2 * w - 2)
    iy = np.where(iy >= h, 2 * h - 2 - iy, iy)
    ix = np.where(ix >= w, 2 * w - 2 - ix, ix)
    return field[iy[:, None], ix[None, :]]


def soot_clouds(stage, band, cold, t):
    ev, cv = stage.ev, stage.canvas
    sx = int(t * ev["cloud_speed"] / cv.px)
    sy = int(-t * ev["cloud_speed"] * 0.35 / cv.px)
    a = sample_shift(stage.soot_a, sy, sx)
    b = sample_shift(stage.soot_b, sy * 2, sx * 2)
    soot = np.clip((a * 0.65 + b * 0.35 - 0.32) * 2.2, 0, 1).astype(np.float32) * band
    cv.flat(soot, stage.color("soot"), 0.44 * (0.3 + 0.7 * cold))
    mist = np.clip((b - 0.44) * 2.6, 0, 1).astype(np.float32) * cold
    cv.flat(mist, stage.color("frost"), 0.32)
    swirl = np.clip((a - 0.56) * 3.0, 0, 1).astype(np.float32) * band
    cv.flat(swirl, stage.color("soot"), 0.28 * cold)


def cold_front(stage, band, proj, front, cold, t):
    ev, cv = stage.ev, stage.canvas
    if cold <= 0.02:
        return
    edge = np.clip(1.0 - np.abs(proj - front) / 3.5, 0, 1).astype(np.float32)
    cv.flat(edge, stage.color("frost"), 0.75 * (1 - 0.3 * cold))
    cv.flat(np.clip(1.0 - np.abs(proj - (front - 2.0)) / 1.8, 0, 1).astype(np.float32), stage.color("cold_accent"), 0.85)
    for b in ev["chill_arrows"]:
        a = stage.point(b["from"])
        c = stage.point(b["to"])
        k = smooth(ramp(t, b["start"], b["end"]))
        if k > 0.02:
            cv.arrow([a, c], k, 2.8, stage.color("cold_accent"), stage.color("ink"), 0.9)


def crop_failures(stage, cold, t):
    ev, cv = stage.ev, stage.canvas
    for site in ev["fail_sites"]:
        k = smooth(ramp(t, site["time"], site["time"] + 1.0))
        if k <= 0.02:
            continue
        c = stage.point(site["at"])
        r = site["radius"] * k
        d = np.hypot(cv.X - c[0], cv.Y - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
        cv.flat(cov, stage.color("warn"), 0.16 * k)
        cv.hatch(cov, stage.color("warn"), 0.55 * k, 3.4, 1.1, 45.0)
        cv.ring(c, r, 1.1, stage.color("warn"), 0.9 * k)
        pulse_u = ((t - site["time"]) % 1.6) / 1.6
        cv.ring(c, r * (0.45 + 0.65 * pulse_u), 0.75, stage.color("frost"), 0.7 * (1 - pulse_u) * k)
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"] * 0.9)
        ev_fx.cross(stage, c, ev["icon"] * 0.75, stage.color("paper"), 1.2, k)


def look(stage, t):
    ev = stage.ev
    k = cold_factor(stage, t)
    sun = stage.wm.sun.data
    sun.energy = lerp(ev["sun_day"], ev["sun_cold"], k)
    sun.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_cold")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_cold"], k)
    bg.inputs["Color"].default_value = (*(lerp(a, b, k) for a, b in zip(stage.color("world_day"), stage.color("world_cold"))), 1.0)
    stage.wm.scene.view_settings.exposure = lerp(-0.3, -0.38, k)
    stage.prop_mix.inputs[0].default_value = k * 0.72
