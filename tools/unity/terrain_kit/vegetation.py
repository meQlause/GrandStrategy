import numpy as np

from terrain_kit import noise
from terrain_kit.surface import Surface, mix, ramp, tint


def crowns(rng, size, cells, coverage):
    points = noise.jittered_points(rng, cells)
    dist, index = noise.worley(points, size, 1)
    radius = (0.55 + rng.random(len(points)) * 0.45) / cells
    alive = rng.random(len(points)) < coverage
    peak = (0.6 + rng.random(len(points)) * 0.4) * alive
    nearest = index[..., 0]
    shape = np.clip(1.0 - (dist[..., 0] / radius[nearest]) ** 2, 0.0, 1.0)
    return np.sqrt(shape) * peak[nearest]


def valleys(rng, size, scale):
    base = noise.spectral_noise(rng, size, (2, 10), 1.6)
    bend = noise.spectral_noise(rng, size, (3, 12), 1.2)
    lines = noise.ridged(noise.warp(base, bend, bend, 0.08))
    return np.clip((lines - (1.0 - scale)) / scale, 0.0, 1.0)


def forest(rng, size, params):
    canopy = crowns(rng, size, params["cells"], params["coverage"])
    stand = noise.spectral_noise(rng, size, (4, 40), 1.1)
    patches = noise.spectral_noise(rng, size, (6, 60), 0.9)
    cut = valleys(rng, size, 0.06)
    height = canopy * (0.55 + 0.45 * stand) * (1.0 - cut * 0.8) + stand * 0.25
    color = ramp(canopy, params["canopy_ramp"])
    color = mix(color, ramp(patches, params["species_ramp"]), 0.35)
    floor = ramp(patches, params["floor_ramp"])
    color = mix(floor, color, np.clip(canopy * 3.0, 0.0, 1.0) * (1.0 - cut))
    return Surface(tint(color, stand), height, 0.9)


def grassland(rng, size, params):
    broad = noise.spectral_noise(rng, size, (2, 24), 1.2)
    fine = noise.spectral_noise(rng, size, (80, 600), 0.6)
    tracks = valleys(rng, size, 0.03)
    color = ramp(broad * 0.8 + fine * 0.2, params["ramp"])
    trees = crowns(rng, size, params["tree_cells"], params["tree_coverage"])
    color = mix(color, ramp(trees, params["tree_ramp"]), np.clip(trees * 2.5, 0.0, 1.0))
    color = mix(color, np.array(params["track_color"]) / 255.0, tracks * 0.5)
    height = broad * 0.4 + fine * 0.15 + trees * 0.6 - tracks * 0.2
    return Surface(color, height, 0.95)


def shrubland(rng, size, params):
    soil = noise.spectral_noise(rng, size, (2, 30), 1.1)
    speckle = crowns(rng, size, params["cells"], params["coverage"])
    gullies = valleys(rng, size, 0.08)
    color = ramp(soil, params["soil_ramp"])
    color = mix(color, np.array(params["shrub_color"]) / 255.0, np.clip(speckle * 2.0, 0.0, 1.0))
    color = mix(color, np.array(params["gully_color"]) / 255.0, gullies * 0.6)
    height = soil * 0.5 + speckle * 0.35 - gullies * 0.4
    return Surface(color, height, 0.95)


def wetland(rng, size, params):
    base = noise.spectral_noise(rng, size, (3, 50), 1.0)
    pools = noise.spectral_noise(rng, size, (10, 120), 0.8)
    channels = valleys(rng, size, 0.05)
    water = np.clip((pools - params["water_level"]) * 8.0, 0.0, 1.0)
    water = np.maximum(water, channels)
    reeds = crowns(rng, size, params["cells"], 0.8)
    color = mix(ramp(base, params["veg_ramp"]), ramp(reeds, params["reed_ramp"]), reeds * 0.6)
    color = mix(color, np.array(params["water_color"]) / 255.0, water)
    height = base * 0.3 + reeds * 0.3 - water * 0.5
    return Surface(color, height, 0.7)
