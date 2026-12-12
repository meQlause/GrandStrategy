import math

import numpy as np

A1, A2, A3, A4 = 1.340264, -0.081106, 0.000893, 0.003796
K3 = math.sqrt(3.0)


class EqualEarth:
    def __init__(self, lon0=0.0, radius_km=6371.0):
        self.lon0, self.r = lon0, radius_km

    def wrap(self, lon):
        return (np.asarray(lon, float) - self.lon0 + 180.0) % 360.0 - 180.0

    def xy(self, lon, lat):
        lam = np.radians(self.wrap(lon))
        th = np.arcsin(K3 / 2 * np.sin(np.radians(lat)))
        t2, t6 = th ** 2, th ** 6
        x = 2 * K3 * lam * np.cos(th) / (3 * (A1 + 3 * A2 * t2 + t6 * (7 * A3 + 9 * A4 * t2)))
        y = th * (A1 + A2 * t2 + t6 * (A3 + A4 * t2))
        return self.r * x, self.r * y

    def inverse(self, x, y):
        y = np.asarray(y, float) / self.r
        x = np.asarray(x, float) / self.r
        th = y / A1
        for _ in range(8):
            t2, t6 = th ** 2, th ** 6
            f = th * (A1 + A2 * t2 + t6 * (A3 + A4 * t2)) - y
            d = A1 + 3 * A2 * t2 + t6 * (7 * A3 + 9 * A4 * t2)
            th = th - f / d
        t2, t6 = th ** 2, th ** 6
        lat = np.degrees(np.arcsin(2 * np.sin(th) / K3))
        lam = 3 * x * (A1 + 3 * A2 * t2 + t6 * (7 * A3 + 9 * A4 * t2)) / (2 * K3 * np.cos(th))
        return np.degrees(lam) + self.lon0, lat

    def half_width(self, lat):
        return self.xy(self.lon0 + 180.0 - 1e-9, lat)[0]
