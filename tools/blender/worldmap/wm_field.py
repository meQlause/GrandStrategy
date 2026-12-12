import math

import numpy as np


def load_dem(path):
    rows = np.genfromtxt(path, delimiter=",", skip_header=2)
    lats, lons = np.unique(rows[:, 0]), np.unique(rows[:, 1])
    grid = rows[:, 2].reshape(len(lats), len(lons))
    return lats, lons, grid


def cubic_axis(a, positions, axis):
    n = a.shape[axis]
    i = np.floor(positions).astype(int).clip(0, n - 2)
    t = (positions - i).reshape([-1 if k == axis else 1 for k in range(a.ndim)])
    p0, p1, p2, p3 = (np.take(a, np.clip(i + o, 0, n - 1), axis=axis) for o in (-1, 0, 1, 2))
    return 0.5 * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t ** 2 + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3)


def resample(a, ny, nx):
    a = cubic_axis(a, np.linspace(0, a.shape[0] - 1, ny), 0)
    return cubic_axis(a, np.linspace(0, a.shape[1] - 1, nx), 1)


def fbm(shape, cells, seed, octaves=4):
    rng = np.random.default_rng(seed)
    total, amp = np.zeros(shape), 1.0
    for o in range(octaves):
        c = cells * 2 ** o
        total += amp * resample(rng.random((max(2, int(c * shape[0] / shape[1])) + 1, c + 1)), *shape)
        amp *= 0.5
    total -= total.min()
    return total / total.max()


def shifted(a, dy, dx, fill):
    h, w = a.shape
    return np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + h, 1 + dx:1 + dx + w]


def distance_to(mask, step_km, iterations):
    limit = iterations * step_km
    d = np.where(mask, 0.0, limit)
    for _ in range(iterations):
        best = d
        for dy, dx, w in ((1, 0, 1), (-1, 0, 1), (0, 1, 1), (0, -1, 1), (1, 1, 1.414), (1, -1, 1.414), (-1, 1, 1.414), (-1, -1, 1.414)):
            best = np.minimum(best, shifted(d, dy, dx, limit) + w * step_km)
        d = best
    return d


def box_blur(a, radius):
    k = max(1, int(radius))
    out = np.pad(a, k, mode="edge")
    for axis in (0, 1):
        c = np.cumsum(np.insert(out, 0, 0, axis=axis), axis=axis)
        hi = np.take(c, np.arange(2 * k + 1, c.shape[axis]), axis=axis)
        lo = np.take(c, np.arange(0, c.shape[axis] - 2 * k - 1), axis=axis)
        out = (hi - lo) / (2 * k + 1)
    return out


def smoothstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


class Heightfield:
    def __init__(self, cfg, dem_path, proj, shot):
        lats, lons, grid = load_dem(dem_path)
        box = shot["terrain_bbox"]
        iy = np.where((lats >= box["lat"][0]) & (lats <= box["lat"][1]))[0]
        ix = np.where((lons >= box["lon"][0]) & (lons <= box["lon"][1]))[0]
        sub = grid[iy[0]:iy[-1] + 1, ix[0]:ix[-1] + 1]
        f = shot["upsample"]
        ny, nx = (sub.shape[0] - 1) * f + 1, (sub.shape[1] - 1) * f + 1
        self.elev = resample(sub, ny, nx)
        self.x = (np.linspace(lons[ix[0]], lons[ix[-1]], nx) - proj.lon0) * proj.kx
        self.y = (np.linspace(lats[iy[0]], lats[iy[-1]], ny) - proj.lat0) * proj.ky
        self.step = float(self.x[1] - self.x[0])
        self.exag, self.sea_flat = shot["exaggeration"], cfg["sea_flatten"]
        self._boost(cfg["volcanoes"], proj, shot)
        self._detail(cfg, shot)
        self._derive(shot)

    def _boost(self, volcanoes, proj, shot):
        gx, gy = np.meshgrid(self.x, self.y)
        self.cone = np.zeros_like(gx)
        for v in volcanoes:
            vx, vy = proj.xy(v["lon"], v["lat"])
            r = np.hypot(gx - vx, gy - vy)
            frac = np.clip(1 - r / v["radius_km"], 0, 1) ** v["profile"]
            cone = v["height_m"] * frac
            self.cone = np.maximum(self.cone, frac)
            crater = v["crater_m"] * np.exp(-(r / v["crater_km"]) ** 2)
            self.elev += np.where(self.elev > -5, cone - crater, 0)

    def _detail(self, cfg, shot):
        noise = fbm(self.elev.shape, shot["detail_cells"], cfg["seed"]) - 0.5
        land = self.elev > 0
        self.elev = np.where(land, self.elev + noise * (0.18 * self.elev + 25) * shot["detail_amp"], self.elev)
        self.elev = np.where(land, np.maximum(self.elev, 0.3), np.minimum(self.elev, -0.3))

    def _derive(self, shot):
        gy, gx = np.gradient(self.elev, self.step)
        self.grad = np.maximum(np.hypot(gx, gy), 3.0)
        land = self.elev > 0
        iterations = shot["coast_iterations"]
        to_land = distance_to(land, self.step, iterations)
        to_sea = distance_to(~land, self.step, iterations)
        self.coast = np.where(land, -to_sea, to_land)
        n1 = fbm(self.elev.shape, shot["field_cells"], 11)
        n2 = fbm(self.elev.shape, shot["field_cells"] * 2, 23)
        self.farm = smoothstep(900, 300, self.elev) * smoothstep(200, 60, self.grad) * smoothstep(0.46, 0.62, n1) * land
        wooded = smoothstep(80, 450, self.elev) * (1 - smoothstep(1900, 2500, self.elev))
        self.forest = np.clip(wooded * (0.55 + 0.6 * n2) + 0.22 * smoothstep(0.62, 0.78, n2), 0, 1) * land * (1 - self.farm) * (1 - smoothstep(0.18, 0.45, self.cone))
        self.valley = box_blur(self.elev, shot["valley_km"] / self.step)

    def z(self, elev):
        return np.where(elev > 0, elev * self.exag / 1000.0, elev * self.sea_flat / 1000.0)

    def sample(self, field, x, y):
        fx = np.clip((np.asarray(x) - self.x[0]) / self.step, 0, len(self.x) - 1.001)
        fy = np.clip((np.asarray(y) - self.y[0]) / self.step, 0, len(self.y) - 1.001)
        ix, iy = fx.astype(int), fy.astype(int)
        tx, ty = fx - ix, fy - iy
        top = field[iy, ix] * (1 - tx) + field[iy, ix + 1] * tx
        bot = field[iy + 1, ix] * (1 - tx) + field[iy + 1, ix + 1] * tx
        return top * (1 - ty) + bot * ty

    def elev_at(self, x, y):
        return self.sample(self.elev, x, y)

    def z_at(self, x, y):
        return self.z(self.elev_at(x, y))

    def inside(self, x, y, margin=0.0):
        return self.x[0] + margin < x < self.x[-1] - margin and self.y[0] + margin < y < self.y[-1] - margin
