import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv, hf = stage.ev, stage.canvas, stage.hf
    stage.urban = hf.sample(hf.urban, cv.X, cv.Y).astype(np.float32)
    stage.corridors = []
    for link in ev["corridors"]:
        pts = [stage.point(p) for p in link["path"]]
        stage.corridors.append((link, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_corridors(stage, t)
    draw_hubs(stage, t)


def draw_corridors(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link, pts, total in stage.corridors:
        freeze = smooth(ramp(t, link["freeze"], link["freeze"] + 0.55))
        if freeze < 0.96:
            cv.inked(pts, link["width"], stage.color("trade"), stage.color("ink"), 0.92 * (1 - freeze), outline=0.45)
            ev_fx.flow_dots(stage, pts, stage.color("gold"), t, link["speed"], link["spacing"], link["width"] * 0.45, 0.95 * (1 - freeze))
        if freeze > 0.04:
            cv.line(pts, link["width"] * 0.85, stage.color("warn"), 0.88 * freeze, dash=(4.6, 3.6))
            mid = ev_util.along(pts, total * 0.5)
            ev_fx.cross(stage, mid, link["cross"], stage.color("warn"), link["width"] * 0.95, freeze)
            pu = ((t - link["freeze"]) % 1.35) / 1.35
            cv.ring(mid, link["cross"] * (0.9 + 1.35 * pu), link["width"] * 0.45, stage.color("paper"), 0.82 * (1 - pu) * freeze)


def draw_hubs(stage, t):
    ev, cv = stage.ev, stage.canvas
    for hub in ev["hubs"]:
        c = stage.point(hub["at"])
        crash = smooth(ramp(t, hub["hit"], hub["hit"] + 0.9))
        r = hub["radius"] * (0.45 + 0.55 * crash)
        sl = cv.box_window(c, r * 1.3 + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        if crash <= 0.05:
            cov = np.clip((hub["radius"] * 0.55 - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
            cv.over(cov, stage.color("trade"), 0.22, sl)
            cv.ring(c, hub["radius"] * 0.55, 1.8, stage.color("gold"), 0.85)
        else:
            cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
            cv.over(cov, stage.color("warn"), 0.24 * crash, sl)
            cv.hatch(cov, stage.color("warn"), 0.62 * crash, 4.4, 1.3, 45.0, sl=sl)
            cv.ring(c, r, 2.2, stage.color("warn"), 0.94 * crash)
            pu = ((t - hub["hit"]) % 1.2) / 1.2
            cv.ring(c, r * (0.4 + 0.95 * pu), 1.6, stage.color("paper"), 0.88 * (1 - pu) * crash)

        ev_fx.site_icon(stage, c, stage.color("warn") if crash > 0.35 else stage.color("gold"), ev["icon"])
        if crash > 0.5:
            ev_fx.cross(stage, c, ev["icon"] * 0.85, stage.color("warn"), 1.6, crash)

        bw = ev["bar_size"]
        gap = bw * 2.5
        for idx, base_frac in enumerate((1.0, 0.78, 0.56)):
            bx = c[0] + (idx - 1) * gap + ev["bar_offset"][0]
            by = c[1] + ev["bar_offset"][1]
            bz = stage.ground(bx, by) + 0.35
            h_high = hub["bar_height"] * base_frac * (1.0 + 0.05 * math.sin(t * 3.5 + idx))
            h_low = hub["bar_height"] * (0.28 - 0.06 * idx)
            h = lerp(h_high, h_low, crash)
            bar_col = stage.color("warn") if crash > 0.45 else stage.color("gold") if idx == 0 else stage.color("trade")
            poly = [(bw, bw), (-bw, bw), (-bw, -bw), (bw, -bw)]
            stage.solids.prism((bx, by, bz), poly, h, 0.12, (*bar_col, 0.98), outline=bw * 0.16)
        if crash > 0.35:
            cx, cy = c[0] + ev["bar_offset"][0], c[1] + ev["bar_offset"][1]
            cz = stage.ground(cx, cy) + hub["bar_height"] * 0.55 + 2.2 * math.sin(t * 5.5 + hub["hit"])
            stage.solids.sphere(np.array([cx, cy, cz]), bw * 1.15 * crash, (*stage.color("warn"), 0.98), outline=bw * 0.18)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["crisis_look"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_crisis"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_crisis")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_crisis"], k)
