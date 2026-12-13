from uk_structure_buildings import cabin, hall, perimeter, tower


def army_base(model, size):
    perimeter(model, size, 0.4)
    for east in (-39, -13, 13):
        hall(model, (east, 24, 0.4), (21, 28, 7))
        cabin(model, (east, -25, 0.4), (20, 11, 7))
    cabin(model, (39, 21, 0.4), (20, 21, 10), True)
    tower(model, (45, -24, 0.4), 12)
    if model.want(1):
        model.panel((0, 0, 0.41), (size[0], 8, 0.1), "metal_dark")
        for east in range(-54, 55, 9):
            model.panel((east, 0, 0.5), (4.8, 0.28, 0.1), "steel_bare")


def air_base(model, size):
    length, width = size
    strip = -width * 0.28
    model.panel((0, strip, 0.5), (length, 36, 0.2), "metal_dark")
    model.panel((0, 2, 0.5), (length - 48, 18, 0.2), "metal_dark")
    for side in (-1, 1):
        model.panel((side * (length / 2 - 33), strip / 2 - 4.5, 0.5), (18, -strip - 25, 0.2), "metal_dark")
        for step in range(4):
            east = side * (length / 2 - 22)
            model.panel((east, strip + step * 8 - 12, 0.65), (26, 4, 0.1), "steel_bare")
        for step in (1, 2, 3):
            hall(model, (side * step * 61, 58, 0.4), (48, 45, 12), step == 1)
    tower(model, (0, 62, 0.4), 28)
    if model.want(1):
        for east in range(-525, 526, 50):
            model.panel((east, strip, 0.65), (26, 1.6, 0.1), "steel_bare")
        for side in (-1, 1):
            model.panel((0, strip + side * 17, 0.65), (length, 1.2, 0.1), "steel_bare")
            cabin(model, (side * 265, 58, 0.4), (64, 26, 9), True)
    if model.want(2):
        for east in range(-550, 551, 25):
            for side in (-1, 1):
                model.panel((east, strip + side * 20, 0.82), (1, 1, 0.84), "sensor")


def naval_base(model, size):
    length, width = size
    model.panel((-length / 4, 0, 1), (length / 2, width, 2), "steel_bare")
    for north in (-42, 0, 42):
        model.panel((length / 4, north, 1.6), (length / 2, 12, 0.8), "canvas")
        hall(model, (-49, north, 2), (32, 29, 10), north == 0)
        if model.want(1):
            for east in (8, 24, 40, 56, 72):
                for side in (-1, 1):
                    model.panel((east, north + side * 5, 0.65), (1.3, 1.3, 1.3), "metal_dark")
                    if model.want(2):
                        model.rod((east, north + side * 5, 2), (east, north + side * 5, 2.86), 0.52, "rubber", True)
    tower(model, (-13, 19, 2), 15)
    if model.want(1):
        cabin(model, (-14, -26, 2), (15, 31, 7), True)


def supply_depot(model, size):
    perimeter(model, size, 0.4)
    for east in (-32, -8):
        for north in (-20, 20):
            hall(model, (east, north, 0.4), (20, 25, 7), east == -8)
    cabin(model, (25, 23, 0.4), (32, 13, 6), True)
    for east in (15, 32):
        for north in (-25, -16, -7):
            model.panel((east, north, 3), (12, 7.6, 5.2), "metal_dark")
            if model.want(1):
                for step in (-2.5, 0, 2.5):
                    model.panel((east, north + step, 5.6), (12, 2.35, 0.24), "steel_bare")
            if model.want(2):
                for side in (-1, 1):
                    for step in range(-4, 5):
                        model.panel((east + step * 1.35, north + side * 3.8, 3), (0.23, 0.16, 5.2), "paint")
