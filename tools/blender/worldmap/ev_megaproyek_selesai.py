import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.corridors = []
    for c in ev["corridors"]:
        pts = [stage.point(p) for p in c["path"]]
        stage.corridors.append((c, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_glow_and_corridors(stage, t)
    draw_megastructure(stage, t)


def draw_glow_and_corridors(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["site"])
    built = smooth(ramp(t, *ev["build_time"]))
    open_k = smooth(ramp(t, *ev["open_time"]))

    r_halo = ev["halo_radius"] * (0.3 + 0.7 * max(built, open_k))
    sl = cv.box_window(c, r_halo * 1.2 + cv.px * 2)
    dist = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
    cov = np.clip((r_halo - dist) / (r_halo * 0.55), 0, 1).astype(np.float32)
    cv.over(cov, stage.color("gold"), 0.14 + 0.26 * open_k, sl)
    cv.ring(c, ev["halo_radius"] * 0.45 * (0.5 + 0.5 * built), 1.4, stage.color("trade"), 0.85)

    if open_k > 0.02:
        for w in range(3):
            pu = ((t - ev["open_time"][0] + w * 0.55) % 1.65) / 1.65
            col = stage.color("gold") if w % 2 == 0 else stage.color("paper")
            cv.ring(c, ev["halo_radius"] * (0.25 + 1.15 * pu), 1.8, col, 0.9 * (1 - pu) * open_k)

    for corr, pts, total in stage.corridors:
        prog = smooth(ramp(t, corr["start"], corr["end"]))
        if prog <= 0.02:
            continue
        upto = total * prog
        col = stage.color("gold") if open_k > 0.2 else stage.color("trade")
        cv.inked(pts, corr["width"], col, stage.color("ink"), 0.92, outline=0.45, upto=upto)
        if upto > 3.0:
            sub = ev_util.sub_path(pts, 0.0, upto)
            ev_fx.flow_dots(stage, sub, stage.color("paper"), t - corr["start"], corr["speed"], corr["spacing"], corr["width"] * 0.48, 0.95)

    for city in ev["cities"]:
        cc = stage.point(city["at"])
        lit = smooth(ramp(t, city["lit"], city["lit"] + 0.75))
        if lit > 0.05:
            cr = city["radius"] * lit
            csl = cv.box_window(cc, cr + cv.px * 2)
            cd = np.hypot(cv.X[csl] - cc[0], cv.Y[csl] - cc[1])
            ccov = np.clip((cr - cd) / (cr * 0.5), 0, 1).astype(np.float32) * stage.land[csl]
            cv.over(ccov, stage.color("gold"), 0.28 * lit, csl)
            cv.ring(cc, cr, 1.3, stage.color("gold"), 0.9 * lit)
        ev_fx.site_icon(stage, cc, stage.color("gold") if lit > 0.3 else stage.color("trade"), ev["icon"] * 0.85)


def draw_megastructure(stage, t):
    ev = stage.ev
    a = stage.point(ev["span_a"])
    b = stage.point(ev["span_b"])
    c = stage.point(ev["site"])
    dx, dy = b[0] - a[0], b[1] - a[1]
    span_len = math.hypot(dx, dy)
    yaw = math.atan2(dy, dx)
    ux, uy = dx / max(span_len, 1e-6), dy / max(span_len, 1e-6)

    p_found = smooth(ramp(t, 0.05, 1.15))
    p_towers = smooth(ramp(t, 0.8, 2.35))
    p_deck = smooth(ramp(t, 1.5, 3.2))
    open_k = smooth(ramp(t, *ev["open_time"]))

    s = stage.solids
    sz = ev["tower_size"]
    deck_z = stage.ground(*c) + ev["deck_height"]
    pylon_h = ev["pylon_height"]

    if p_found > 0.02:
        iz = stage.ground(*c) + 0.1
        s.frustum((c[0], c[1], iz), sz * 2.8, sz * 2.4, ev["deck_height"] * 0.85 * p_found, (*stage.color("stone"), 0.98), outline=sz * 0.14)
        for f in (-0.28, 0.28):
            px, py = c[0] + ux * span_len * f, c[1] + uy * span_len * f
            pg = stage.ground(px, py) + 0.1
            s.frustum((px, py, pg), sz * 1.25, sz * 1.05, (deck_z - pg) * p_found, (*stage.color("paper"), 0.98), outline=sz * 0.12)

    if p_deck > 0.02:
        half_l = span_len * 0.5 * p_deck
        deck_poly = [(half_l, sz * 0.62), (-half_l, sz * 0.62), (-half_l, -sz * 0.62), (half_l, -sz * 0.62)]
        deck_col = stage.color("gold") if open_k > 0.4 else stage.color("paper")
        s.prism((c[0], c[1], deck_z), deck_poly, sz * 0.45, yaw, (*deck_col, 0.98), outline=sz * 0.1)

    if p_towers > 0.02:
        for f in (-0.28, 0.28):
            px, py = c[0] + ux * span_len * f, c[1] + uy * span_len * f
            h_now = pylon_h * p_towers
            poly = [(sz * 0.65, sz * 0.65), (-sz * 0.65, sz * 0.65), (-sz * 0.65, -sz * 0.65), (sz * 0.65, -sz * 0.65)]
            s.prism((px, py, deck_z), poly, h_now, yaw, (*stage.color("paper"), 0.98), outline=sz * 0.12)
            tip_col = stage.color("lamp_core") if open_k > 0.35 else stage.color("fire")
            if open_k > 0.2 or p_towers < 0.95:
                s.sphere(np.array([px, py, deck_z + h_now + sz * 0.5]), sz * 0.58, (*tip_col, 1.0), outline=sz * 0.1)

        spire_h = pylon_h * 1.28 * p_towers
        s.frustum((c[0], c[1], deck_z), sz * 1.35, sz * 0.42, spire_h, (*stage.color("wall_warm"), 0.98), outline=sz * 0.14)
        crown_col = stage.color("gold") if open_k > 0.2 else stage.color("trade")
        s.frustum((c[0], c[1], deck_z + spire_h * 0.65), sz * 1.65, sz * 1.45, sz * 0.45, (*crown_col, 0.98), outline=sz * 0.12)
        orb_col = stage.color("lamp_core") if open_k > 0.25 else stage.color("fire")
        s.sphere(np.array([c[0], c[1], deck_z + spire_h + sz * 0.85]), sz * (0.85 + 0.35 * open_k), (*orb_col, 1.0), outline=sz * 0.14)

    if p_deck > 0.35:
        for f in (-0.28, 0.28):
            px, py = c[0] + ux * span_len * f, c[1] + uy * span_len * f
            top_pt = np.array([px, py, deck_z + pylon_h * p_towers])
            for side in (-1, 1):
                end_pt = np.array([px + ux * span_len * 0.21 * side * p_deck, py + uy * span_len * 0.21 * side * p_deck, deck_z + sz * 0.4])
                cable_col = stage.color("gold") if open_k > 0.3 else stage.color("ink")
                s.tube(np.array([top_pt, end_pt]), np.array([sz * 0.16, sz * 0.16]), np.array([(*cable_col, 0.95), (*cable_col, 0.95)]), outline=sz * 0.04)

    if open_k > 0.04:
        top_c = np.array([c[0], c[1], deck_z + pylon_h * 1.28 + sz * 0.9])
        for k in range(4):
            ang = k * math.pi * 0.5 + t * 0.65
            beam_end = top_c + np.array([math.cos(ang) * sz * 5.2, math.sin(ang) * sz * 5.2, sz * 11.0 * open_k])
            pts = np.array([top_c, beam_end])
            radii = np.array([sz * 0.28, sz * 1.25 * open_k])
            cols = np.array([(*stage.color("lamp_core"), 0.85 * open_k), (*stage.color("gold"), 0.08 * open_k)])
            s.tube(pts, radii, cols)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["open_time"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_warm"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_warm")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_warm"], k)
