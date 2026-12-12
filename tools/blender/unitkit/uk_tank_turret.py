import math

from uk_geo import box, cyl, lathe, loft

OX, OZ, ROOF = -0.15, 1.42, 0.72
GUN_Z = 0.44
HALF = [(1.95, 0.45), (2.40, 0.58), (2.15, 1.20), (1.25, 1.62), (-1.05, 1.66), (-1.45, 1.45),
        (-2.55, 1.25), (-2.70, 0.90)]
BARREL = {
    3: [(0, 0.15), (0.25, 0.15), (0.25, 0.125), (1.1, 0.122), (1.1, 0.13), (1.16, 0.13), (1.16, 0.118),
        (2.0, 0.115), (2.06, 0.15), (2.65, 0.15), (2.72, 0.115), (3.6, 0.11), (3.6, 0.118), (3.66, 0.118),
        (3.66, 0.106), (4.95, 0.1), (5.0, 0.106), (5.05, 0.106)],
    2: [(0, 0.15), (0.25, 0.125), (2.0, 0.115), (2.06, 0.15), (2.65, 0.15), (2.72, 0.115), (4.95, 0.1),
        (5.05, 0.106)],
    1: [(0, 0.14), (2.0, 0.12), (2.06, 0.15), (2.65, 0.15), (2.72, 0.115), (5.05, 0.104)],
    0: [(0, 0.14), (5.05, 0.11)],
}


def at(x, y, z):
    return (x + OX, y, z + OZ)


def outline():
    right = [(x, -y) for x, y in HALF]
    left = [(x, y) for x, y in reversed(HALF)]
    return right + left


def pulled(x, y):
    return x - 0.30 * min(max((x - 0.9) / 1.5, 0.0), 1.0), y * 0.955


def shell(kit):
    base = outline()
    bottom = [at(x, y, 0.04) for x, y in base]
    top = [at(*pulled(x, y), ROOF) for x, y in base]
    kit.add(loft([bottom, top]))
    kit.add(cyl(at(0.0, 0.0, -0.04), at(0.0, 0.0, 0.06), 1.05, kit.seg()))
    kit.add(box(at(2.2, 0.0, GUN_Z), (0.46, 0.82, 0.48)))
    kit.add(box(at(-1.72, 0.0, ROOF + 0.006), (1.2, 1.5, 0.014)), "paint", prim=1.0)


def gun(kit):
    boost = kit.level.get("gun_boost", 1.12)
    profile = [(t, r * boost) for t, r in BARREL[min(kit.level["detail"], 3)]]
    kit.add(lathe(at(2.40, 0.0, GUN_Z), (1, 0, 0), profile, kit.seg()))
    if kit.want(2):
        tip = 2.40 + profile[-1][0]
        kit.add(cyl(at(tip, 0, GUN_Z), at(tip + 0.004, 0, GUN_Z), 0.065 * boost, kit.seg(True) * 2), "metal_dark")
    if kit.want(3):
        kit.add(box(at(7.35, 0.0, GUN_Z + 0.13), (0.1, 0.06, 0.05)), "metal_dark")
        kit.add(cyl(at(2.43, 0.3, GUN_Z - 0.06), at(2.47, 0.3, GUN_Z - 0.06), 0.05, 8), "metal_dark")


def cupola(kit):
    cx, cy = -0.25, -0.70
    kit.add(cyl(at(cx, cy, ROOF - 0.02), at(cx, cy, ROOF + 0.14), 0.36, kit.seg()))
    if kit.want(1):
        kit.add(cyl(at(cx, cy, ROOF + 0.14), at(cx, cy, ROOF + 0.19), 0.29, kit.seg()))
    if kit.want(3):
        for k in range(6):
            a = 2 * math.pi * (k + 0.5) / 6
            px, py = cx + math.cos(a) * 0.36, cy + math.sin(a) * 0.36
            kit.add(box(at(px, py, ROOF + 0.09), (0.1, 0.16, 0.08), (0, 0, a + math.pi / 2)), "glass")
        kit.add(box(at(cx - 0.3, cy, ROOF + 0.17), (0.08, 0.22, 0.06)), "metal_dark")


def sights(kit):
    kit.add(box(at(1.30, -0.80, ROOF + 0.16), (0.6, 0.42, 0.36)))
    kit.add(cyl(at(0.45, -1.12, ROOF - 0.02), at(0.45, -1.12, ROOF + 0.32), 0.15, kit.seg(True) * 2))
    kit.add(box(at(0.48, -1.12, ROOF + 0.46), (0.46, 0.4, 0.3)))
    if kit.want(2):
        kit.add(box(at(1.61, -0.80, ROOF + 0.18), (0.03, 0.32, 0.22)), "sensor")
        kit.add(box(at(0.72, -1.12, ROOF + 0.47), (0.03, 0.3, 0.18)), "sensor")


def loader_side(kit):
    if kit.want(1):
        kit.add(box(at(-0.35, 0.72, ROOF + 0.03), (0.7, 0.6, 0.06)))
        kit.add(cyl(at(0.55, 0.85, ROOF - 0.02), at(0.55, 0.85, ROOF + 0.12), 0.2, kit.seg()))
        kit.add(box(at(0.58, 0.85, ROOF + 0.27), (0.48, 0.36, 0.3)))
    if kit.want(2):
        kit.add(cyl(at(0.8, 0.85, ROOF + 0.3), at(1.6, 0.85, ROOF + 0.3), 0.03, kit.seg(True)), "metal_dark")
        kit.add(box(at(0.5, 1.08, ROOF + 0.24), (0.3, 0.12, 0.2)), "metal_dark")
        kit.add(box(at(0.83, 0.75, ROOF + 0.35), (0.03, 0.12, 0.1)), "sensor")


def smoke(kit):
    if not kit.want(2):
        return
    for s in (-1, 1):
        kit.add(box(at(1.62, s * 1.36, ROOF + 0.04), (0.5, 0.16, 0.08)), "metal_dark")
        for k in range(4):
            base = at(1.42 + 0.13 * k, s * 1.38, ROOF + 0.08)
            tip = (base[0] + 0.14, base[1] + s * 0.14, base[2] + 0.16)
            kit.add(cyl(base, tip, 0.045, kit.seg(True)), "metal_dark")


def sides(kit):
    if not kit.want(1):
        return
    lean = math.atan2(1.62 * 0.045, ROOF)
    for s in (-1, 1):
        kit.add(box(at(-1.0, s * 1.76, 0.38), (1.1, 0.22, 0.42)))
        kit.add(box(at(0.45, s * 1.69, 0.36), (1.6, 0.1, 0.52), (s * lean, 0, 0)))
        if kit.want(3):
            for col in range(6):
                for row in range(2):
                    x, z = -0.22 + col * 0.266, 0.22 + row * 0.28
                    kit.add(box(at(x, s * 1.76, z), (0.24, 0.05, 0.25), (s * lean, 0, 0)))


def basket(kit):
    if not kit.want(1):
        return
    x0, x1, half = -3.35, -2.72, 1.2
    cx = (x0 + x1) / 2
    if kit.want(3):
        kit.add(box(at(cx, 0, 0.17), (x1 - x0, half * 2, 0.03)), "metal_dark")
        for y in (-half, -half / 3, half / 3, half):
            kit.add(box(at(x0, y, 0.39), (0.04, 0.04, 0.44)), "metal_dark")
        kit.add(box(at(x0, 0, 0.6), (0.04, half * 2, 0.04)), "metal_dark")
        for s in (-1, 1):
            kit.add(box(at(cx, s * half, 0.6), (x1 - x0, 0.04, 0.04)), "metal_dark")
        kit.add(box(at(-3.0, -0.75, 0.33), (0.5, 0.55, 0.3)), "metal_dark")
        kit.add(box(at(-3.02, 0.72, 0.35), (0.55, 0.6, 0.34)), "canvas")
    else:
        kit.add(box(at(cx, 0, 0.37), (x1 - x0, half * 2, 0.42)), "canvas")
    if kit.want(2):
        kit.add(cyl(at(-3.12, -0.5, 0.55), at(-3.12, 0.5, 0.55), 0.15, kit.seg(True) * 2), "canvas")


def antennas(kit):
    if not kit.want(2):
        return
    for s in (-1, 1):
        base = at(-2.05, s * 1.05, ROOF)
        kit.add(cyl(base, (base[0], base[1], base[2] + 0.14), 0.05, kit.seg(True)), "metal_dark")
        top = (base[0] - 0.25, base[1], base[2] + 2.1)
        radius = 0.01 if kit.want(3) else 0.018
        kit.add(cyl((base[0], base[1], base[2] + 0.14), top, radius, 6 if kit.want(3) else 3), "metal_dark")


def roof_plates(kit):
    if not kit.want(3):
        return
    for x, y, sx, sy in ((1.0, 0.0, 0.7, 0.7), (-0.9, 0.0, 0.5, 0.5), (1.9, -0.75, 0.3, 0.4)):
        kit.add(box(at(x, y, ROOF + 0.006), (sx, sy, 0.012)))
    for x, y in ((1.6, 1.0), (1.6, -1.25), (-2.3, 1.1), (-2.3, -1.1)):
        kit.add(box(at(x, y, ROOF + 0.04), (0.08, 0.04, 0.08)), "steel_bare")


def turret(kit):
    shell(kit)
    gun(kit)
    cupola(kit)
    sights(kit)
    loader_side(kit)
    smoke(kit)
    sides(kit)
    basket(kit)
    antennas(kit)
    roof_plates(kit)
