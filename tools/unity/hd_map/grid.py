from dataclasses import dataclass

import numpy as np

from .config import PLANE_WIDTH_KM, CORE, GUTTER, LEVEL0_H, LEVEL0_W, MARGIN, TILE


@dataclass(frozen=True)
class TileSpec:
    level: int
    gx: int
    gy: int
    tiles_u: int
    tiles_v: int
    out_w: int
    out_h: int
    du: float
    dv: float
    u0: float
    v0: float
    gutter: int

    @property
    def pixel_km(self):
        return PLANE_WIDTH_KM * self.du

    def source_factor(self, source_cell_km):
        ratio = max(self.pixel_km / source_cell_km, 1.0)
        return 2 ** int(np.floor(np.log2(ratio)))

    @property
    def tile_id(self):
        return f"L{self.level}_{self.gx}_{self.gy}"

    @property
    def comp_w(self):
        return self.out_w + 2 * MARGIN

    @property
    def comp_h(self):
        return self.out_h + 2 * MARGIN

    def core_uv_rect(self):
        du_t = 1.0 / self.tiles_u
        dv_t = 1.0 / self.tiles_v
        return self.gx * du_t, self.gy * dv_t, (self.gx + 1) * du_t, (self.gy + 1) * dv_t

    def edge_uv(self):
        return self.u0 + (-MARGIN - self.gutter) * self.du, self.v0 + (-MARGIN - self.gutter) * self.dv

    def uv_grid(self):
        iu = np.arange(self.comp_w) - MARGIN - self.gutter + 0.5
        iv = np.arange(self.comp_h) - MARGIN - self.gutter + 0.5
        u = self.u0 + iu * self.du
        v = self.v0 + iv * self.dv
        return np.meshgrid(u, v)


def level_tiles(level):
    return (1, 1) if level == 0 else (8 * 2**level, 4 * 2**level)


def make_spec(level, gx, gy):
    tiles_u, tiles_v = level_tiles(level)
    if level == 0:
        return TileSpec(0, 0, 0, 1, 1, LEVEL0_W, LEVEL0_H, 1.0 / LEVEL0_W, 1.0 / LEVEL0_H, 0.0, 0.0, 0)
    du = 1.0 / (tiles_u * CORE)
    dv = 1.0 / (tiles_v * CORE)
    return TileSpec(level, gx, gy, tiles_u, tiles_v, TILE, TILE, du, dv, gx * CORE * du, gy * CORE * dv, GUTTER)


def all_specs(level):
    tiles_u, tiles_v = level_tiles(level)
    return [make_spec(level, gx, gy) for gy in range(tiles_v) for gx in range(tiles_u)]
