import math

import numpy as np

import ev_fx
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


class OccupiedTerritory(Territory):
    def __init__(self, stage, cfg):
        super().__init__(stage, cfg)
        self.occupied = np.isin(self.ids, cfg["occupied"])

    def controller(self, t):
        return np.where(self.occupied, 0, 1)


def setup(stage):
    stage.territory = OccupiedTerritory(stage, stage.ev["territory"])
    stage.logistics = [stage.point(p) for p in stage.ev["logistics"]["path"]]
    stage.log_len = ev_util.path_length(stage.logistics)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    draw_logistics(stage, t)
    draw_ambushes(stage, t)
    draw_guerrillas(stage, t)


def draw_logistics(stage, t):
    cfg, cv = stage.ev["logistics"], stage.canvas
    pts, total = stage.logistics, stage.log_len
    cuts = sorted(cfg["cuts"], key=lambda c: c["at"])
    first_cut = min((c["at"] for c in cuts if t >= c["time"]), default=1.0)
    active_len = total * first_cut
    if active_len > 1.0:
        active = ev_util.sub_path(pts, 0.0, active_len)
        cv.inked(active, cfg["width"], stage.color("side_a"), stage.color("ink"), 0.92, outline=0.45)
        ev_fx.flow_dots(stage, active, stage.color("paper"), t, cfg["speed"], cfg["spacing"], cfg["width"] * 0.45, 0.95)
    for k in range(cfg["convoys"]):
        s = (k * (total / cfg["convoys"]) + t * cfg["convoy_speed"]) % total
        if s < active_len - cfg["gap"]:
            p = ev_util.along(pts, s)
            q = ev_util.along(pts, min(total, s + 2.0))
            ev_fx.token(stage, p, stage.color("side_a"), size=cfg["token_size"], height=cfg["token_height"], yaw=math.atan2(q[1] - p[1], q[0] - p[0]))
    if first_cut < 1.0:
        severed = ev_util.sub_path(pts, active_len, total)
        cv.line(severed, cfg["width"] * 0.85, stage.color("warn"), 0.72, dash=(3.2, 2.8))
    for c in cuts:
        u = smooth(ramp(t, c["time"], c["time"] + 0.4))
        if u <= 0.02:
            continue
        p = ev_util.along(pts, total * c["at"])
        ev_fx.cross(stage, p, cfg["cross"], stage.color("warn"), cfg["width"] * 0.9, u)
        ev_fx.blast(stage, p, t - c["time"], cfg["cross"] * 1.35, 0.95)
        ev_fx.rising_smoke(stage, p, t - c["time"], 3, cfg["cross"] * 0.5, cfg["cross"] * 2.4, life=2.6)


def draw_ambushes(stage, t):
    ev, cv = stage.ev, stage.canvas
    for a in ev["ambushes"]:
        start = stage.point(a["from"])
        end = ev_util.along(stage.logistics, stage.log_len * a["at"])
        u = smooth(ramp(t, a["start"], a["hit"]))
        fade = 1.0 - smooth(ramp(t, a["hit"] + 0.3, a["hit"] + 1.2))
        if u > 0.02 and fade > 0.02:
            pts = ev_util.bulge(start, end, a["bend"])
            cv.arrow(pts, u, a["width"], stage.color("fire"), stage.color("ink"), 0.95 * fade, head=a["width"] * 2.8)


def draw_guerrillas(stage, t):
    ev, cv = stage.ev, stage.canvas
    for cell in ev["cells"]:
        k = smooth(ramp(t, cell["start"], cell["start"] + 0.6))
        if k <= 0.02:
            continue
        c = stage.point(cell["at"])
        r = cell["radius"] * k
        sl = cv.box_window(c, r * 1.4 + cv.px * 2)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
        cv.over(cov, stage.color("side_b"), 0.32 * k, sl)
        cv.hatch(cov, stage.color("fire"), 0.65 * k, 3.0, 1.0, -45.0, sl=sl)
        cv.ring(c, r, 1.3, stage.color("fire"), 0.92 * k)
        pulse_u = ((t - cell["start"]) % 1.1) / 1.1
        cv.ring(c, r * (0.4 + 0.95 * pulse_u), 1.1, stage.color("paper"), 0.88 * (1 - pulse_u) * k)
        ev_fx.site_icon(stage, c, stage.color("fire"), ev["icon"] * k, k)
        z = stage.ground(*c) + 0.35
        h = ev["beacon_height"] * k
        stage.solids.frustum((c[0], c[1], z), ev["icon"] * 0.75, ev["icon"] * 0.35, h, (*stage.color("fire"), 0.98), outline=0.45)
        stage.solids.sphere(np.array([c[0], c[1], z + h + ev["icon"] * 0.35]), ev["icon"] * 0.45 * (0.85 + 0.2 * math.sin(t * 7 + cell["start"])), (*stage.color("paper"), 1.0), outline=0.3)
