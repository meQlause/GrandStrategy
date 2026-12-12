import numpy as np

import ev_util


class Lights:
    def __init__(self, stage):
        cfg, cv, hf = stage.ev["lights"], stage.canvas, stage.hf
        rng = np.random.default_rng(cfg["seed"])
        urban = hf.sample(hf.urban, cv.X, cv.Y)
        self.block = rng.random(cv.X.shape)
        gx, gy = (cv.X // cfg["district_km"]).astype(np.int64), (cv.Y // cfg["district_km"]).astype(np.int64)
        self.district = (((gx * 73856093) ^ (gy * 19349663)) % 1000) / 1000.0
        self.base = ((urban > cfg["threshold"]) & (self.block < np.clip(urban * cfg["density"], 0, 1))).astype(np.float32)
        self.paths = [[stage.proj.xy(*p) for p in n["points"]] for n in stage.world["networks"] if n["kind"] in ("road", "rail")]
        self.harbours = [stage.proj.xy(h["lon"], h["lat"]) for h in stage.world["harbours"]]
        self.cfg = cfg

    def city_power(self, stage, energy):
        cv, cities = stage.canvas, stage.cities
        if not energy:
            return np.ones(cv.X.shape, np.float32)
        names = list(cities)
        best = np.full(cv.X.shape, np.inf, np.float32)
        power = np.ones(cv.X.shape, np.float32)
        for name in names:
            x, y = cities[name]
            d = np.hypot(cv.X - x, cv.Y - y)
            closer = d < best
            best[closer] = d[closer]
            power[closer] = self.share(energy.get(name, 1.0), self.district[closer])
        return power

    def share(self, energy, district):
        return np.clip((energy - district) * 6.0 + 0.5, 0, 1) if energy < 1.0 else np.ones_like(district)

    def paint(self, stage, power):
        cv, cfg = stage.canvas, self.cfg
        lit = self.base * power
        glow = np.clip(cv.blur(lit, cfg["glow_km"]) * cfg["glow_gain"], 0, 1)
        cv.flat(glow, stage.color("lamp"), cfg["glow_alpha"])
        cv.flat(lit, stage.color("lamp_core"), 0.95)
        for path in self.paths:
            self.paint_path(stage, path, power)
        for c in self.harbours:
            cv.disc(c, cfg["road_width"] * 2.2, stage.color("lamp_core"), 0.95)

    def paint_path(self, stage, path, power):
        cv = stage.canvas
        total = ev_util.path_length(path)
        run = None
        for s in np.arange(0.0, total, self.cfg["piece_km"]):
            x, y = ev_util.along(path, s + self.cfg["piece_km"] / 2)
            j, i = int((x - cv.x0) / cv.px), int((y - cv.y0) / cv.px)
            ok = 0 <= i < cv.h and 0 <= j < cv.w and power[i, j] > 0.5
            if ok and run is None:
                run = s
            if run is not None and (not ok or s + self.cfg["piece_km"] >= total):
                cv.line(ev_util.sub_path(path, run, min(total, s + self.cfg["piece_km"])), self.cfg["road_width"], stage.color("lamp"), 0.8)
                run = None
