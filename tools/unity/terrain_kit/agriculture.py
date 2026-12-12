import numpy as np

from terrain_kit import noise, vegetation
from terrain_kit.surface import Surface, mix, ramp


def palette_pick(values, palette):
    colors = np.array(palette, dtype=np.float64) / 255.0
    slot = np.minimum((values * len(colors)).astype(int), len(colors) - 1)
    return colors[slot]


def furrows(rng, size, field_index, count):
    angle = rng.random(count) * np.pi
    freq = 380.0 + rng.random(count) * 260.0
    axis = (np.arange(size) + 0.5) / size
    grid_x, grid_y = np.meshgrid(axis, axis)
    along = grid_x * np.cos(angle[field_index]) + grid_y * np.sin(angle[field_index])
    return 0.5 + 0.5 * np.sin(along * freq[field_index] * 2.0 * np.pi)


def organic_fields(rng, size, cells):
    points = noise.jittered_points(rng, cells, 1.0)
    bend = noise.spectral_noise(rng, size, (2, 16), 1.3)
    dist, index = noise.worley(points, size, 2)
    offsets = (bend, np.roll(bend, size // 3, axis=0))
    edge = noise.warp_with_order(dist[..., 1] - dist[..., 0], offsets, 0.01, 1)
    field = noise.warp_with_order(index[..., 0].astype(np.float64), offsets, 0.01, 0)
    return np.rint(field).astype(int) % len(points), edge * cells, len(points)


def section_fields(rng, size, sections):
    axis = (np.arange(size) + 0.5) / size * sections
    grid_x, grid_y = np.meshgrid(axis, axis)
    cell_x, cell_y = np.floor(grid_x).astype(int), np.floor(grid_y).astype(int)
    split = rng.integers(0, 3, (sections, sections))[cell_y, cell_x]
    local_x, local_y = grid_x - cell_x, grid_y - cell_y
    sub_x = np.where(split >= 1, (local_x * 2).astype(int), 0)
    sub_y = np.where(split == 2, (local_y * 2).astype(int), 0)
    field = ((cell_y * sections + cell_x) * 4 + sub_y * 2 + sub_x).astype(int)
    edge_x = np.minimum(local_x, 1.0 - local_x)
    edge_y = np.minimum(local_y, 1.0 - local_y)
    edge_x = np.where(split >= 1, np.minimum(edge_x, np.abs(local_x - 0.5)), edge_x)
    edge_y = np.where(split == 2, np.minimum(edge_y, np.abs(local_y - 0.5)), edge_y)
    return field, np.minimum(edge_x, edge_y) * 4.0, sections * sections * 4


def pivots(rng, size, sections, share):
    axis = (np.arange(size) + 0.5) / size * sections
    grid_x, grid_y = np.meshgrid(axis, axis)
    cell_x, cell_y = np.floor(grid_x).astype(int), np.floor(grid_y).astype(int)
    chosen = rng.random((sections, sections))[cell_y, cell_x] < share
    radius = np.hypot(grid_x - cell_x - 0.5, grid_y - cell_y - 0.5)
    return chosen & (radius < 0.47), radius


def cropland(rng, size, params):
    if params["layout"] == "sections":
        field, edge, count = section_fields(rng, size, params["sections"])
    else:
        field, edge, count = organic_fields(rng, size, params["cells"])
    crop = palette_pick(rng.random(count)[field], params["palette"])
    crop = crop * (1.0 - params["uniformity"]) + crop.mean(axis=(0, 1)) * params["uniformity"]
    rows = furrows(rng, size, field, count)
    vigor = noise.spectral_noise(rng, size, (4, 50), 1.0)
    furrow = params["furrow"]
    color = crop * (1.0 - furrow + furrow * rows[..., None]) * (0.92 + 0.16 * vigor[..., None])
    if params.get("pivot_share", 0.0) > 0.0:
        circle, _ = pivots(rng, size, params["sections"], params["pivot_share"])
        color = mix(color, palette_pick(vigor, params["pivot_palette"]), circle.astype(float))
    hedge = np.clip(1.0 - edge / params["edge_width"], 0.0, 1.0)
    color = mix(color, ramp(vigor, params["edge_ramp"]), hedge * params["edge_strength"])
    color = mix(color, zone_tint(rng, size, params), 0.35)
    woods, villages = countryside(rng, size, params)
    color = mix(color, np.array(params["wood_color"]) / 255.0, woods)
    color = mix(color, np.array(params["village_color"]) / 255.0, villages)
    height = rows * furrow + vigor * 0.3 + hedge * params["edge_height"] + woods * 0.5 + villages * 0.3
    return Surface(color, height, 0.9)


def zone_tint(rng, size, params):
    zones = noise.spectral_noise(rng, size, (2, 9), 1.3)
    return palette_pick(zones, params["zone_palette"])


def countryside(rng, size, params):
    patches = noise.spectral_noise(rng, size, (3, 40), 1.1)
    canopy = vegetation.crowns(rng, size, 520, 0.95)
    woods = np.clip((patches - (1.0 - params["wood_share"])) * 12.0, 0.0, 1.0) * np.clip(canopy * 3.0, 0.0, 1.0)
    points = noise.jittered_points(rng, params["village_cells"], 1.0)
    dist, _ = noise.worley(points, size, 1)
    villages = np.clip(1.0 - dist[..., 0] * size / params["village_radius"], 0.0, 1.0)
    return woods, np.clip(villages * 2.0, 0.0, 1.0)
