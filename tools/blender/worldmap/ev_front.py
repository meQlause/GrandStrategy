import numpy as np

import ev_util
from ev_util import ramp, smooth


class Territory:
    def __init__(self, stage, cfg):
        self.stage, self.cfg = stage, cfg
        cv = stage.canvas
        seeds = np.array([stage.point(p["at"]) for p in cfg["provinces"]], np.float32)
        best = np.full(cv.X.shape, np.inf, np.float32)
        self.ids = np.zeros(cv.X.shape, np.int16)
        for i, (sx, sy) in enumerate(seeds):
            d = (cv.X - sx) ** 2 + (cv.Y - sy) ** 2
            closer = d < best
            best[closer], self.ids[closer] = d[closer], i
        self.owner = np.array([0 if p["owner"] == "A" else 1 for p in cfg["provinces"]])
        self.land = stage.land
        self.span = [self.extent(f["p"], f.get("dir", 1)) for f in cfg["flips"]]
        self.border = self.edges(self.ids) & self.land

    def extent(self, p, direction):
        cv, m = self.stage.canvas, self.ids == p
        xs = cv.X[m]
        u = (cv.X - xs.min()) / max(xs.max() - xs.min(), 1e-6)
        return np.where(m, u if direction > 0 else 1 - u, 2.0)

    def edges(self, field):
        return (field != np.roll(field, 1, 0)) | (field != np.roll(field, 1, 1))

    def controller(self, t):
        ctrl = self.owner[self.ids].copy()
        for f, u in zip(self.cfg["flips"], self.span):
            k = smooth(ramp(t, f["start"], f["end"]))
            if k > 0:
                ctrl[u < k] = 0 if f["to"] == "A" else 1
        return ctrl

    def paint(self, t):
        s, cv, cfg = self.stage, self.stage.canvas, self.cfg
        ctrl = self.controller(t)
        owner = self.owner[self.ids]
        cols = [s.color(cfg["sides"]["A"]), s.color(cfg["sides"]["B"])]
        for side in (0, 1):
            cv.flat((self.land & (owner == side)).astype(np.float32), cols[side], cfg["fill_alpha"])
        for side in (0, 1):
            occ = (self.land & (ctrl == side) & (owner != side)).astype(np.float32)
            cv.hatch(occ, cols[side], 0.6, cfg["stripe_pitch"], cfg["stripe_width"], 45.0)
        cv.flat(cv.grow(self.border, cv.px * 1.5) * self.land, s.color("ink"), cfg["border_alpha"])
        self.front(ctrl, t)
        return ctrl

    def front(self, ctrl, t):
        s, cv, cfg = self.stage, self.stage.canvas, self.cfg
        front = (self.edges(ctrl) & self.land).astype(np.float32)
        band = (cv.blur(front, cfg["hatch_band"]) > 0.02) & (ctrl == (0 if cfg["attacker"] == "A" else 1)) & self.land
        cv.hatch(band.astype(np.float32), s.color("ink"), 0.7, cfg["hatch_pitch"], cfg["hatch_width"], -45.0)
        cv.flat(cv.grow(front, cfg["front_width"]), s.color("paper"), 0.9)
        cv.flat(cv.grow(front, cfg["front_width"] * 0.6), s.color("ink"), 1.0)
