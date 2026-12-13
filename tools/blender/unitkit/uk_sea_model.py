from uk_geo import prism_xy
from uk_sea_parts import block, bridge, deck_boxes, dimensions, hull, landing_mark


def escort(model):
    length, beam, deck = dimensions(model)
    hull(
        model,
        [(-0.5, 0.37), (-0.46, 0.46), (-0.26, 0.5), (0.17, 0.5), (0.32, 0.4), (0.43, 0.2), (0.5, 0.015)],
        beam,
        deck,
    )
    small = model.name == "corvette_patrol"
    large = model.name == "destroyer"
    block(model, (-0.035 * length, 0, deck), ((0.52 if large else 0.43) * length, 0.88 * beam, 0.25 * beam), 0.86)
    if small:
        patrol_deck(model)
    else:
        block(model, (-0.21 * length, 0, deck), (0.16 * length, 0.67 * beam, 0.39 * beam), 0.89)
        model.panel((-0.21 * length, 0, deck + 0.395 * beam), (0.084 * length, 0.55 * beam, 0.016 * beam), team=True)
        landing_mark(model, (-0.395 * length, 0, deck + 0.017), 0.36 * beam)
    for side in (-1, 1):
        flank(model, side)
    for pos in [-0.026, -0.116] if large else [-0.08]:
        funnel(model, pos)
    if model.want(1):
        deck_boxes(model, (0.31 * length, 0, deck), (0.085 * length, 0.42 * beam, 0.08 * beam))
        model.panel((0.403 * length, 0, deck + 0.04), (0.066 * length, 0.24 * beam, 0.11), team=True)
    bridge(model, ((0.084 if small else 0.116) * length, 0, deck + 0.25 * beam), beam * (0.64 if small else 0.78))


def patrol_deck(model):
    length, beam, deck = dimensions(model)
    model.panel((-0.179 * length, 0, deck + 0.254 * beam), (0.088 * length, 0.51 * beam, 0.016 * beam), team=True)
    for side in (-1, 1):
        offset = 0.241 * beam * side
        block(model, (-0.372 * length, offset, deck), (0.191 * length, 0.275 * beam, 0.15 * beam), 0.74)
        if model.want(1):
            deck_boxes(
                model, (-0.372 * length, offset, deck + 0.15 * beam), (0.12 * length, 0.156 * beam, 0.046 * beam)
            )
    if model.want(1):
        model.panel((-0.363 * length, 0, deck + 0.03), (0.21 * length, 0.048 * beam, 0.075), "steel_bare")


def flank(model, side):
    length, beam, deck = dimensions(model)
    model.panel(
        (0.07 * length, side * 0.497 * beam, 0.55 * deck), (0.117 * length, 0.025 * beam, 0.45 * deck), team=True
    )
    if model.want(1):
        for index in range(-5, 5):
            model.panel(
                (index * 0.028 * length, side * 0.496 * beam, deck * 0.77),
                (0.014 * length, 0.02 * beam, deck * 0.085),
                "glass",
            )
        for pos in (-0.136, -0.046):
            deck_boxes(
                model,
                (pos * length, side * 0.29 * beam, deck + 0.25 * beam),
                (0.069 * length, 0.15 * beam, 0.11 * beam),
            )
    if model.want(2):
        for index in range(-10, 10):
            lateral = side * 0.441 * beam
            along = index * 0.019 * length
            model.rod((along, lateral, deck), (along, lateral, deck + 0.9), 0.069, "steel_bare", True)
        for high in (0.43, 0.89):
            model.rod(
                (-0.19 * length, lateral, deck + high),
                (0.171 * length, lateral, deck + high),
                0.058,
                "steel_bare",
                True,
            )


def funnel(model, ratio):
    length, beam, deck = dimensions(model)
    pos = ratio * length
    block(model, (pos, 0, deck + 0.25 * beam), (0.077 * length, 0.4 * beam, 0.43 * beam), 0.78)
    model.panel((pos, 0, deck + 0.69 * beam), (0.06 * length, 0.31 * beam, 0.05 * beam), "metal_dark")
    if model.want(1):
        for side in (-1, 1):
            lat = side * 0.076 * beam
            model.rod((pos, lat, deck + 0.7 * beam), (pos, lat, deck + 0.755 * beam), 0.067 * beam, "rubber")


def flight_deck(model):
    length, beam, deck = dimensions(model)
    wide = model.name == "carrier"
    hull(
        model,
        [(-0.49, 0.38), (-0.38, 0.49), (0.21, 0.5), (0.36, 0.38), (0.48, 0.025)],
        beam * (0.64 if wide else 0.93),
        0.93 * deck,
    )
    if wide:
        outline = [
            (-0.5, -0.28),
            (-0.39, -0.38),
            (0.15, -0.38),
            (0.3, -0.23),
            (0.47, -0.23),
            (0.5, -0.18),
            (0.5, 0.19),
            (0.29, 0.19),
            (0.11, 0.5),
            (-0.23, 0.5),
            (-0.39, 0.34),
            (-0.5, 0.28),
        ]
    else:
        outline = [(-0.5, -0.48), (0.44, -0.48), (0.5, -0.29), (0.5, 0.29), (0.44, 0.52), (-0.5, 0.52)]
    model.add(
        prism_xy([(pos * length, (lat - (0.06 if wide else 0.02)) * beam) for pos, lat in outline], 0.92 * deck, deck),
        "metal_dark",
    )
    offset = -0.314 * beam
    model.panel((-0.12 * length, offset, deck + 0.06), (0.14 * length, 0.15 * beam, 0.14), team=True)
    if wide:
        runway(model)
    else:
        for pos in (-0.39, -0.23, -0.07, 0.09, 0.25, 0.41):
            landing_mark(model, (pos * length, 0.16 * beam, deck + 0.016), 0.277 * beam)
    galleries(model)
    bridge(model, (0.038 * length, offset, deck), 14 if wide else 11)


def runway(model):
    length, beam, deck = dimensions(model)
    for side in (-1, 1):
        model.panel(
            (-0.174 * length, (0.07 + side * 0.137) * beam, deck + 0.02),
            (0.65 * length, 0.69, 0.06),
            "steel_bare",
            rot=(0, 0, 0.107),
        )
        model.panel(
            (0.355 * length, (-0.058 + side * 0.116) * beam, deck + 0.02), (0.266 * length, 0.66, 0.06), "steel_bare"
        )
    if model.want(1):
        for index in range(-6, 3):
            pos = 0.069 * index * length
            model.panel(
                (pos, 0.07 * beam + 0.107 * (pos + 0.174 * length), deck + 0.022),
                (0.032 * length, 0.57, 0.06),
                "steel_bare",
                rot=(0, 0, 0.107),
            )
        for index in range(7):
            model.panel((0.411 * length, index * 1.8 - 9.6, deck + 0.025), (13, 0.86, 0.07), "steel_bare")


def galleries(model):
    length, beam, deck = dimensions(model)
    for side in (-1, 1):
        model.panel((0, side * 0.326 * beam, 0.61 * deck), (0.108 * length, 0.329 * beam, 0.32 * deck), team=True)
        if not model.want(1):
            continue
        for index in range(-3, 2):
            pos = index * length * 0.091
            deck_boxes(model, (pos, side * 0.364 * beam, deck * 0.69), (0.071 * length, 0.242 * beam, 0.184 * deck))
            if model.want(2):
                for station in range(-3, 4):
                    model.panel(
                        (pos + station * 0.009 * length, side * 0.486 * beam, deck * 0.773),
                        (0.006 * length, 0.32, 0.107 * deck),
                        "glass",
                    )


def build(model):
    from uk_sea_small import landing_craft, submarine

    if model.name in ("carrier", "amphibious_ship"):
        flight_deck(model)
    elif model.name == "landing_craft":
        landing_craft(model)
    elif model.name == "submarine":
        submarine(model)
    else:
        escort(model)
