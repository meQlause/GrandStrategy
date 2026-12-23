from uk_sea_parts import block, deck_boxes, dimensions, hull
from uk_shapes import solid


def ship(model):
    length, beam, deck = dimensions(model)
    stations = [
        (-0.5, 0.354),
        (-0.459, 0.468),
        (-0.341, 0.5),
        (0.283, 0.5),
        (0.394, 0.419),
        (0.474, 0.213),
        (0.5, 0.033),
    ]
    hull(model, stations, beam, deck)
    if model.name == "ship_ferry":
        ferry(model)
    elif model.name == "ship_fishing":
        fishing(model)
    else:
        pilothouse(model, (-0.367 * length, 0, deck), (0.118 * length, 0.795 * beam, 0.641 * beam))
        model.rod((-0.459 * length, 0, deck), (-0.459 * length, 0, deck + 0.539 * beam), 0.072 * beam, "canvas")
        model.rod(
            (-0.459 * length, 0, deck + 0.526 * beam), (-0.459 * length, 0, deck + 0.59 * beam), 0.072 * beam, "rubber"
        )
        if model.name == "ship_container":
            containers(model)
        elif model.name == "ship_bulk":
            bulk(model)
        else:
            tanker(model)
    if model.want(1):
        for side in (-1, 1):
            pos = 0.406 * length
            model.rod(
                (pos, side * 0.18 * beam, deck),
                (pos, side * 0.18 * beam, deck + 0.051 * beam),
                beam * 0.044,
                "steel_bare",
                True,
            )


def pilothouse(model, center, size):
    pos, lat, base = center
    run, width, high = size
    block(model, center, (run, width * 0.856, high * 0.786), 0.92)
    model.panel((pos, lat, base + 0.86 * high), (0.896 * run, width, 0.183 * high), "glass")
    model.panel((pos, lat, base + 0.973 * high), (0.946 * run, 1.016 * width, 0.062 * high))
    model.rod((pos, lat, base + high), (pos, lat, base + 1.467 * high), 0.029 * width, "metal_dark", True)
    model.panel((pos - 0.27 * run, lat, base + 1.019 * high), (0.183 * run, 0.21 * width, 0.04 * high), "canvas", True)
    if model.want(1):
        model.panel((pos, lat, base + 1.327 * high), (0.067 * run, 0.512 * width, 0.047 * high), "steel_bare", True)
        for side in (-1, 1):
            for index in range(-4, 5):
                model.panel(
                    (pos + side * 0.446 * run, lat + index * 0.109 * width, base + 0.862 * high),
                    (0.04 * run, 0.022 * width, 0.19 * high),
                )
            if model.want(2):
                deck_boxes(
                    model, (pos, lat + side * 0.296 * width, base + high), (0.61 * run, 0.233 * width, 0.115 * high)
                )


def containers(model):
    length, beam, deck = dimensions(model)
    cols, rows = (10, 8) if model.want(1) else (5, 3)
    run, span = 0.634 * length / cols, 0.867 * beam / rows
    palette = ["paint", "canvas", "glass", "sensor", "steel_bare"]
    for col in range(cols):
        for row in range(rows):
            pos = length * (-0.293 + 0.634 * (col + 0.5) / cols)
            lat = span * (row - (rows - 1) * 0.5)
            high = (3 + (col * 7 + row * 3) % 3) * 2.57
            model.panel(
                (pos, lat, deck + 0.5 * high),
                (0.945 * run, 0.954 * span, high),
                palette[(col * 2 + row * 3 + row // 2) % 5],
            )
            if model.want(2):
                for level in range(1, 3):
                    model.panel((pos, lat, deck + level * 2.57), (0.954 * run, 0.982 * span, 0.127), "metal_dark")


def bulk(model):
    length, beam, deck = dimensions(model)
    for index in range(-2, 3):
        pos = (0.029 + index * 0.131) * length
        solid(model, (pos, 0, deck - 0.2), (0.112 * length, 0.7 * beam, 2.4), "steel_bare")
        solid(model, (pos, 0, deck + 2.2), (0.104 * length, 0.62 * beam, 1.1), "canvas", 0, 0.94)
        if model.want(2):
            for step in (-1, 0, 1):
                solid(model, (pos + step * 0.03 * length, 0, deck + 3.2), (1.1, 0.6 * beam, 0.7), "steel_bare")
    for index in range(-2, 2):
        pos = (0.0945 + index * 0.131) * length
        model.rod((pos, 0, deck), (pos, 0, deck + 0.346 * beam), 0.039 * beam, "steel_bare")
        model.rod(
            (pos, 0, deck + 0.315 * beam), (pos + 0.123 * length, 0, deck + 0.471 * beam), 0.022 * beam, "canvas", True
        )
        if model.want(2):
            model.panel((pos, 0, deck + 0.329 * beam), (3.23, 4.41, 2.91), "paint")
            model.panel((pos, 0, deck + 0.397 * beam), (2.7, 3.97, 1.21), "glass")


def tanker(model):
    length, beam, deck = dimensions(model)
    count = 5 if model.want(1) else 2
    for side in (-1, 1):
        for index in range(count):
            pos = length * (-0.292 + 0.646 * (index + 0.5) / count)
            radius = min(0.152 * beam, 0.291 * length / count)
            model.rod((pos, side * 0.264 * beam, deck), (pos, side * 0.264 * beam, deck + 1.31), radius, "steel_bare")
            if model.want(2):
                model.rod(
                    (pos, side * 0.264 * beam, deck + 1.29),
                    (pos, side * 0.264 * beam, deck + 1.65),
                    radius * 0.44,
                    "metal_dark",
                )
                model.rod((pos, 0, deck + 2), (pos, side * 0.264 * beam, deck + 1.71), 0.51, "paint", True)
        model.rod(
            (-0.319 * length, side * 1.14, deck + 0.876),
            (0.383 * length, side * 1.14, deck + 0.876),
            0.96,
            "steel_bare",
            True,
        )


def ferry(model):
    length, beam, deck = dimensions(model)
    block(model, (-0.042 * length, 0, deck), (0.764 * length, 0.936 * beam, 0.41 * beam), 0.937)
    pilothouse(model, (0.169 * length, 0, deck + 0.41 * beam), (0.243 * length, 0.831 * beam, 0.267 * beam))
    for side in (-1, 1):
        model.rod((-23, side * 5, deck + 8), (-23, side * 5, deck + 15), 2.07, "canvas")
        model.rod((-23, side * 5, deck + 15), (-23, side * 5, deck + 16), 2.07, "rubber")
        for row in range(2):
            model.panel((-4, side * (10.13 - 0.241 * row), deck + 2.91 + 3 * row), (65, 0.49, 1.36), "glass")
            if model.want(2):
                for index in range(-9, 10):
                    model.panel(
                        (-4 + index * 3.4, side * (10.13 - 0.241 * row), deck + 2.91 + 3 * row), (0.371, 0.57, 1.49)
                    )
    if model.want(1):
        for pos in (-36, -12, -1):
            deck_boxes(model, (pos, 0, deck + 0.41 * beam), (8.5, 12, 1.692))


def fishing(model):
    length, beam, deck = dimensions(model)
    pilothouse(model, (0.161 * length, 0, deck), (0.291 * length, 0.784 * beam, 0.618 * beam))
    model.panel((-0.239 * length, 0, deck + 0.087), (0.317 * length, 0.694 * beam, 0.197), "canvas")
    for side in (-1, 1):
        model.rod((-8, side * 2.26, deck), (-6.3, side * 2.26, deck + 6.32), 0.187, "steel_bare")
        if model.want(1):
            model.rod((-6.3, side * 2.26, deck + 6.27), (-10, side * 2.26, deck + 0.26), 0.081, "metal_dark", True)
            for index in range(6):
                model.rod(
                    (index * 2 - 7, side * 3.31, deck - 1.1),
                    (index * 2 - 7, side * 3.31, deck - 0.417),
                    0.441,
                    "rubber",
                )
    model.rod((-6.3, -2.45, deck + 6.26), (-6.3, 2.45, deck + 6.26), 0.228, "steel_bare")
