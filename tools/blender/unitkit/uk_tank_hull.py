import math

from uk_geo import box, cyl, prism_xz

CENTRE = [(-3.72, 0.50), (2.95, 0.42), (3.85, 1.0), (2.85, 1.42), (-3.55, 1.42), (-3.80, 1.20)]
SPONSON = [(-3.80, 1.24), (3.28, 1.24), (2.85, 1.42), (-3.58, 1.42)]
GLACIS = math.atan2(0.42, 1.0)
SKIRT_X = [-3.62, -2.46, -1.30, -0.14, 1.02, 2.20, 3.40]
SKIRT_Y = 1.79


def body(kit):
    kit.add(prism_xz(CENTRE, -1.08, 1.08))
    for s in (-1, 1):
        kit.add(prism_xz(SPONSON, s * 1.08, s * 1.76))
        kit.add(box((3.52, s * 1.42, 1.26), (0.5, 0.66, 0.04)))


def skirts(kit, side):
    if not kit.want(1):
        kit.add(box((-0.11, side * SKIRT_Y, 0.9), (7.02, 0.08, 0.7)))
        return
    for i in range(len(SKIRT_X) - 1):
        x0, x1 = SKIRT_X[i] + 0.015, SKIRT_X[i + 1] - 0.015
        cx, w = (x0 + x1) / 2, x1 - x0
        if i >= 4:
            kit.add(box((cx, side * (SKIRT_Y + 0.05), 0.88), (w, 0.16, 0.76)))
            era_tiles(kit, cx, w, side)
            continue
        kit.add(box((cx, side * SKIRT_Y, 0.91), (w, 0.05, 0.7)))
        if kit.want(3):
            kit.add(box((cx, side * SKIRT_Y, 0.51), (w - 0.04, 0.02, 0.1)), "rubber")
            for k in range(4):
                bx = x0 + (k + 0.5) * w / 4
                kit.add(cyl((bx, side * SKIRT_Y, 1.17), (bx, side * (SKIRT_Y + 0.045), 1.17), 0.022, 6), "steel_bare")
        if i == 1:
            kit.add(box((cx, side * (SKIRT_Y + 0.03), 1.0), (0.42, 0.012, 0.3)), "paint", prim=1.0)


def era_tiles(kit, cx, w, side):
    if not kit.want(3):
        return
    for row in range(2):
        for col in range(3):
            tx = cx - w / 2 + (col + 0.5) * w / 3
            kit.add(box((tx, side * (SKIRT_Y + 0.15), 0.69 + row * 0.36), (w / 3 - 0.04, 0.05, 0.32)))
            kit.add(box((tx, side * (SKIRT_Y + 0.18), 0.69 + row * 0.36), (0.03, 0.012, 0.03)), "steel_bare")


def glacis_box(kit, x, y, up, size, mat="paint"):
    z = 1.0 + (3.85 - x) * math.tan(GLACIS) + up
    kit.add(box((x, y, z), size, (0, GLACIS, 0)), mat)


def front(kit):
    kit.add(box((2.55, 0.0, 1.45), (0.55, 0.62, 0.06)))
    if kit.want(2):
        for y in (-0.62, -0.38, -0.14, 0.14, 0.38, 0.62):
            glacis_box(kit, 3.45, y, 0.05, (0.15, 0.2, 0.06), "rubber")
        for s in (-1, 1):
            kit.add(box((3.3, s * 1.5, 1.36), (0.2, 0.26, 0.16)), "metal_dark")
            kit.add(box((3.66, s * 0.72, 0.78), (0.16, 0.12, 0.16), (0, GLACIS, 0)), "metal_dark")
    if kit.want(3):
        for y in (-0.18, 0.0, 0.18):
            glacis_box(kit, 2.98, y, 0.04, (0.06, 0.14, 0.09), "glass")
        for s in (-1, 1):
            kit.add(box((3.41, s * 1.5, 1.37), (0.02, 0.2, 0.1)), "glass")
            kit.add(box((3.45, s * 1.5, 1.47), (0.03, 0.3, 0.03)), "metal_dark")
        kit.add(box((2.3, 0.0, 1.49), (0.05, 0.3, 0.05)), "metal_dark")
        glacis_box(kit, 3.3, 0.0, 0.007, (0.95, 1.9, 0.014))


def rear(kit):
    if kit.want(2):
        for s in (-1, 1):
            kit.add(box((-3.84, s * 1.15, 1.02), (0.1, 0.55, 0.28)), "metal_dark")
            kit.add(box((-3.05, s * 1.45, 1.53), (1.1, 0.48, 0.22)))
            kit.add(box((-3.86, s * 0.55, 0.66), (0.14, 0.12, 0.16)), "metal_dark")
    if kit.want(3):
        for s in (-1, 1):
            kit.add(box((-2.45, s * 0.55, 1.427), (0.9, 0.85, 0.014)))
            kit.add(box((-1.2, s * 1.42, 1.427), (1.6, 0.5, 0.014)))
        for x in [-3.5 + 0.09 * k for k in range(7)]:
            for s in (-1, 1):
                kit.add(box((x, s * 0.55, 1.44), (0.04, 0.8, 0.03)), "metal_dark")
        for s in (-1, 1):
            kit.add(box((-3.82, s * 1.62, 1.33), (0.02, 0.08, 0.06)), "glass")
            kit.add(cyl((-3.5, s * 1.3, 1.53), (-2.5, s * 1.3, 1.53), 0.025, 6), "steel_bare")


def hull(kit):
    body(kit)
    front(kit)
    rear(kit)
    for s in (-1, 1):
        skirts(kit, s)
