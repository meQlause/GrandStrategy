import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import lerp, ramp, smooth


class FragmentTerritory(Territory):
    def __init__(self, stage, cfg):
        super().__init__(stage, cfg)
        self.times = np.array([p["collapse"] for p in cfg["provinces"]], np.float32)
        self.factions = [stage.color(p["faction"]) for p in cfg["provinces"]]

    def paint_collapse(self, t):
        s, cv, cfg = self.stage, self.stage.canvas, self.cfg
        collapsed = np.zeros(cv.X.shape, bool)
        for idx, prov in enumerate(cfg["provinces"]):
            k = smooth(ramp(t, prov["collapse"], prov["collapse"] + 1.1))
            mask = self.land & (self.ids == idx)
            if k <= 0.02:
                cv.flat(mask.astype(np.float32), s.color("side_b"), cfg["fill_alpha"])
            else:
                collapsed |= mask
                cv.flat((mask & (k < 0.99)).astype(np.float32), s.color("side_b"), cfg["fill_alpha"] * (1.0 - k))
                cv.flat(mask.astype(np.float32), self.factions[idx], cfg["collapse_alpha"] * k)
                cv.hatch(mask.astype(np.float32), s.color("ink"), 0.55 * k, cfg["stripe_pitch"], cfg["stripe_width"], 45.0 if idx % 2 == 0 else -45.0)
        cv.flat(cv.grow(self.border, cv.px * 1.5) * self.land, s.color("ink"), cfg["border_alpha"])
        if np.any(collapsed):
            shatter = self.border & collapsed
            cv.flat(cv.grow(shatter, cfg["fracture_width"]), s.color("paper"), 0.72)
            cv.flat(cv.grow(shatter, cfg["fracture_width"] * 0.55), s.color("warn"), 0.85)


def setup(stage):
    stage.territory = FragmentTerritory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint_collapse(t)
    draw_corridors(stage, t)
    draw_capital_fall(stage, t)
    draw_hotspots(stage, t)


def draw_corridors(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link in ev["corridors"]:
        pts = [stage.point(p) for p in link["path"]]
        total = ev_util.path_length(pts)
        cut_u = smooth(ramp(t, link["cut"], link["cut"] + 0.55))
        if cut_u < 0.96:
            cv.inked(pts, link["width"], stage.color("trade"), stage.color("ink"), 0.9 * (1 - cut_u), outline=0.4)
            ev_fx.flow_dots(stage, pts, stage.color("paper"), t, 18.0, 15.0, link["width"] * 0.42, 0.85 * (1 - cut_u))
        if cut_u > 0.04:
            cv.line(pts, link["width"] * 0.8, stage.color("warn"), 0.8 * cut_u, dash=(4.0, 3.8))
            mid = ev_util.along(pts, total * 0.5)
            ev_fx.cross(stage, mid, link["cross"], stage.color("warn"), link["width"] * 0.95, cut_u)


def draw_capital_fall(stage, t):
    ev, cv = stage.ev, stage.canvas
    c = stage.point(ev["capital"])
    z = stage.ground(*c) + 0.35
    fall = smooth(ramp(t, *ev["fall_time"]))
    if fall > 0.05:
        r = ev["ruin_radius"] * fall
        sl = cv.box_window(c, r + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
        cv.over(cov, stage.color("ruin"), 0.65 * fall, sl)
        cv.hatch(cov, stage.color("ink"), 0.72 * fall, 3.6, 1.2, 45.0, sl=sl)
        cv.ring(c, r, 2.0, stage.color("warn"), 0.9 * fall)

    h = lerp(ev["cap_height"], ev["cap_height"] * 0.22, fall)
    col = stage.color("ruin") if fall > 0.5 else stage.color("side_b")
    stage.solids.frustum((c[0], c[1], z), ev["icon"] * 1.15, ev["icon"] * 0.5, h, (*col, 0.98), outline=0.55)
    if fall < 0.6:
        dome_r = ev["icon"] * 0.58 * (1.0 - fall / 0.6)
        stage.solids.sphere(np.array([c[0], c[1], z + h + dome_r * 0.4]), dome_r, (*stage.color("paper"), 1.0), outline=0.45)

    ev_fx.site_icon(stage, c, stage.color("warn") if fall > 0.3 else stage.color("side_b"), ev["icon"] * 1.15)
    if fall > 0.45:
        ev_fx.cross(stage, c, ev["icon"] * 1.1, stage.color("warn"), 2.0, fall)
    ev_fx.blast(stage, c, t - ev["fall_time"][0], ev["ruin_radius"] * 0.85, 0.95)
    if t >= ev["fall_time"][0]:
        age = t - ev["fall_time"][0]
        ev_fx.puffs(stage, c, age, 1.4, 1.3, ev["puff_size"], count=4, spread=7.0, drift=(0.9, 0.3))
        ev_fx.rising_smoke(stage, c, age, 4, ev["smoke_size"], ev["smoke_height"], life=2.6)


def draw_hotspots(stage, t):
    ev, cv = stage.ev, stage.canvas
    for hs in ev["hotspots"]:
        c = stage.point(hs["at"])
        k = smooth(ramp(t, hs["start"], hs["start"] + 0.7))
        if k <= 0.02:
            ev_fx.site_icon(stage, c, stage.color("side_b"), ev["icon"] * 0.85)
            continue
        r = hs["radius"] * k
        pu = ((t - hs["start"]) % 1.25) / 1.25
        cv.ring(c, r, 1.8, stage.color("warn"), 0.88 * k)
        cv.ring(c, r * (0.4 + 0.95 * pu), 1.4, stage.color("fire"), 0.85 * (1 - pu) * k)
        ev_fx.site_icon(stage, c, stage.color("warn"), ev["icon"] * 0.9)
        ev_fx.rising_smoke(stage, c, t - hs["start"], 3, ev["smoke_size"] * 0.75, ev["smoke_height"] * 0.75, life=2.2)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["collapse_look"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_collapse"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_collapse")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_collapse"], k)
