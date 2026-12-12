import json
import math
import sys

import numpy as np

from .config import REPO

sys.path.insert(0, str(REPO / "tools" / "blender" / "worldmap"))
sys.path.insert(0, str(REPO / "tools" / "unity"))
from world_proj import EqualEarth  # noqa: E402
from build_map_textures import make_blender_camera  # noqa: E402

SENSOR_W = 36.0


class WorldCamera:
    def __init__(self):
        cfg = json.loads((REPO / "tools/blender/worldmap/world.json").read_text(encoding="utf-8"))
        self.view = cfg["views"]["world_z0"]
        self.proj = EqualEarth(self.view["lon0"])
        self.scalar_project, self.unproject = make_blender_camera(self.view, self.proj)
        cam = self.view["camera"]
        ren = self.view["render"]
        cx, cy = self.proj.xy(cam["lon"], cam["lat"])
        aspect = ren["width"] / ren["height"]
        self.tan_hx = (SENSOR_W * 0.5) / float(cam["focal"])
        self.tan_hy = self.tan_hx / aspect
        dist = cam["width_km"] / (2.0 * self.tan_hx)
        tilt = math.radians(cam["tilt"])
        self.cos_t, self.sin_t = math.cos(tilt), math.sin(tilt)
        self.pos = (cx, cy - self.sin_t * dist, self.cos_t * dist)
        self.y_max = float(self.proj.xy(0.0, 90.0)[1])

    def project(self, lon, lat):
        wx, wy = self.proj.xy(lon, lat)
        dx = wx - self.pos[0]
        dy = wy - self.pos[1]
        dz = -self.pos[2]
        ry = self.cos_t * dy + self.sin_t * dz
        depth = -(-self.sin_t * dy + self.cos_t * dz)
        u = 0.5 + (dx / (depth * self.tan_hx)) * 0.5
        v = 0.5 - (ry / (depth * self.tan_hy)) * 0.5
        return u, v

    def uv_to_lonlat(self, u, v):
        wx, wy = self.unproject(u, v)
        wyc = np.clip(wy, -self.y_max, self.y_max)
        with np.errstate(invalid="ignore", divide="ignore"):
            lon, lat = self.proj.inverse(wx, wyc)
        lon = np.nan_to_num(lon, nan=0.0)
        inside = (np.abs(lon) <= 180.0) & (np.abs(wy) <= self.y_max)
        return np.clip(lon, -180.0, 180.0), np.clip(lat, -90.0, 90.0), inside, wx, wy
