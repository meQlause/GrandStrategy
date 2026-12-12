import numpy as np
from scipy.ndimage import distance_transform_edt


def block_mean(arr, factor):
    if factor == 1:
        return arr
    h, w = arr.shape
    return arr.reshape(h // factor, factor, w // factor, factor).mean(axis=(1, 3))


def signed_distance(mask_ss, factor):
    if not mask_ss.any() or mask_ss.all():
        far = 1e4 if mask_ss.all() else -1e4
        return np.full((mask_ss.shape[0] // factor, mask_ss.shape[1] // factor), far, dtype=np.float32)
    inside = distance_transform_edt(mask_ss)
    outside = distance_transform_edt(~mask_ss)
    signed = np.where(mask_ss, inside - 0.5, -(outside - 0.5)).astype(np.float32)
    return block_mean(signed, factor) / factor


def unsigned_distance(mask_ss, factor):
    if not mask_ss.any():
        return np.full((mask_ss.shape[0] // factor, mask_ss.shape[1] // factor), 1e4, dtype=np.float32)
    dist = distance_transform_edt(~mask_ss).astype(np.float32)
    return block_mean(dist, factor) / factor


def nearest_indices(valid):
    _, idx = distance_transform_edt(~valid, return_indices=True)
    return idx


def encode_signed(dist_px, range_px):
    return np.clip(0.5 + 0.5 * dist_px / range_px, 0.0, 1.0)


def to_u8(value):
    return np.round(np.clip(value, 0.0, 1.0) * 255.0).astype(np.uint8)
