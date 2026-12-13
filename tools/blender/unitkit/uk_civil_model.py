from uk_geo import prism_xz


def wheels(model, axles, width, radius):
    for side in (-1, 1):
        inner = side * (width * 0.5 - 0.29)
        outer = side * (width * 0.5 + 0.01)
        for pos in axles:
            model.rod((pos, inner, radius), (pos, outer, radius), radius, "rubber", True)
            if model.want(1):
                model.rod((pos, outer, radius), (pos, outer + 0.04 * side, radius), 0.6 * radius, "steel_bare", True)
            if model.want(2):
                model.rod(
                    (pos, outer + 0.036 * side, radius),
                    (pos, outer + 0.065 * side, radius),
                    0.24 * radius,
                    "metal_dark",
                    True,
                )


def sedan(model, length, width, height):
    profile = [(-0.5, 0.21), (0.5, 0.21), (0.5, 0.48), (0.36, 0.58), (-0.46, 0.63), (-0.5, 0.56)]
    windows = [(-0.39, 0.59), (-0.21, 0.96), (0.11, 0.96), (0.32, 0.56)]
    for outline, span, mat in [(profile, 0.5, "paint"), (windows, 0.444, "glass")]:
        model.add(prism_xz([(pos * length, high * height) for pos, high in outline], -span * width, span * width), mat)
    model.panel((-0.05 * length, 0, 0.968 * height), (0.339 * length, 0.913 * width, 0.064 * height))
    wheels(model, [-1.39, 1.38], width, 0.33)
    if model.want(1):
        for side in (-1, 1):
            model.panel((-0.26, 0.447 * width * side, 0.76 * height), (0.103, 0.084, 0.39 * height))
            model.panel((1.01, 0.51 * width * side, 0.65 * height), (0.18, 0.24, 0.15), "metal_dark")
            model.panel(
                (0.499 * length, 0.325 * width * side, 0.434 * height), (0.036, 0.446, 0.13), "steel_bare", True
            )
    if model.want(2):
        model.panel((0.5 * length, 0, 0.347 * height), (0.059, 0.82, 0.194), "metal_dark")
        for side in (-1, 1):
            for pos in (-0.82, 0.08):
                model.panel((pos, 0.502 * width * side, 0.52 * height), (0.174, 0.044, 0.039), "steel_bare")


def cabin(model, center, size):
    pos, high = center
    run, width, height = size
    model.panel((pos, 0, high + 0.235 * height), (run, width, 0.47 * height))
    model.panel((pos, 0, high + 0.674 * height), (0.991 * run, 0.98 * width, 0.417 * height), "glass")
    model.panel((pos, 0, high + 0.933 * height), (run, width, 0.134 * height))
    if model.want(1):
        count = max(2, round(run / 1.4))
        for side in (-1, 1):
            for index in range(count + 1):
                model.panel(
                    (pos + run * (index / count - 0.494), side * 0.484 * width, high + 0.673 * height),
                    (0.087, 0.064 * width, 0.43 * height),
                )
            model.panel(
                (pos + run * 0.499, side * width * 0.33, high + 0.24 * height), (0.057, 0.46, 0.16), "steel_bare", True
            )


def road(model, length, width, height):
    truck = model.name == "veh_truck"
    wheels(model, [-4.1, -2.79, 4.58] if truck else [-3.56, 3.56], width, 0.514)
    if truck:
        model.panel((0, 0, 0.813), (length, 0.81 * width, 0.56), "metal_dark")
        cabin(model, (0.385 * length, 1.075), (0.23 * length, width, 0.63 * height))
        model.panel((-0.124 * length, 0, 2.488), (0.752 * length, width, 2.824), "canvas")
        if model.want(1):
            model.panel((0.5 * length, 0, 1.458), (0.057, 1.53, 0.5), "metal_dark")
            model.panel((-0.5 * length, 0, 2.488), (0.046, 0.948 * width, 2.65))
    else:
        cabin(model, (0, 0.47), (length, width, height - 0.47))
        model.panel((-0.2 * length, 0, height + 0.085), (3.1, 1.71, 0.21), "canvas")
    if model.want(2):
        for side in (-1, 1):
            for index in range(-5, 4):
                pos = length * (index * 0.074 - 0.057)
                model.panel(
                    (pos, side * width * 0.501, 2.471 if truck else 1.11), (0.048, 0.036, 2.85 if truck else 1.11)
                )
            model.panel((0.447 * length, side * 0.536 * width, 2.25), (0.19, 0.29, 0.42), "metal_dark")


def build(model):
    if model.spec["budget"] == "sea":
        from uk_civil_sea import ship

        ship(model)
    elif model.spec["budget"] == "air":
        from uk_civil_air import aircraft
        from uk_civil_future import supersonic, vertical

        if model.name.startswith("air_"):
            vertical(model)
        elif model.name == "plane_supersonic":
            supersonic(model)
        else:
            aircraft(model)
    elif model.name.startswith(("train_", "pod_")):
        from uk_civil_rail import train

        train(model)
    else:
        builder = sedan if model.name == "veh_car" else road
        builder(model, model.spec["length"], model.spec["width"], model.spec["height"])
