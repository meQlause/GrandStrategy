import numpy as np
from scipy.ndimage import map_coordinates

PAD = 4
WINDOW_LIMIT = 5_000_000


def window_bounds(raster, x, y, pad):
    x0 = max(0, int(np.floor(np.nanmin(x))) - pad)
    x1 = min(raster.cols, int(np.ceil(np.nanmax(x))) + pad + 1)
    y0 = max(0, int(np.floor(np.nanmin(y))) - pad)
    y1 = min(raster.rows, int(np.ceil(np.nanmax(y))) + pad + 1)
    return x0, x1, y0, y1


def reduce_block(arr, f, mode):
    if f == 1:
        return arr
    h, w = arr.shape[-2:]
    ph, pw = (-h) % f, (-w) % f
    if ph or pw:
        arr = np.pad(arr, [(0, 0)] * (arr.ndim - 2) + [(0, ph), (0, pw)], mode="edge")
    shaped = arr.reshape(arr.shape[:-2] + (arr.shape[-2] // f, f, arr.shape[-1] // f, f))
    return shaped.max(axis=(-3, -1)) if mode == "max" else shaped.mean(axis=(-3, -1), dtype=np.float32)


def band_rows(rasters, x, y, factor):
    rows = x.shape[0]
    step = rows
    while step > 8:
        sub_x, sub_y = x[:step], y[:step]
        x0, x1, y0, y1 = window_bounds(rasters[0], sub_x, sub_y, PAD * factor)
        if (x1 - x0) * (y1 - y0) <= WINDOW_LIMIT:
            break
        step //= 2
    return max(step, 1)


def sample_band(rasters, x, y, channel_fn, order, reduce, factor):
    x0, x1, y0, y1 = window_bounds(rasters[0], x, y, PAD * factor)
    x0, y0 = (x0 // factor) * factor, (y0 // factor) * factor
    windows = [np.asarray(r.data[y0:y1, x0:x1]) for r in rasters]
    chans = reduce_block(channel_fn(*windows).astype(np.float32), factor, reduce)
    xr = (x - x0 - (factor - 1) / 2.0) / factor
    yr = (y - y0 - (factor - 1) / 2.0) / factor
    coords = np.stack([yr, xr])
    out = np.empty((chans.shape[0],) + x.shape, dtype=np.float32)
    for c in range(chans.shape[0]):
        out[c] = map_coordinates(chans[c], coords, order=order, mode="nearest", prefilter=order > 1)
    return out


def sample_channels(rasters, lon, lat, channel_fn, factor, order=1, reduce="mean"):
    x, y = rasters[0].pixel_coords(lon, lat)
    step = band_rows(rasters, x, y, factor)
    parts = []
    for r0 in range(0, x.shape[0], step):
        sl = slice(r0, r0 + step)
        parts.append(sample_band(rasters, x[sl], y[sl], channel_fn, order, reduce, factor))
    return np.concatenate(parts, axis=1)
