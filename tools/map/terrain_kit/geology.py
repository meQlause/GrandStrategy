import numpy as np

from terrain_kit import erosion, noise
from terrain_kit.surface import Surface, mix, ramp


def dune_set(rng, size, ridges, skew):
    axis = (np.arange(size) + 0.5) / size
    grid_x, grid_y = np.meshgrid(axis, axis)
    bend = noise.spectral_noise(rng, size, (1, 8), 1.5)
    wobble = noise.spectral_noise(rng, size, (6, 30), 1.0)
    phase = (grid_y * ridges + grid_x * skew + bend * 2.5 + wobble * 0.6) % 1.0
    profile = np.where(phase < 0.72, phase / 0.72, (1.0 - phase) / 0.28)
    return profile ** 1.4, np.clip((phase - 0.72) / 0.28, 0.0, 1.0)


def dune_field(rng, size, params):
    main, slip = dune_set(rng, size, params["ridges"], params["skew"])
    cross, _ = dune_set(rng, size, params["cross_ridges"], -params["skew"] * 2)
    erg = noise.spectral_noise(rng, size, (1, 10), 1.4)
    amount = np.clip((erg - 0.25) * 2.0, 0.0, 1.0)
    dunes = (main * 0.75 + cross * 0.25) * amount
    ripples = noise.spectral_noise(rng, size, (300, 900), 0.4)
    height = dunes + ripples * 0.04 + erg * 0.2
    color = ramp(dunes * 0.6 + erg * 0.4, params["sand_ramp"])
    color = mix(color, np.array(params["flat_color"]) / 255.0, (1.0 - amount) * 0.6)
    color = mix(color, np.array(params["shadow_color"]) / 255.0, slip * amount * 0.3)
    return Surface(color, height, 0.95)


def rock_plain(rng, size, params):
    broad = noise.spectral_noise(rng, size, (2, 20), 1.3)
    stones = noise.spectral_noise(rng, size, (60, 500), 0.7)
    wadis = noise.ridged(noise.spectral_noise(rng, size, (3, 18), 1.4))
    channel = np.clip((wadis - 0.9) * 10.0, 0.0, 1.0)
    color = ramp(broad * 0.7 + stones * 0.3, params["rock_ramp"])
    color = mix(color, np.array(params["wadi_color"]) / 255.0, channel * 0.7)
    height = broad * 0.5 + stones * 0.2 - channel * 0.3
    return Surface(color, height, 0.9)


def mountains(rng, size, params):
    ridges = noise.multifractal(rng, size, [(3, 8), (8, 24), (24, 70), (70, 200)])
    rolling = noise.spectral_noise(rng, size, (2, 200), 1.4)
    bend = noise.spectral_noise(rng, size, (3, 20), 1.2)
    relief = noise.warp(rolling * 0.65 + ridges * 0.35, bend, np.roll(bend, size // 4, axis=1), 0.05)
    relief, rivers = erosion.eroded_relief(relief, params["erosion_size"], params["erosion_passes"], 0.08)
    detail = noise.spectral_noise(rng, size, (120, 600), 0.6)
    fine = noise.ridged(noise.spectral_noise(rng, size, (200, 500), 0.8))
    height = relief * 0.85 + fine * 0.06 + detail * 0.03 - rivers * 0.05
    grad_x, grad_y = noise.gradient(noise.blur(height, 1.0) * size * 0.25)
    slope = noise.normalize(np.hypot(grad_x, grad_y))
    color = ramp(noise.normalize(height), params["rock_ramp"])
    color = mix(color, np.array(params["scree_color"]) / 255.0, np.clip(slope * 1.5 - 0.3, 0.0, 1.0) * 0.4)
    lowland = np.clip((0.4 - noise.normalize(height)) * 5.0, 0.0, 1.0) * (0.6 + 0.4 * detail)
    color = mix(color, ramp(detail, params["vegetation_ramp"]), lowland * 0.8)
    return Surface(color, height, 0.85)


def ice_sheet(rng, size, params):
    broad = noise.spectral_noise(rng, size, (2, 16), 1.4)
    sastrugi = noise.streaks(rng, size, (60, 600), 6.0)
    flow = noise.streaks(rng, size, (4, 60), 10.0)
    hollows = noise.spectral_noise(rng, size, (8, 80), 1.0)
    surface_field = broad * 0.5 + flow * 0.35 + sastrugi * 0.15
    color = ramp(surface_field, params["ice_ramp"])
    blue = np.clip((0.35 - hollows) * 3.0, 0.0, 1.0)
    color = mix(color, np.array(params["hollow_color"]) / 255.0, blue * 0.5)
    height = broad * 0.4 + flow * 0.2 + sastrugi * 0.1 - blue * 0.1
    return Surface(color, height, 0.4)
