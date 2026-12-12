import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev = stage.ev
    stage.origin = stage.point(ev["origin"])
    rng = np.random.default_rng(ev["city_seed"])
    stage.cities = []
    for city in ev["cities"]:
        c = stage.point(city["at"])
        blocks = []
        for idx in range(city["blocks"]):
            ang = idx * (2.0 * math.pi / city["blocks"]) + (rng.random() - 0.5) * 0.35
            dist = city["spread"] * (0.35 + 0.65 * rng.random())
            bx, by = c[0] + math.cos(ang) * dist, c[1] + math.sin(ang) * dist
            if stage.hf.inside(bx, by, 1.0) and stage.hf.elev_at(bx, by) > 0:
                h = city["height"] * (0.55 + 0.65 * rng.random())
                blocks.append((bx, by, h, rng.random() * 0.8))
        stage.cities.append((city, c, blocks))

    stage.links = []
    for ln in ev["links"]:
        a = stage.point(ln["from"])
        b = stage.point(ln["to"])
        pts = ev_util.bulge(a, b, ln.get("bend", 0.0))
        stage.links.append((ln, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    draw_knowledge_wave(stage, t)
    draw_links(stage, t)
    draw_cities_and_campus(stage, t)


def draw_knowledge_wave(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.origin
    prog = smooth(ramp(t, *ev["wave_time"]))
    if prog <= 0.01:
        cv.ring(c, ev["campus_radius"] * 0.6, 1.5, stage.color("tech_cyan"), 0.85)
        return

    r_now = ev["wave_radius"] * prog
    sl = cv.box_window(c, r_now + 28.0)
    d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
    band = np.exp(-((d - r_now) / ev["band_width"]) ** 2).astype(np.float32) * stage.land[sl]
    cv.over(band, stage.color("tech_cyan"), 0.42 * (1.0 - 0.45 * prog), sl)
    cv.ring(c, r_now, 2.2, stage.color("tech_cyan"), 0.92 * (1.0 - 0.35 * prog))
    cv.ring(c, r_now * 0.94, 1.3, stage.color("gold"), 0.86 * (1.0 - 0.3 * prog))

    for w in range(2):
        pu = ((t - ev["wave_time"][0] + w * 0.75) % 1.5) / 1.5
        cv.ring(c, ev["campus_radius"] * (0.5 + 1.8 * pu), 1.6, stage.color("paper") if w == 0 else stage.color("tech_cyan"), 0.88 * (1 - pu))


def draw_links(stage, t):
    ev, cv = stage.ev, stage.canvas
    for ln, pts, total in stage.links:
        prog = smooth(ramp(t, ln["start"], ln["end"]))
        if prog <= 0.02:
            continue
        upto = total * prog
        cv.inked(pts, ln["width"], stage.color("tech_cyan"), stage.color("ink"), 0.92, outline=0.45, upto=upto)
        if upto > 4.0:
            sub = ev_util.sub_path(pts, 0.0, upto)
            ev_fx.flow_dots(stage, sub, stage.color("gold"), t - ln["start"], ln["speed"], ln["spacing"], ln["width"] * 0.55, 0.96)
            pts3 = np.array([(*p, stage.ground(*p) + 1.2 + 5.0 * math.sin(math.pi * i / (len(sub) - 1))) for i, p in enumerate(sub)])
            cols = np.array([(*stage.color("tech_cyan"), 0.72) for _ in range(len(sub))])
            stage.solids.tube(pts3, np.full(len(sub), ln["width"] * 0.35), cols)


def draw_cities_and_campus(stage, t):
    ev, cv = stage.ev, stage.canvas
    s = stage.solids

    for city, c, blocks in stage.cities:
        lit = smooth(ramp(t, city["hit"], city["hit"] + 0.85))
        if lit > 0.03:
            r = city["radius"] * (0.45 + 0.55 * lit)
            sl = cv.box_window(c, r * 1.25 + cv.px * 2)
            d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
            cov = np.clip((r - d) / (r * 0.55), 0, 1).astype(np.float32) * stage.land[sl]
            cv.over(cov, stage.color("gold"), 0.3 * lit, sl)
            cv.ring(c, r, 1.8, stage.color("tech_cyan"), 0.9 * lit)
            pu = ((t - city["hit"]) % 1.2) / 1.2
            cv.ring(c, r * (0.4 + 1.0 * pu), 1.3, stage.color("paper"), 0.85 * (1 - pu) * lit)

        ev_fx.site_icon(stage, c, stage.color("gold") if lit > 0.3 else stage.color("trade"), ev["icon"])
        sz = ev["block_size"]
        for bx, by, h, yaw in blocks:
            bz = stage.ground(bx, by) + 0.25
            h_now = h * (0.55 + 0.45 * lit)
            body_col = stage.color("paper") if lit > 0.4 else stage.color("wall_cool")
            poly = [(sz, sz), (-sz, sz), (-sz, -sz), (sz, -sz)]
            s.prism((bx, by, bz), poly, h_now, yaw, (*body_col, 0.98), outline=sz * 0.16)
            if lit > 0.25:
                cap_col = stage.color("gold") if lit > 0.7 else stage.color("tech_cyan")
                s.prism((bx, by, bz + h_now), poly, h_now * 0.22 * lit, yaw, (*cap_col, 1.0), outline=sz * 0.12)

    oc = stage.origin
    og = stage.ground(*oc) + 0.3
    csz = ev["campus_size"]
    pulse = smooth(ramp(t, ev["wave_time"][0], ev["wave_time"][0] + 0.8))
    s.frustum((oc[0], oc[1], og), csz * 1.6, csz * 1.1, csz * 0.7, (*stage.color("paper"), 0.98), outline=csz * 0.12)
    s.frustum((oc[0], oc[1], og + csz * 0.7), csz * 0.95, csz * 0.35, csz * 2.2, (*stage.color("tech_cyan"), 0.98), outline=csz * 0.12)
    orb_z = og + csz * 3.4 + 1.2 * math.sin(t * 5.0)
    s.sphere(np.array([oc[0], oc[1], orb_z]), csz * (0.65 + 0.3 * pulse), (*stage.color("gold"), 1.0), outline=csz * 0.14)
    ev_fx.site_icon(stage, oc, stage.color("tech_cyan"), ev["icon"] * 1.15)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["wave_time"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_bright"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_bright")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_bright"], k)
