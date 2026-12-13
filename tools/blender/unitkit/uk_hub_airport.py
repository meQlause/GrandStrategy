import uk_geo


def paving(model, bounds, material, accent=False):
    left, right, near, far = bounds
    corners = [(left, near, 0), (right, near, 0), (right, far, 0), (left, far, 0)]
    model.add((corners, [(0, 1, 2, 3)]), material, float(accent))


def runway(model, end, axis):
    for side in (-1, 1):
        outer = end * side
        inner = (end - 50) * side
        edges = sorted((outer, inner))
        stripes = 12 if model.want(1) else 4
        for index in range(stripes):
            near = axis - 30 + index * 60 / stripes
            marked = index % 2 == 0
            paving(model, (*edges, near, near + 60 / stripes), "steel_bare" if marked else "metal_dark", marked)
        for start, stop, material in ((2, 27, "metal_dark"), (27, 30, "steel_bare")):
            limits = sorted((axis + side * start, axis + side * stop))
            paving(model, (50 - end, end - 50, *limits), material, start == 27)
    count = 62 if model.want(2) else 26 if model.want(1) else 1
    spacing = (end * 2 - 100) / count
    for index in range(count):
        left = 50 - end + index * spacing
        marked = index % 2 == 0
        paving(model, (left, left + spacing, axis - 2, axis + 2), "steel_bare" if marked else "metal_dark", marked)


def pavement(model):
    end = model.spec["length"] / 2
    axis = model.spec["width"] / 2 - 30
    apron = 840
    paving(model, (-apron, apron, 215 - axis, axis - 215), "steel_bare")
    for sign in (-1, 1):
        runway(model, end, sign * axis)
        taxi = axis - 195
        bounds = sorted((sign * (taxi - 20), sign * (taxi + 20)))
        paving(model, (40 - end, end - 40, *bounds), "metal_dark")
        links = (60 - end, end - 60) if not model.want(1) else (60 - end, -925, -440, 440, 925, end - 60)
        for east in links:
            limits = sorted((sign * (axis - 30), sign * (taxi + 20)))
            paving(model, (east - 20, east + 20, *limits), "metal_dark")


def terminal(model):
    model.panel((0, 0, 12), (560, 94, 24), "glass")
    model.panel((0, 0, 25), (570, 102, 3), "canvas")
    model.panel((0, 0, 29), (126, 108, 6), "canvas")
    model.panel((0, 0, 32.2), (70, 19, 0.6), "steel_bare", True)
    for side in (-1, 1):
        for east in (-232, 232):
            model.panel((east, side * 133, 8), (43, 172, 16), "glass")
            model.panel((east, side * 133, 17), (51, 174, 2), "canvas")
            if model.want(1):
                gates(model, east, side)
    if model.want(2):
        for east in range(-260, 261, 20):
            for side in (-1, 1):
                model.panel((east, side * 48, 12), (2, 3, 24), "steel_bare")
        for east in (-180, -105, 105, 180):
            model.panel((east, 0, 27), (52, 63, 1.3), "glass")


def gates(model, east, side):
    for gate in (88, 146, 204):
        for direction in (-1, 1):
            north = side * gate
            tip = east + direction * 55
            model.panel((east + direction * 38, north, 8), (34, 6, 5), "canvas")
            if model.want(2):
                model.panel((tip, north, 5.4), (8, 9, 10.8), "glass")
                model.panel((tip, north, 11), (9, 10, 0.6), "paint")
                model.panel((tip + direction * 7, north, 7), (12, 5, 4), "steel_bare")


def control(model):
    model.rod((391, 0, 0), (391, 0, 60), 9, "canvas", tip=6)
    model.rod((391, 0, 60), (391, 0, 70), 12, "glass", tip=17)
    model.rod((391, 0, 70), (391, 0, 73), 18, "paint")
    if model.want(1):
        model.rod((391, 0, 58), (391, 0, 60), 14, "steel_bare")
        model.rod((391, 0, 73), (391, 0, 86), 0.9, "sensor", True)


def hangar(model, east, north):
    profile = [(east - 68, 0), (east + 68, 0), (east + 68, 26), (east, 38), (east - 68, 26)]
    model.add(uk_geo.prism_xz(profile, north - 64, north + 64), "paint")
    if model.want(1):
        front = north + (64 if north > 0 else -64)
        model.panel((east, front, 12), (115, 2, 24), "metal_dark")
    if model.want(2):
        for direction in (-1, 1):
            model.panel((east + direction * 34, north, 32), (70, 132, 1.5), "canvas", rot=(0, direction * 0.175, 0))
        for offset in range(-50, 51, 10):
            model.panel((east + offset, front, 12), (1, 3, 24), "steel_bare")


def airport_hub(model):
    pavement(model)
    terminal(model)
    control(model)
    for east in (-699, 699):
        for north in (-145, 145):
            hangar(model, east, north)
