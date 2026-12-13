from uk_hub_airport import control, hangar, paving, runway


def airport_regional(model):
    end = model.spec["length"] / 2
    axis = model.spec["width"] / 2
    runway(model, end, 30 - axis)
    paving(model, (35 - end, end - 35, 130 - axis, 160 - axis), "metal_dark")
    for side in (-1, 1):
        for station in (end - 50, 210):
            offset = station * side
            paving(model, (offset - 15, offset + 15, 60 - axis, 130 - axis), "metal_dark")
    paving(model, (-490, 490, 160 - axis, axis), "steel_bare")
    model.panel((0, 151, 9), (320, 64, 18), "glass")
    model.panel((0, 151, 19), (326, 68, 3), "canvas")
    model.panel((0, 151, 21), (60, 16, 1.4), "paint", True)
    for east in (-112, 112):
        model.panel((east, 72, 6), (28, 96, 12), "paint")
        model.panel((east, 72, 13), (33, 98, 2), "canvas")
        boarding(model, east)
    if model.want(2):
        for east in range(-150, 151, 12):
            model.panel((east, 119, 9), (1.7, 2, 18), "paint")
    hangar(model, -370, 92)
    control(model)


def boarding(model, east):
    for side in (-1, 1):
        for north in (42, 95):
            tip = east + side * 42
            if model.want(1):
                model.panel((east + side * 28, north, 7), (28, 5, 4), "steel_bare")
                model.panel((tip, north, 4.5), (6, 6, 9), "glass")
            if model.want(2):
                model.panel((tip, north, 9), (7, 7, 1), "canvas")
                for offset in range(-8, 9, 4):
                    model.panel((east + side * 28 + offset, north, 7), (0.42, 5.4, 4.4), "metal_dark")


def shed(model, center, size):
    east, north, base = center
    length, width, height = size
    model.panel((east, north, base + height / 2), size, "paint")
    model.panel((east, north, base + height), (length + 1, width + 1, 0.9), "canvas")
    if model.want(1):
        for side in (-1, 1):
            model.panel(
                (east, north + side * width / 2, base + height * 0.4), (length * 0.7, 0.35, height * 0.76), "glass"
            )
    if model.want(2):
        for index in range(-6, 7):
            model.panel(
                (east + index * length / 13, north, base + height + 0.48), (0.14, width + 1, 0.15), "steel_bare"
            )
        for index in range(-4, 5):
            model.panel(
                (east + index * length / 12, north + width / 2, base + height / 2), (0.36, 0.5, height), "paint"
            )


def port_oil(model):
    model.panel((0, 0, 1.5), (model.spec["length"], model.spec["width"], 3), "steel_bare")
    model.panel((0, 89, 2), (15, 46, 2), "rubber")
    model.panel((0, 119, 2), (196, 14, 2), "steel_bare")
    for side in (-1, 1):
        for east in (42, 101):
            for north in (-33, 25):
                tank(model, side * east, north)
        if model.want(1):
            for east in (20, 56, 92):
                model.panel((side * east, 119, 1), (5, 13, 2), "metal_dark")
            model.rod((side * 3, -33, 5), (side * 3, 119, 5), 1, "canvas", True)
            model.rod((side * 3, 119, 5), (side * 78, 119, 5), 1, "canvas", True)
        if model.want(2):
            for east in (25, 49, 73):
                model.rod((side * east, 119, 4), (side * east, 119, 20), 1.5, "canvas")
                model.rod((side * east, 119, 20), (side * east, 131, 24), 1, "paint")
                model.rod((side * east, 131, 24), (side * east, 135, 12), 0.78, "metal_dark")
    shed(model, (0, -52, 3), (26, 17, 8))


def tank(model, east, north):
    model.rod((east, north, 3), (east, north, 22), 23, "paint")
    if model.want(1):
        model.rod((east, north, 22), (east, north, 26), 23.4, "steel_bare", tip=3)
    if model.want(2):
        model.rod((east, north, 17), (east, north, 19), 23.15, "canvas")
        model.rod((east, north, 26), (east, north, 27), 2, "metal_dark", True)


def harbour_fishing(model):
    model.panel((0, -20, 1), (model.spec["length"], model.spec["width"] - 40, 2), "steel_bare")
    for east in (-42, 0, 42):
        shed(model, (east, -23, 2), (32, 17, 7))
        model.panel((east, 17.5, 1.6), (6, 40, 0.8), "rubber")
        if model.want(1):
            for north in (3, 12, 21, 30, 36):
                for side in (-1, 1):
                    model.panel((east + side * 2.5, north, 0.6), (0.8, 0.8, 1.2), "metal_dark")
                    if model.want(2):
                        model.rod((east + side * 2.5, north, 2), (east + side * 2.5, north, 2.8), 0.31, "paint", True)
        if model.want(2):
            for north in range(40):
                model.panel((east, north - 2, 1.88), (6.08, 0.25, 0.17), "paint")
