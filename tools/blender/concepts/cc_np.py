import numpy as np

F32 = np.float32


def hex_rgb(text):
    text = text.lstrip("#")
    return np.array([int(text[i:i + 2], 16) / 255.0 for i in (0, 2, 4)], dtype=F32)


def smoothstep(edge0, edge1, value):
    t = np.clip((value - edge0) / (edge1 - edge0), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def lerp(base, target, amount):
    if np.ndim(amount) == np.ndim(base) - 1:
        amount = amount[..., None]
    return base + (target - base) * amount


def axis_weights(size_in, size_out):
    pos = (np.arange(size_out, dtype=F32) + 0.5) * size_in / size_out - 0.5
    pos = np.clip(pos, 0, size_in - 1)
    low = np.floor(pos).astype(np.int32)
    high = np.minimum(low + 1, size_in - 1)
    return low, high, (pos - low).astype(F32)


def resize(arr, height, width):
    y0, y1, fy = axis_weights(arr.shape[0], height)
    x0, x1, fx = axis_weights(arr.shape[1], width)
    arr = arr.astype(F32)
    rows = arr[y0] + (arr[y1] - arr[y0]) * (fy[:, None, None] if arr.ndim == 3 else fy[:, None])
    fxx = fx[None, :, None] if arr.ndim == 3 else fx[None, :]
    return rows[:, x0] + (rows[:, x1] - rows[:, x0]) * fxx


def nearest(arr, height, width):
    ys = (np.arange(height) * arr.shape[0] // height).astype(np.int32)
    xs = (np.arange(width) * arr.shape[1] // width).astype(np.int32)
    return arr[ys][:, xs]


def box_blur_axis(arr, radius, axis):
    pad = [(0, 0)] * arr.ndim
    pad[axis] = (radius + 1, radius)
    padded = np.pad(arr, pad, mode="edge")
    csum = np.cumsum(padded, axis=axis, dtype=np.float64)
    size = arr.shape[axis]
    hi = np.take(csum, np.arange(2 * radius + 1, 2 * radius + 1 + size), axis=axis)
    lo = np.take(csum, np.arange(0, size), axis=axis)
    return ((hi - lo) / (2 * radius + 1)).astype(F32)


def blur(arr, radius, passes=3):
    radius = max(1, int(radius))
    for _ in range(passes):
        arr = box_blur_axis(box_blur_axis(arr, radius, 0), radius, 1)
    return arr


def value_noise(shape, cell, seed):
    rng = np.random.default_rng(seed)
    grid = rng.random((shape[0] // cell + 3, shape[1] // cell + 3)).astype(F32)
    full = resize(grid, (grid.shape[0]) * cell, (grid.shape[1]) * cell)
    return full[cell:cell + shape[0], cell:cell + shape[1]]


def fbm(shape, cell, seed, octaves=4):
    total = np.zeros(shape, F32)
    amp, norm = 1.0, 0.0
    for octave in range(octaves):
        size = max(2, cell >> octave)
        total += amp * value_noise(shape, size, seed + octave * 101)
        norm += amp
        amp *= 0.5
    return total / norm


def hash01(ix, iy, seed):
    with np.errstate(over="ignore"):
        h = ix.astype(np.uint32) * np.uint32(0x27D4EB2D) + iy.astype(np.uint32) * np.uint32(0x165667B1)
        h = h + np.uint32(seed * 0x9E3779B1 & 0xFFFFFFFF)
        h ^= h >> np.uint32(15)
        h *= np.uint32(0x2C1B3C6D)
        h ^= h >> np.uint32(12)
        h *= np.uint32(0x297A2D39)
        h ^= h >> np.uint32(15)
    return (h & np.uint32(0xFFFFFF)).astype(F32) / F32(0xFFFFFF)


def grid_coords(shape):
    yy, xx = np.mgrid[0:shape[0], 0:shape[1]]
    return yy.astype(F32), xx.astype(F32)

