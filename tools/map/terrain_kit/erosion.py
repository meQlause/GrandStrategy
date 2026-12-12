import heapq

import numpy as np
from scipy import ndimage

from terrain_kit import noise

NEIGHBOURS = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]


def receivers(height):
    size = height.shape[0]
    flat_index = np.arange(size * size).reshape(size, size)
    best_drop = np.zeros_like(height)
    target = np.full(height.shape, -1, dtype=np.int64)
    for offset_y, offset_x in NEIGHBOURS:
        shifted = np.roll(height, (-offset_y, -offset_x), axis=(0, 1))
        drop = (height - shifted) / np.hypot(offset_y, offset_x)
        better = drop > best_drop
        best_drop = np.where(better, drop, best_drop)
        target = np.where(better, np.roll(flat_index, (-offset_y, -offset_x), axis=(0, 1)), target)
    return target.ravel()


def neighbour_cells(cell, size):
    row, column = divmod(cell, size)
    return [((row + dy) % size) * size + (column + dx) % size for dy, dx in NEIGHBOURS]


def priority_flood(height, outlet_share):
    size = height.shape[0]
    values = height.ravel().tolist()
    filled = list(values)
    threshold = np.quantile(height, outlet_share)
    queue = [(values[cell], cell) for cell in range(len(values)) if values[cell] <= threshold]
    done = bytearray(len(values))
    for _, cell in queue:
        done[cell] = 1
    heapq.heapify(queue)
    while queue:
        level, cell = heapq.heappop(queue)
        for other in neighbour_cells(cell, size):
            if not done[other]:
                done[other] = 1
                filled[other] = max(values[other], level + 1e-6)
                heapq.heappush(queue, (filled[other], other))
    return np.array(filled).reshape(height.shape)


def accumulate(height):
    target = receivers(height).tolist()
    order = np.argsort(height.ravel())[::-1].tolist()
    flow = [1.0] * len(order)
    for cell in order:
        receiver = target[cell]
        if receiver >= 0:
            flow[receiver] += flow[cell]
    return np.array(flow).reshape(height.shape)


def carve(height, passes, depth):
    carved = height.copy()
    rng = np.random.default_rng(int(height.size + height.sum() * 1000) % (2**32))
    for _ in range(passes):
        filled = priority_flood(carved, 0.01)
        meander = noise.blur(rng.standard_normal(height.shape), 3.0) * 0.004
        flow = np.log1p(accumulate(filled + meander))
        channels = noise.normalize(flow) ** 2.2
        carved = noise.blur(carved - channels * depth, 0.6)
    return carved, channels


def eroded_relief(base, work_size, passes, depth):
    factor = work_size / base.shape[0]
    small = ndimage.zoom(base, factor, order=1, mode="grid-wrap")
    carved, channels = carve(small, passes, depth)
    scale = base.shape[0] / work_size
    relief = ndimage.zoom(carved, scale, order=3, mode="grid-wrap")
    rivers = noise.blur(ndimage.zoom(channels, scale, order=1, mode="grid-wrap"), scale * 0.6)
    return noise.normalize(relief), np.clip(rivers, 0.0, 1.0)
