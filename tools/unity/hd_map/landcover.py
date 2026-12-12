import numpy as np
from scipy.ndimage import gaussian_filter

from .config import GROUP_NAMES, IGBP_TO_GROUPS
from .fields import nearest_indices
from .sampling import sample_channels

GROUP_COUNT = len(GROUP_NAMES)
SNOW = GROUP_NAMES.index("snow_ice")
GRASS = GROUP_NAMES.index("grass_savanna")
ANTARCTIC_LAT = -60.0
WARP_AMPLITUDE_DEG = 0.007
SMOOTH_SIGMA_PX = 0.7
FILL_SIGMA_PX = 5.0
SMOOTH_MIN_LEVEL = 3
SMOD_CODES = {30: 255, 23: 200, 22: 160, 21: 120, 13: 80, 12: 50, 11: 30}


def igbp_lut():
    lut = np.zeros((256, GROUP_COUNT + 1), dtype=np.float32)
    for cls, groups in IGBP_TO_GROUPS.items():
        for group, weight in groups.items():
            lut[cls, group] = weight
        lut[cls, GROUP_COUNT] = 1.0
    return lut


def smod_lut():
    lut = np.zeros(256, dtype=np.float32)
    for code, value in SMOD_CODES.items():
        lut[code] = value
    return lut


def warp_noise(lon, lat):
    rng = np.random.default_rng(7)
    ox = np.zeros_like(lon)
    oy = np.zeros_like(lon)
    for _ in range(6):
        wavelength = rng.uniform(0.04, 0.14)
        angle = rng.uniform(0.0, 2.0 * np.pi)
        phase = rng.uniform(0.0, 2.0 * np.pi, 2)
        k = 2.0 * np.pi / wavelength
        arg = k * (np.cos(angle) * lon + np.sin(angle) * lat)
        ox += np.sin(arg + phase[0]) / 6.0 ** 0.5
        oy += np.sin(arg * 0.93 + phase[1]) / 6.0 ** 0.5
    return ox * WARP_AMPLITUDE_DEG, oy * WARP_AMPLITUDE_DEG


def fill_invalid(values, valid, default):
    if not valid.any():
        values[:] = default[:, None, None]
        return values
    if valid.all():
        return values
    idx = nearest_indices(valid)
    filled = values[:, idx[0], idx[1]]
    blurred = np.stack([gaussian_filter(c, FILL_SIGMA_PX) for c in filled])
    return np.where(valid[None], values, blurred)


def group_weights(rasters, spec, lon, lat):
    ox, oy = warp_noise(lon, lat)
    lut = igbp_lut()
    out = sample_channels(
        [rasters["hybmap"]], lon + ox, lat + oy,
        lambda w: lut[w.view(np.uint8)].transpose(2, 0, 1),
        spec.source_factor(rasters["hybmap"].cell_km),
    )
    valid = out[GROUP_COUNT] > 0.05
    weights = out[:GROUP_COUNT] / np.maximum(out[GROUP_COUNT], 1e-6)
    default = np.zeros(GROUP_COUNT, dtype=np.float32)
    default[GRASS] = 1.0
    weights = fill_invalid(weights, valid, default)
    polar = lat < ANTARCTIC_LAT
    weights[:, polar] = 0.0
    weights[SNOW, polar] = 1.0
    return weights


def smooth_weights(weights, spec):
    if spec.level < SMOOTH_MIN_LEVEL:
        return weights
    blurred = np.stack([gaussian_filter(w, SMOOTH_SIGMA_PX) for w in weights])
    return blurred / np.maximum(blurred.sum(axis=0), 1e-6)


def tint_colors(rasters, spec, lon, lat):
    def channels(rgb, elevation):
        valid = (elevation > 0).astype(np.float32)
        return np.concatenate([rgb.transpose(2, 0, 1) * valid[None], valid[None]], axis=0)

    factor = spec.source_factor(rasters["bluemarble"].cell_km)
    out = sample_channels([rasters["bluemarble"], rasters["etopo"]], lon, lat, channels, factor)
    valid = out[3] > 0.02
    rgb = out[:3] / np.maximum(out[3], 1e-6)
    return fill_invalid(rgb, valid, np.array([128.0, 128.0, 128.0], dtype=np.float32))


def built_density(rasters, spec, lon, lat):
    factor = spec.source_factor(rasters["built"].cell_km)
    return sample_channels([rasters["built"]], lon, lat, lambda w: w[None].astype(np.float32) / 255.0, factor)[0]


def urban_class(rasters, spec, lon, lat):
    lut = smod_lut()
    factor = spec.source_factor(rasters["smod"].cell_km)
    return sample_channels(
        [rasters["smod"]], lon, lat, lambda w: lut[w][None], factor, order=0, reduce="max"
    )[0]
