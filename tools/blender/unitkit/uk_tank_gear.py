import math

from mathutils import Vector

from uk_geo import box, cyl, hull2d, loft, obox, prism_xz, resample

TRACK_Y, TRACK_W, TRACK_T = 1.42, 0.62, 0.09
WHEEL_X = [-2.55, -1.72, -0.89, -0.06, 0.77, 1.60, 2.43]
WHEEL_R, WHEEL_Z = 0.36, 0.45
IDLER = (3.22, 0.78, 0.30)
SPROCKET = (-3.30, 0.80, 0.33)
ROLLERS = [(-1.6, 1.0, 0.11), (0.0, 1.0, 0.11), (1.6, 1.0, 0.11)]
LINK_PITCH = 0.155


def circles():
    return [(x, WHEEL_Z, WHEEL_R) for x in WHEEL_X] + [IDLER, SPROCKET] + ROLLERS


def path(fine=48):
    pts = []
    for cx, cz, r in circles():
        rr = r + TRACK_T / 2
        pts += [(round(cx + rr * math.cos(a), 5), round(cz + rr * math.sin(a), 5))
                for a in (2 * math.pi * k / fine for k in range(fine))]
    return hull2d(pts)


def frames(loop):
    count = len(loop)
    out = []
    for i, p in enumerate(loop):
        a, b = loop[i - 1], loop[(i + 1) % count]
        tx, tz = b[0] - a[0], b[1] - a[1]
        norm = math.hypot(tx, tz) or 1.0
        out.append((p, (tx / norm, tz / norm), (tz / norm, -tx / norm)))
    return out


def track_links(kit, side):
    hull = path()
    loop, total = resample(hull, 4000)
    loop, _ = resample(loop, int(total / LINK_PITCH))
    ys = side * TRACK_Y
    for (x, z), (tx, tz), (nx, nz) in frames(loop):
        c, t, n, y = Vector((x, ys, z)), Vector((tx, 0, tz)), Vector((nx, 0, nz)), Vector((0, 1, 0))
        kit.add(obox(c, (t, y, n), (0.135, TRACK_W, 0.06)), "rubber")
        kit.add(obox(c + n * 0.045, (t, y, n), (0.045, TRACK_W * 0.86, 0.035)), "metal_dark")
        kit.add(obox(c - n * 0.075, (t, y, n), (0.07, 0.07, 0.1)), "metal_dark")
        for e in (-1, 1):
            kit.add(obox(c + t * 0.068 + y * e * (TRACK_W / 2 - 0.03), (t, y, n), (0.05, 0.06, 0.085)), "metal_dark")


def track_belt(kit, side, seg):
    loop, _ = resample(path(), seg)
    ys = side * TRACK_Y
    rings = []
    for (x, z), _t, (nx, nz) in frames(loop):
        c, n = Vector((x, ys, z)), Vector((nx, 0, nz))
        w, h = Vector((0, TRACK_W / 2, 0)), n * TRACK_T / 2
        rings.append([c - h - w, c + h - w, c + h + w, c - h + w])
    verts, faces = loft(rings + [rings[0]], cap=False)
    kit.add((verts, faces), "rubber")


def track_box(kit, side):
    profile = [(SPROCKET[0] - 0.2, SPROCKET[1]), (SPROCKET[0] + 0.15, 0.0), (IDLER[0] - 0.1, 0.0),
               (IDLER[0] + 0.35, IDLER[1]), (IDLER[0], 1.15), (SPROCKET[0], 1.18)]
    y = side * TRACK_Y
    kit.add(prism_xz(profile, y - TRACK_W / 2, y + TRACK_W / 2), "rubber")


def wheel_full(kit, x, z, r, side, seg):
    y = side * TRACK_Y
    for half in (-1, 1):
        yc = y + half * 0.17
        kit.add(cyl((x, yc - 0.105, z), (x, yc + 0.105, z), r, seg), "rubber")
        kit.add(cyl((x, yc - 0.11, z), (x, yc + 0.11, z), r * 0.8, seg), "paint")
    out = y + side * 0.28
    kit.add(cyl((x, out - side * 0.02, z), (x, out + side * 0.05, z), r * 0.3, seg // 2), "metal_dark")
    for k in range(6):
        a = 2 * math.pi * k / 6
        bx, bz = x + math.cos(a) * r * 0.2, z + math.sin(a) * r * 0.2
        kit.add(cyl((bx, out + side * 0.04, bz), (bx, out + side * 0.07, bz), 0.018, 6), "steel_bare")


def sprocket_full(kit, side, seg):
    x, z, r = SPROCKET
    y = side * TRACK_Y
    for half in (-1, 1):
        yc = y + half * 0.19
        kit.add(cyl((x, yc - 0.05, z), (x, yc + 0.05, z), r * 0.92, seg), "paint")
        for k in range(12):
            a = 2 * math.pi * k / 12
            kit.add(box((x + math.cos(a) * r, yc, z + math.sin(a) * r), (0.09, 0.09, 0.07), (0, -a, 0)), "metal_dark")
    kit.add(cyl((x, y - side * 0.2, z), (x, y + side * 0.33, z), r * 0.35, seg // 2), "metal_dark")


def gear(kit, side):
    lv = kit.level
    mode = lv["track"]
    if mode == "links":
        track_links(kit, side)
    elif mode == "belt":
        track_belt(kit, side, lv["belt_seg"])
    else:
        track_box(kit, side)
    if lv["wheels"] == "full":
        for x in WHEEL_X:
            wheel_full(kit, x, WHEEL_Z, WHEEL_R, side, lv["seg"])
            kit.add(box((x - 0.25, side * 1.05, WHEEL_Z + 0.12), (0.6, 0.12, 0.12), (0, 0.35, 0)), "metal_dark")
        wheel_full(kit, IDLER[0], IDLER[1], IDLER[2], side, lv["seg"])
        sprocket_full(kit, side, lv["seg"])
        for x, z, r in ROLLERS:
            kit.add(cyl((x, side * (TRACK_Y - 0.25), z), (x, side * (TRACK_Y + 0.25), z), r, lv["seg_small"] * 2), "rubber")
    elif lv["wheels"] == "simple":
        y0, y1 = side * (TRACK_Y - 0.29), side * (TRACK_Y + 0.31)
        for x in WHEEL_X:
            kit.add(cyl((x, y0, WHEEL_Z), (x, y1, WHEEL_Z), WHEEL_R, lv["seg"]), "rubber")
        for x, z, r in (IDLER, SPROCKET):
            kit.add(cyl((x, y0, z), (x, y1, z), r, lv["seg"]), "paint")
