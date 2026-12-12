import numpy as np
from scipy import ndimage
from scipy.spatial import cKDTree


def spectral_noise(rng, size, band, slope=1.0):
    white = rng.standard_normal((size, size))
    spectrum = np.fft.fft2(white)
    fy = np.fft.fftfreq(size)[:, None] * size
    fx = np.fft.fftfreq(size)[None, :] * size
    radius = np.sqrt(fx * fx + fy * fy)
    inside = (radius >= band[0]) & (radius <= band[1])
    weight = np.where(inside, 1.0 / np.maximum(radius, 1.0) ** slope, 0.0)
    field = np.real(np.fft.ifft2(spectrum * weight))
    return normalize(field)


def streaks(rng, size, band, stretch):
    white = rng.standard_normal((size, size))
    fy = np.fft.fftfreq(size)[:, None] * size
    fx = np.fft.fftfreq(size)[None, :] * size
    radius = np.sqrt(fx * fx * stretch * stretch + fy * fy)
    inside = (radius >= band[0]) & (radius <= band[1])
    weight = np.where(inside, 1.0 / np.maximum(radius, 1.0), 0.0)
    return normalize(np.real(np.fft.ifft2(np.fft.fft2(white) * weight)))


def multifractal(rng, size, bands):
    total = np.zeros((size, size))
    weight = np.ones((size, size))
    amplitude = 1.0
    for band in bands:
        layer = ridged(spectral_noise(rng, size, band, 1.0)) ** 2
        total += layer * weight * amplitude
        weight = np.clip(layer * 2.0, 0.0, 1.0)
        amplitude *= 0.5
    return normalize(total)


def normalize(field):
    low = field.min()
    span = field.max() - low
    return (field - low) / span if span > 1e-9 else np.zeros_like(field)


def ridged(field):
    return normalize(1.0 - np.abs(field * 2.0 - 1.0))


def warp(field, offset_x, offset_y, amount):
    return warp_with_order(field, (offset_x, offset_y), amount, 1)


def warp_with_order(field, offsets, amount, order):
    size = field.shape[0]
    grid_y, grid_x = np.mgrid[0:size, 0:size].astype(np.float32)
    coords = [grid_y + (offsets[1] - 0.5) * amount * size, grid_x + (offsets[0] - 0.5) * amount * size]
    return ndimage.map_coordinates(field, coords, order=order, mode="grid-wrap")


def jittered_points(rng, cells, jitter=0.9):
    grid_y, grid_x = np.mgrid[0:cells, 0:cells].astype(np.float64)
    offsets = 0.5 + (rng.random((2, cells, cells)) - 0.5) * jitter
    points = np.stack([(grid_x + offsets[0]) / cells, (grid_y + offsets[1]) / cells], axis=-1)
    return points.reshape(-1, 2) % 1.0


def worley(points, size, neighbours=2):
    tree = cKDTree(points, boxsize=1.0)
    axis = (np.arange(size) + 0.5) / size
    grid_x, grid_y = np.meshgrid(axis, axis)
    query = np.stack([grid_x.ravel(), grid_y.ravel()], axis=-1)
    dist, index = tree.query(query, k=neighbours, workers=-1)
    shape = (size, size, neighbours)
    return dist.reshape(shape), index.reshape(shape)


def blur(field, sigma):
    return ndimage.gaussian_filter(field, sigma, mode="wrap")


def gradient(field):
    grad_x = (np.roll(field, -1, axis=1) - np.roll(field, 1, axis=1)) * 0.5
    grad_y = (np.roll(field, -1, axis=0) - np.roll(field, 1, axis=0)) * 0.5
    return grad_x, grad_y
