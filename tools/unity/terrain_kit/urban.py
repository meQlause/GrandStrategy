import numpy as np

from terrain_kit import noise
from terrain_kit.agriculture import palette_pick
from terrain_kit.surface import Surface, mix, ramp


def planned_grid(rng, size, params):
    axis = (np.arange(size) + 0.5) / size
    grid_x, grid_y = np.meshgrid(axis, axis)
    bend = noise.spectral_noise(rng, size, (1, 8), 1.4) - 0.5
    major = params["major"]
    line_x = np.abs(((grid_x + bend * 0.04) * major) % 1.0 - 0.5)
    line_y = np.abs(((grid_y - bend * 0.04) * major) % 1.0 - 0.5)
    return (np.maximum(line_x, line_y) > 0.5 - params["road_width"] * major).astype(float)


def wrapped_offsets(size, centre):
    axis = (np.arange(size) + 0.5) / size
    grid_x, grid_y = np.meshgrid(axis, axis)
    offset_x = (grid_x - centre[0] + 0.5) % 1.0 - 0.5
    offset_y = (grid_y - centre[1] + 0.5) % 1.0 - 0.5
    return offset_x, offset_y


def radial_roads(rng, size, params):
    roads = np.zeros((size, size))
    half_width = params["arterial_width"] * 0.5
    for centre in rng.random((params["centres"], 2)):
        offset_x, offset_y = wrapped_offsets(size, centre)
        radius = np.hypot(offset_x, offset_y)
        angle = np.arctan2(offset_y, offset_x)
        reach = params["reach"]
        for ray in rng.random(params["rays"]) * 2.0 * np.pi:
            across = np.abs(radius * np.sin(angle - ray))
            ahead = radius * np.cos(angle - ray)
            roads = np.maximum(roads, (across < half_width) & (ahead > 0.0) & (ahead < reach))
    return roads


def street_grid(rng, size, params):
    planned = noise.spectral_noise(rng, size, (1, 5), 1.5) > params["planned_share"]
    grid = planned_grid(rng, size, params) * planned
    arterial = radial_roads(rng, size, params)
    return np.maximum(grid * 0.7, arterial)


def roofs(rng, size, cells, palette):
    points = noise.jittered_points(rng, cells, 1.0)
    dist, index = noise.worley(points, size, 2)
    color = palette_pick(rng.random(len(points))[index[..., 0]], palette)
    color = np.stack([noise.blur(color[..., channel], 0.7) for channel in range(3)], axis=-1)
    gap = np.clip((dist[..., 1] - dist[..., 0]) * cells * 4.0, 0.0, 1.0)
    return color, gap


def districts(rng, size, params):
    points = noise.jittered_points(rng, params["district_cells"], 1.0)
    _, index = noise.worley(points, size, 1)
    industrial = rng.random(len(points)) < params["industrial_share"]
    bend = noise.spectral_noise(rng, size, (4, 30), 1.0)
    mask = noise.warp_with_order(industrial[index[..., 0]].astype(float), (bend, np.roll(bend, 7, axis=0)), 0.02, 1)
    return noise.blur(mask, 2.0)


def city(rng, size, params):
    road = street_grid(rng, size, params)
    roof_color, gap = roofs(rng, size, params["roof_cells"], params["roof_palette"])
    density = noise.spectral_noise(rng, size, (2, 20), 1.1)
    green = np.clip((params["green_share"] - density) * 6.0, 0.0, 1.0)
    built = np.clip(gap * 1.5, 0.0, 1.0) * (1.0 - green)
    ground = ramp(density, params["ground_ramp"])
    color = mix(ground, roof_color, built * params["roof_coverage"])
    industry = districts(rng, size, params) * (1.0 - green)
    color = mix(color, np.array(params["industrial_color"]) / 255.0, industry * 0.7)
    color = mix(color, np.array(params["road_color"]) / 255.0, road)
    height = built * 0.6 * (0.5 + density * 0.5) - road * 0.3
    return Surface(color, height, 0.8)
