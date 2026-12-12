import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


class SecessionTerritory(Territory):
    def __init__(self, stage, cfg):
        super().__init__(stage, cfg)
        self.breakaway = np.isin(self.ids, cfg["breakaway_ids"])

    def paint_secession(self, t):
        s, cv, cfg = self.stage, self.stage.canvas, self.cfg
        ctrl = self.controller(t)
        cols = [s.color(cfg["sides"]["A"]), s.color(cfg["sides"]["B"])]
        for side in (0, 1):
            cv.flat((self.land & (ctrl == side)).astype(np.float32), cols[side], cfg["fill_alpha"])

        agitate = smooth(ramp(t, *cfg["agitate_time"])) * (1.0 - smooth(ramp(t, *cfg["settle_time"])))
        if agitate > 0.02:
            unrest = (self.land & self.breakaway & (ctrl == 1)).astype(np.float32)
            cv.hatch(unrest, s.color("fire"), 0.72 * agitate, cfg["stripe_pitch"], cfg["stripe_width"], 45.0)

        cv.flat(cv.grow(self.border, cv.px * 1.5) * self.land, s.color("ink"), cfg["border_alpha"])
        secede_edge = (self.edges(ctrl) & self.land).astype(np.float32)
        if np.any(secede_edge > 0):
            band = (cv.blur(secede_edge, cfg["hatch_band"]) > 0.02) & (ctrl == 0) & self.land
            cv.hatch(band.astype(np.float32), s.color("ink"), 0.65, cfg["hatch_pitch"], cfg["hatch_width"], -45.0)
            cv.flat(cv.grow(secede_edge, cfg["front_width"] * 1.25), s.color("paper"), 0.96)
            cv.flat(cv.grow(secede_edge, cfg["front_width"] * 0.75), s.color("ink"), 1.0)
            cv.flat(cv.grow(secede_edge, cfg["front_width"] * 0.35), s.color("side_a"), 0.95)


def setup(stage):
    stage.territory = SecessionTerritory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint_secession(t)
    draw_severed_links(stage, t)
    draw_new_links(stage, t)
    draw_cities_and_capitals(stage, t)


def draw_severed_links(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link in ev["severed_links"]:
        pts = [stage.point(p) for p in link["path"]]
        total = ev_util.path_length(pts)
        cut_u = smooth(ramp(t, link["cut"], link["cut"] + 0.55))
        if cut_u < 0.95:
            cv.inked(pts, link["width"], stage.color("side_b"), stage.color("ink"), 0.88 * (1 - cut_u), outline=0.4)
            ev_fx.flow_dots(stage, pts, stage.color("paper"), t, 18.0, 14.0, link["width"] * 0.42, 0.85 * (1 - cut_u))
        if cut_u > 0.04:
            cv.line(pts, link["width"] * 0.8, stage.color("warn"), 0.85 * cut_u, dash=(4.2, 3.6))
            mid = ev_util.along(pts, total * link["cut_at"])
            ev_fx.cross(stage, mid, link["cross"], stage.color("warn"), link["width"] * 0.95, cut_u)
            pu = ((t - link["cut"]) % 1.3) / 1.3
            cv.ring(mid, link["cross"] * (0.85 + 1.3 * pu), link["width"] * 0.45, stage.color("paper"), 0.85 * (1 - pu) * cut_u)


def draw_new_links(stage, t):
    ev, cv = stage.ev, stage.canvas
    for link in ev["new_links"]:
        pts = [stage.point(p) for p in link["path"]]
        prog = smooth(ramp(t, link["start"], link["end"]))
        if prog <= 0.02:
            continue
        total = ev_util.path_length(pts)
        upto = total * prog
        cv.inked(pts, link["width"], stage.color("side_a"), stage.color("ink"), 0.92, outline=0.4, upto=upto)
        if upto > 4.0:
            sub = ev_util.sub_path(pts, 0.0, upto)
            ev_fx.flow_dots(stage, sub, stage.color("paper"), t - link["start"], 18.0, 14.0, link["width"] * 0.45, 0.95)


def draw_cities_and_capitals(stage, t):
    ev, cv = stage.ev, stage.canvas
    old_c = stage.point(ev["old_capital"])
    ev_fx.site_icon(stage, old_c, stage.color("side_b"), ev["icon"])
    old_z = stage.ground(*old_c) + 0.35
    stage.solids.frustum((old_c[0], old_c[1], old_z), ev["icon"] * 0.8, ev["icon"] * 0.55, ev["cap_height"] * 0.85, (*stage.color("side_b"), 0.98), outline=0.45)

    for rally in ev["rallies"]:
        c = stage.point(rally["at"])
        k = smooth(ramp(t, rally["start"], rally["start"] + 0.6))
        if k <= 0.02:
            ev_fx.site_icon(stage, c, stage.color("side_b"), ev["icon"] * 0.8)
            continue
        flipped = smooth(ramp(t, rally["flip"], rally["flip"] + 0.5))
        r = rally["radius"] * k
        pu = ((t - rally["start"]) % 1.25) / 1.25
        ring_col = stage.color("side_a") if flipped > 0.5 else stage.color("fire")
        cv.ring(c, r, 1.8, ring_col, 0.9 * k)
        cv.ring(c, r * (0.4 + 0.9 * pu), 1.4, stage.color("paper"), 0.85 * (1 - pu) * k)
        ev_fx.site_icon(stage, c, ring_col, ev["icon"] * 0.95)

    nc = stage.point(ev["new_capital"])
    proc = smooth(ramp(t, ev["proclaim_time"], ev["proclaim_time"] + 0.85))
    ev_fx.site_icon(stage, nc, stage.color("side_a") if proc > 0.3 else stage.color("fire"), ev["icon"] * 1.15)
    if proc > 0.02:
        nz = stage.ground(*nc) + 0.4
        h = ev["cap_height"] * proc
        stage.solids.frustum((nc[0], nc[1], nz), ev["icon"] * 1.05, ev["icon"] * 0.72, h * 0.35, (*stage.color("paper"), 0.98), outline=0.5)
        stage.solids.frustum((nc[0], nc[1], nz + h * 0.35), ev["icon"] * 0.62, ev["icon"] * 0.25, h * 0.65, (*stage.color("side_a"), 0.98), outline=0.5)
        pulse_r = ev["icon"] * (0.48 + 0.1 * math.sin(t * 6.0))
        stage.solids.sphere(np.array([nc[0], nc[1], nz + h + pulse_r]), pulse_r * proc, (*stage.color("gold"), 1.0), outline=0.45)
        for wave_idx in range(2):
            age = ((t - ev["proclaim_time"] + wave_idx * 0.9) % 1.8) / 1.8
            cv.ring(nc, ev["proclaim_radius"] * (0.2 + 0.8 * age), 1.8, stage.color("paper") if wave_idx == 0 else stage.color("side_a"), 0.9 * (1 - age) * proc)
