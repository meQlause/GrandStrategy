import math
import random

from uk_geo import loft
from uk_nature_model import palm
from uk_sample_green import clump, tree
from uk_shapes import gable, hip, place, rectangle, sheet, solid, turned

SQUARE = [(-1, -1), (1, -1), (1, 1), (-1, 1)]


def trim(model, spot, size, material="glass", yaw=0.0):
    width, depth, height = size
    points = rectangle(width - 0.06, depth - 0.06, 0) + rectangle(width - 0.06, depth - 0.06, height)
    faces = [(index, (index + 1) % 4, (index + 1) % 4 + 4, index + 4) for index in range(4)]
    model.skin((place(points, spot, yaw), faces), material)


def mark(model, spot, size, material):
    model.skin((place(rectangle(size[0], size[1], 0), (spot[0], spot[1], spot[2] + 0.06)), [(0, 1, 2, 3)]), material)


def panes(model, spot, size, material, turn=False):
    run, reach, height = size
    east, north, base = spot
    for side in (-1, 1):
        points = []
        for along, high in ((-run / 2, 0), (run / 2, 0), (run / 2, height), (-run / 2, height)):
            shift = side * (reach / 2 + 0.07)
            points.append(
                (east + shift, north + along, base + high) if turn else (east + along, north + shift, base + high)
            )
        order = (0, 1, 2, 3) if (side > 0) == turn else (3, 2, 1, 0)
        model.skin((points, [order]), material)


def bands(model, spot, size, fine, coarse, material="glass", share=0.55, yaw=0.0):
    count = fine if model.want(2) else max(coarse, round(fine * 0.7)) if model.want(1) else coarse
    width, depth, height = size
    count = max(1, min(count, int(height / model.grain)))
    for index in range(count):
        step = height / count
        level = spot[2] + step * (index + (1 - share) * 0.6)
        trim(model, (spot[0], spot[1], level), (width + 0.18, depth + 0.18, step * share), material, yaw)


def fins(model, spot, size, count, material="paint", thick=0.5):
    if not model.want(1):
        return
    east, north, base = spot
    width, depth, height = size
    for index in range(count + 1):
        ratio = index / count - 0.5
        panes(model, (east + ratio * (width - thick), north, base), (thick, depth, height), material)
        panes(model, (east, north + ratio * (depth - thick), base), (thick, width, height), material, True)


def tower(model, spot, size, rows, body="paint", glass="glass", top=None):
    solid(model, spot, size, body)
    bands(model, spot, size, rows, max(2, rows // 3), glass)
    if top:
        cap = (spot[0], spot[1], spot[2] + size[2])
        solid(model, cap, (size[0] * 1.03, size[1] * 1.03, size[2] * 0.02 + 0.5), top)


def vents(model, spot, size, rng):
    spots = [(rng.uniform(-0.28, 0.28), rng.uniform(-0.28, 0.28)) for _ in range(3)]
    if not model.want(1) or model.thrift > 2:
        return
    count = 3 if model.want(2) and model.thrift < 2 else 1
    for shift, slide in spots[:count]:
        east = spot[0] + shift * size[0]
        north = spot[1] + slide * size[1]
        edge = min(size[0], size[1])
        solid(model, (east, north, spot[2]), (edge * 0.24, edge * 0.18, edge * 0.12), "metal_dark")


def ring_block(model, spot, size, roof="canvas", rise=0.34):
    east, north, base = spot
    width, depth, height, wing = size
    top = height + wing * rise
    if model.sparse and model.thrift > 2:
        solid(model, spot, (width, depth, height))
        solid(model, (east, north, base + height), (width * 1.02, depth * 1.02, wing * rise), roof, 0, 0.74)
        mark(model, (east, north, base + top), (width * 0.62, depth * 0.62), "sensor")
        bands(model, spot, (width, depth, height), 3, 2, "glass", 0.42)
        return
    stages = [(0, 0), (0, height), (0.5, top), (1, height), (1, 0)]
    rings = []
    for share, high in stages:
        inset = wing * share
        extra = 0.4 if high == height else 0
        sign = 1 if share < 0.5 else -1
        half = (width / 2 - inset + extra * sign, depth / 2 - inset + extra * sign)
        rings.append([(east + pos * half[0], north + lat * half[1], base + high) for pos, lat in SQUARE])
    for index, shade in enumerate((roof, roof)):
        model.add(loft(rings[index + 1 : index + 3], cap=False), shade)
    for half in ((width / 2, depth / 2), (width / 2 - wing, depth / 2 - wing)):
        wall = [
            [(east + pos * half[0], north + lat * half[1], base + high) for pos, lat in SQUARE] for high in (0, height)
        ]
        model.add(loft(wall, cap=False), "paint")
    sheet(model, (east, north, base + 0.1), (width - wing * 2, depth - wing * 2), "sensor")
    bands(model, (east, north, base), (width, depth, height * 0.94), 3 if height > 9 else 2, 2, "glass", 0.42)


def dormers(model, spot, size, count):
    if not model.want(2) or model.thrift > 2:
        return
    east, north, base = spot
    width, depth, height, wing = size
    for index in range(count):
        ratio = (index + 0.5) / count - 0.5
        for side in (-1, 1):
            solid(
                model,
                (east + ratio * width * 0.86, north + side * (depth / 2 - wing * 0.24), base + height),
                (1.3, 1.4, 1.9),
                "paint",
            )
            solid(
                model,
                (east + side * (width / 2 - wing * 0.24), north + ratio * depth * 0.86, base + height),
                (1.4, 1.3, 1.9),
                "paint",
            )


def cottage(model, spot, size, roof="canvas", yaw=0.0, pitch=0.42, kind="gable"):
    width, depth, height = size
    solid(model, spot, size, "paint", yaw)
    top = (spot[0], spot[1], spot[2] + height)
    cover = (width + 1.2, depth + 1.2, depth * pitch)
    if kind == "gable":
        gable(model, top, cover, roof, yaw)
    else:
        hip(model, top, cover, roof, yaw, 0.5 if width > depth * 1.15 else 0)
    if width > 5:
        trim(model, (spot[0], spot[1], spot[2] + height * 0.42), (width + 0.2, depth + 0.2, height * 0.3), "glass", yaw)
    if model.want(1) and yaw == 0:
        panes(model, spot, (1.5, depth, height * 0.74), "rubber")


def pagoda_roof(model, spot, size, roof="canvas", flare=1.0, ridge=0.42, yaw=0.0):
    width, depth, rise = size
    curved = model.want(1)
    corners = [(-1, -1), (0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0)] if curved else SQUARE
    rings = []
    for scale, high in [(1.0, 0.0), (0.7, 0.32), (0.42, 1.0)] if curved else [(1.0, 0.0), (0.42, 1.0)]:
        ring = []
        for pos, lat in corners:
            lift = 0.2 * rise * flare if curved and scale == 1.0 and pos and lat else 0
            across = scale * depth / 2 if high < 1 else 0.05 * depth
            along = scale * width / 2 if high < 1 else ridge * width / 2
            ring.append((pos * along, lat * across, high * rise + lift))
        rings.append(place(ring, spot, yaw))
    model.add(loft(rings), roof)


def star(model, spot, high, turn):
    east, north, base = spot
    count = 7 if model.want(2) else 5
    top = base + high * 0.84
    points = [(east, north, top + 0.1 * high)]
    for index in range(count * 2):
        angle = turn + math.pi * index / count
        reach = high * (0.12 if index % 2 else 0.4)
        points.append((east + reach * math.cos(angle), north + reach * math.sin(angle), top - 0.1 * reach))
    faces = [(0, index + 1, (index + 1) % (count * 2) + 1) for index in range(count * 2)]
    model.add((points, faces), "sensor")
    if model.want(1):
        solid(model, spot, (high * 0.05, high * 0.05, high * 0.84), "rubber", turn, 0.6)


def bush(model, spot, high, rng):
    east, north, base = spot
    shape = (4 if model.sparse else 5, [(-0.1, 1)])
    if model.want(1) and model.thrift < 4:
        shape = (
            (6, [(-0.45, 0.85), (0.3, 0.95)])
            if model.want(2) or model.thrift < 2
            else (5, [(-0.45, 0.85), (0.3, 0.95)])
        )
    model.add(clump((east, north, base + high * 0.52), (high * 0.38, high * 0.5), shape, rng), "sensor")


def grove(model, spots, height, rng, kind="tree"):
    keep = spots
    if not model.want(1):
        keep = [] if model.thrift > 2 else spots[:: 1 + model.thrift]
    elif model.thrift > 3:
        keep = spots[::2]
    for item, (east, north) in enumerate(keep):
        size = height * (0.86 + 0.32 * ((item * 5 + 2) % 7) / 7)
        spot = (east, north, model.floor)
        rich = model.want(2) and model.thrift < 3 and item % (model.thrift + 1) == 0
        if kind == "palm":
            palm(model, (east, north, size), item * 1.7) if rich else star(model, spot, size, item * 1.7)
        elif rich:
            tree(model, (east, north, size), False, random.Random(item))
        else:
            bush(model, spot, size, random.Random(item))


def lawn(model, spot, size, rng, count=5, height=8, kind="tree"):
    sheet(model, (spot[0], spot[1], spot[2] + 0.06), size, "sensor")
    spots = []
    for index in range(count if model.want(1) else max(1, count // 3)):
        angle = index * 2.4 + 0.5
        reach = 0.4 * math.sqrt((index + 0.6) / count)
        spots.append((spot[0] + size[0] * reach * math.cos(angle), spot[1] + size[1] * reach * math.sin(angle)))
    grove(model, spots, height, rng, kind)


def cars(model, spot, grid, rng):
    if not model.want(2) or model.thrift > 1:
        return
    shades = ("paint", "canvas", "glass", "steel_bare", "rubber")
    for row in range(grid[1]):
        for column in range(grid[0]):
            if rng.random() < 0.25:
                continue
            place_at = (spot[0] + (column - (grid[0] - 1) / 2) * 3, spot[1] + (row - (grid[1] - 1) / 2) * 6.4, spot[2])
            solid(model, place_at, (1.9, 4, 1.4), rng.choice(shades))


def steeple(model, spot, width, height, roof="canvas"):
    solid(model, spot, (width, width, height), "paint")
    if model.want(1):
        trim(
            model, (spot[0], spot[1], spot[2] + height * 0.72), (width + 0.2, width + 0.2, height * 0.12), "metal_dark"
        )
    hip(model, (spot[0], spot[1], spot[2] + height), (width * 1.16, width * 1.16, height * 0.72), roof, 0, 0)


def minaret(model, spot, height, cap="canvas"):
    radius = height * 0.05
    count = 8 if model.want(2) else 6 if model.want(1) else 4
    turned(model, spot, [(radius * 1.2, 0), (radius, height * 0.72)], "paint", count)
    turned(
        model,
        (spot[0], spot[1], spot[2] + height * 0.7),
        [(radius * 1.8, 0), (radius * 1.8, height * 0.04)],
        "steel_bare",
        count,
    )
    if model.want(1):
        turned(
            model,
            (spot[0], spot[1], spot[2] + height * 0.72),
            [(radius * 0.8, 0), (radius * 0.8, height * 0.14)],
            "paint",
            count,
        )
    crown = 0.86 if model.want(1) else 0.74
    turned(model, (spot[0], spot[1], spot[2] + height * crown), [(radius * 1.15, 0), (0, height * 0.15)], cap, count)


def arch_row(model, spot, size, count, material="rubber"):
    count = count if model.want(1) else 3
    width, depth, height = size
    for index in range(count):
        ratio = (index + 0.5) / count - 0.5
        panes(model, (spot[0] + ratio * width, spot[1], spot[2]), (width / count * 0.5, depth, height), material)


def tank(model, spot, radius, height, material="metal_dark"):
    turned(model, spot, [(radius, 0), (radius, height), (0, height * 1.25)], material, None if model.want(2) else 6)


def awnings(model, spot, size, count):
    east, north, base = spot
    shades = ("canvas", "glass", "steel_bare")
    count = count if model.want(1) else max(2, count // 2)
    for index in range(count):
        ratio = (index + 0.5) / count - 0.5
        hip(
            model,
            (east + ratio * size[0], north, base + 1.8),
            (size[0] / count * 0.86, size[1], 1.8),
            shades[index % 3],
            0,
            0,
        )
