import math

import numpy as np

import ev_fx
import ev_ruin
import ev_util
import wm_net
from ev_util import lerp, ramp, smooth
from wm_field import fbm


def setup(stage):
    ev, cv, hf = stage.ev, stage.canvas, stage.hf
    ev_ruin.prepare(stage)
    stage.farm = hf.sample(hf.farm, cv.X, cv.Y).astype(np.float32)
    stage.elev = hf.sample(hf.elev, cv.X, cv.Y).astype(np.float32)
    stage.crack_a = fbm(cv.X.shape, ev["crack_cells"], ev["crack_seed"]).astype(np.float32)
    stage.crack_b = fbm(cv.X.shape, ev["crack_cells"] + 5, ev["crack_seed"] + 17).astype(np.float32)
    stage.rivers = build_rivers(stage)
    stage.prop_mix = hook_prop_dry(stage)


def build_rivers(stage):
    shot = stage.shot
    step = shot["ribbon"]["step"]
    snap = shot["ribbon"]["snap"]
    out = []
    for item in stage.world["networks"]:
        if item["kind"] != "river":
            continue
        pts = wm_net.densify([stage.point(p) for p in item["points"]], step)
        if snap:
            pts = wm_net.snap_to_valley(stage.hf, pts, snap)
        pts_list = [(float(p[0]), float(p[1])) for p in pts]
        out.append((pts_list, ev_util.path_length(pts_list)))
    return out


def hook_prop_dry(stage):
    mat = stage.wm.prop_material
    tree = mat.node_tree
    bsdf = next(n for n in tree.nodes if n.type == "BSDF_PRINCIPLED")
    src = bsdf.inputs["Base Color"].links[0].from_socket
    mix = tree.nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    mix.inputs[0].default_value = 0.0
    mix.inputs[7].default_value = (*stage.color("parch_prop"), 1.0)
    tree.links.new(src, mix.inputs[6])
    tree.links.new(mix.outputs[2], bsdf.inputs["Base Color"])
    return mix


def drought_progress(stage, t):
    return smooth(ramp(t, *stage.ev["drought_time"]))


def drought_mask(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = drought_progress(stage, t)
    spread = np.zeros(cv.X.shape, np.float32)
    for center in ev["epicenters"]:
        c = stage.point(center["at"])
        d = np.hypot(cv.X - c[0], cv.Y - c[1])
        r = center["radius"] * smooth(ramp(t, center["start"], ev["drought_time"][1]))
        local = np.clip((r - d) / 28.0 + 0.5, 0, 1).astype(np.float32)
        spread = np.maximum(spread, local)
    lowland = np.clip((750.0 - stage.elev) / 450.0, 0, 1).astype(np.float32) * stage.land
    return np.clip(spread * (0.35 + 0.65 * lowland) * (0.2 + 0.8 * k), 0, 1).astype(np.float32)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    dry = drought_mask(stage, t)
    parched_land(stage, dry, t)
    shrinking_rivers(stage, t)
    granary_failures(stage, t)


def parched_land(stage, dry, t):
    ev, cv = stage.ev, stage.canvas
    k = drought_progress(stage, t)
    if k <= 0.01:
        return
    farm_zone = np.clip(stage.farm * 2.6, 0, 1).astype(np.float32)
    plains = dry * (0.28 + 0.72 * farm_zone)
    yellow = plains * np.clip(1.3 - 0.5 * k, 0.3, 1.0)
    brown = plains * smooth(ramp(k, 0.25, 0.95))
    cv.flat(yellow, stage.color("parch_yellow"), 0.78)
    cv.flat(brown, stage.color("parch_brown"), 0.72)

    crack_k = smooth(ramp(k, 0.22, 0.92))
    if crack_k > 0.02:
        ridge_a = np.clip(1.0 - np.abs(stage.crack_a - 0.5) / 0.032, 0, 1)
        ridge_b = np.clip(1.0 - np.abs(stage.crack_b - 0.5) / 0.032, 0, 1)
        cracks = np.clip(np.maximum(ridge_a, ridge_b), 0, 1).astype(np.float32)
        crack_cov = cracks * dry * np.clip(0.35 + 0.85 * farm_zone, 0, 1) * crack_k
        cv.flat(crack_cov, stage.color("crack_dark"), 0.88)
        cv.hatch(dry * farm_zone * crack_k, stage.color("scorch"), 0.42, 4.6, 1.1, 30.0)


def shrinking_rivers(stage, t):
    ev, cv = stage.ev, stage.canvas
    shrink = smooth(ramp(t, *ev["river_dry"]))
    w0 = ev["river_width"]
    w_now = lerp(w0, w0 * 0.16, shrink)
    for pts, total in stage.rivers:
        if shrink > 0.03:
            cv.inked(pts, w0 * (0.85 + 0.25 * shrink), stage.color("dry_bed"), stage.color("ink"), 0.85 * shrink, outline=0.4)
            cv.line(pts, w0 * 0.55, stage.color("parch_brown"), 0.65 * shrink, dash=(4.0, 4.5))
        if shrink < 0.96:
            upto = total * lerp(1.0, 0.58, shrink ** 1.3)
            cv.inked(pts, w_now, stage.color("river_blue"), stage.color("ink"), 0.94 * (1.0 - 0.35 * shrink), outline=0.35, upto=upto)
            if shrink < 0.75:
                ev_fx.flow_dots(stage, pts[:max(2, int(len(pts) * lerp(1.0, 0.58, shrink)))], stage.color("paper"), t, 14.0 * (1.0 - shrink), 16.0, w_now * 0.32, 0.75 * (1.0 - shrink))


def granary_failures(stage, t):
    ev, cv = stage.ev, stage.canvas
    for item in ev["granaries"]:
        c = stage.point(item["at"])
        g = stage.ground(*c)
        fail = smooth(ramp(t, item["time"], item["time"] + 0.85))
        col = stage.color("warn") if fail > 0.35 else stage.color("gold")
        if fail > 0.04:
            r = item["radius"] * (0.4 + 0.6 * fail)
            sl = cv.box_window(c, r + cv.px * 2)
            d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
            cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32)
            cv.over(cov, stage.color("warn"), 0.22 * fail, sl)
            cv.hatch(cov, stage.color("warn"), 0.55 * fail, 4.2, 1.3, 45.0, sl=sl)
            cv.ring(c, r, 1.8, stage.color("warn"), 0.92 * fail)
            pu = ((t - item["time"]) % 1.25) / 1.25
            cv.ring(c, r * (0.45 + 0.75 * pu), 1.1, stage.color("fire"), 0.8 * (1 - pu) * fail)

        sz = ev["silo_size"]
        stage.solids.frustum((c[0], c[1], g + 0.3), sz, sz * 0.78, sz * 1.35, (*col, 0.96), outline=sz * 0.14)
        stage.solids.frustum((c[0], c[1], g + 0.3 + sz * 1.35), sz * 0.88, 0.2, sz * 0.75, (*stage.color("paper"), 0.98), outline=sz * 0.12)
        ev_fx.site_icon(stage, c, col, ev["icon"])
        if fail > 0.08:
            ev_fx.cross(stage, c, ev["icon"] * 0.95, stage.color("warn"), 1.6, fail)
            ev_fx.cross(stage, c, ev["icon"] * 0.88, stage.color("paper"), 0.8, fail)
            lift = sz * 2.5 + 1.8 * math.sin((t - item["time"]) * 4.5) * fail
            stage.solids.sphere(np.array([c[0], c[1], g + lift]), sz * 0.52 * fail, (*stage.color("warn"), 0.95), outline=sz * 0.1)


def look(stage, t):
    ev = stage.ev
    k = drought_progress(stage, t)
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_dry"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_dry")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_dry"], k)
    stage.prop_mix.inputs[0].default_value = k * 0.56
