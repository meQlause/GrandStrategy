import numpy as np
from scipy.ndimage import gaussian_filter

from .config import (
    AO_DIRECTIONS, AO_RADIUS_PX, EXAGGERATION, HEIGHT_OFFSET_M, HEIGHT_STEP_M,
    SUN_ALTITUDE_DEG, SUN_AZIMUTH_DEG,
)
from .sampling import sample_channels

OCEAN_RELIEF_SCALE = 0.25
SWISS_AZIMUTHS = (225.0, 270.0, 315.0, 360.0)
SWISS_WEIGHTS = (0.2, 0.3, 0.3, 0.2)
SWISS_ALTITUDE_DEG = 45.0
SLOPE_FULL = 0.5
AO_STEPS = (1, 2, 3, 4, 6, 8, 11, 14, 18, 23, 28)


def sample_height(rasters, spec, lon, lat):
    factor = spec.source_factor(rasters["etopo"].cell_km)
    return sample_channels([rasters["etopo"]], lon, lat, lambda w: w[None], factor, order=3)[0]


def encode_height(height):
    value = np.clip(np.round((height - HEIGHT_OFFSET_M) / HEIGHT_STEP_M), 0, 65535).astype(np.uint16)
    return (value >> 8).astype(np.uint8), (value & 255).astype(np.uint8)


def coast_consistent_height(height, signed_px):
    return np.where(signed_px > 0, np.maximum(height, 0.5), np.minimum(height, -0.5))


def spacing_m(wx, wy):
    dx = np.gradient(wx, axis=1) * 1000.0
    dy = np.gradient(wy, axis=0) * 1000.0
    return dx, dy


def shading_height(height):
    return np.where(height < 0, height * OCEAN_RELIEF_SCALE, height)


def gradients(height, dx, dy):
    return np.gradient(height, axis=1) / dx, np.gradient(height, axis=0) / dy


def light_vector(azimuth_deg, altitude_deg):
    az, alt = np.radians(azimuth_deg), np.radians(altitude_deg)
    return np.sin(az) * np.cos(alt), np.cos(az) * np.cos(alt), np.sin(alt)


def lambert(nx, ny, nz, light):
    return np.clip(nx * light[0] + ny * light[1] + nz * light[2], 0.0, 1.0)


def exaggerated_normal(ge, gn):
    nx, ny, nz = -EXAGGERATION * ge, -EXAGGERATION * gn, np.ones_like(ge)
    norm = np.sqrt(nx * nx + ny * ny + 1.0)
    return nx / norm, ny / norm, nz / norm


def sun_and_swiss(nx, ny, nz):
    sun = lambert(nx, ny, nz, light_vector(SUN_AZIMUTH_DEG, SUN_ALTITUDE_DEG))
    swiss = sum(
        w * lambert(nx, ny, nz, light_vector(a, SWISS_ALTITUDE_DEG))
        for a, w in zip(SWISS_AZIMUTHS, SWISS_WEIGHTS)
    )
    return sun, swiss


def sky_view(height, dx_m, dy_m):
    mean_dx, mean_dy = float(np.abs(dx_m).mean()), float(np.abs(dy_m).mean())
    total = np.zeros_like(height)
    for k in range(AO_DIRECTIONS):
        ang = 2.0 * np.pi * k / AO_DIRECTIONS
        cx, cy = np.cos(ang), np.sin(ang)
        best = np.zeros_like(height)
        for step in AO_STEPS:
            sx, sy = int(round(step * cx)), int(round(step * cy))
            if sx == 0 and sy == 0:
                continue
            shifted = np.roll(height, (-sy, -sx), axis=(0, 1))
            dist = np.hypot(sx * mean_dx, sy * mean_dy)
            best = np.maximum(best, (shifted - height) * EXAGGERATION / dist)
        total += np.sin(np.arctan(best))
    return gaussian_filter(1.0 - total / AO_DIRECTIONS, 0.8)


def relief_layers(raw_height, wx, wy):
    dx, dy = spacing_m(wx, wy)
    shade_h = shading_height(raw_height)
    ge, gn = gradients(shade_h, dx, dy)
    nx, ny, nz = exaggerated_normal(ge, gn)
    sun, swiss = sun_and_swiss(nx, ny, nz)
    ao = sky_view(shade_h, dx, dy)
    real_ge, real_gn = gradients(np.maximum(raw_height, 0.0), dx, dy)
    slope = np.hypot(real_ge, real_gn) / SLOPE_FULL
    return sun, swiss, nx, ny, ao, slope
