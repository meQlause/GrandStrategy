import math

from uk_geo import loft, prism_xy, prism_xz


def fuselage(model, profile, material="paint"):
    length, radius = model.spec["length"], model.spec["radius"]
    count = 6 if not model.want(1) else model.seg() + (8 if model.want(2) else 4)
    angles = [math.tau * index / count for index in range(count)]
    rings = [
        [
            (pos * length, math.cos(angle) * width * radius, (alt + math.sin(angle) * height) * radius)
            for angle in angles
        ]
        for pos, width, alt, height in profile
    ]
    model.add(loft(rings), material)


def engines(model, side, jet):
    length, radius = model.spec["length"], model.spec["radius"]
    count = model.spec["engines"] // 2
    for index in range(count):
        if jet:
            front, rear = 0.19 * length, -0.49 * length
            lat, alt, size = side * 0.76 * radius, 0.89 * radius, 0.56 * radius
        else:
            lat = side * (0.215 + index * 0.137) * model.spec["span"]
            front = (0.16 - index * 0.062) * length
            rear = front - length * 0.138
            alt, size = 0.51 * radius, 0.49 * radius
            model.panel((front - size * 2, lat, alt + size), (3.5 * size, 0.32 * size, size))
        model.rod((rear, lat, alt), (front, lat, alt), size, small=not model.want(1))
        if model.want(1):
            model.rod((front, lat, alt), (front + 0.04, lat, alt), size * 0.87, "metal_dark")
            model.rod((rear - 0.41 * size, lat, alt), (rear, lat, alt), size * 0.81, "metal_dark", tip=size)
        if model.want(2):
            model.rod((front, lat, alt), (front + 0.23 * size, lat, alt), size * 0.27, "steel_bare", tip=size * 0.095)
            for index in range(12):
                angle = index * math.tau / 12
                offset = math.cos(angle) * 0.52 * size
                height = math.sin(angle) * 0.52 * size
                model.panel(
                    (front + 0.048, lat + offset, alt + height),
                    (0.04, size * 0.59, size * 0.073),
                    "metal_dark",
                    rot=(angle, 0.27, 0),
                )


def wing(model, side, jet):
    length, radius = model.spec["length"], model.spec["radius"]
    tip = 0.5 * side * model.spec["span"]
    root = 0.21 if jet else 0.14
    rear = -0.29 if jet else -0.075
    nose = root - model.spec["sweep"]
    chord = 0.078 if jet else 0.061
    alt = (1.08 if jet else 1.43) * radius
    outline = [(root * length, 0), (nose * length, tip), ((nose - chord) * length, tip), (rear * length, 0)]
    model.add(prism_xy(outline, alt - 0.12 * radius, alt + 0.045 * radius))
    stripe = [(length * (root + (nose - root) * ratio - 0.012), ratio * tip) for ratio in (0.54, 0.69)]
    stripe += [(length * (rear + (nose - chord - rear) * ratio + 0.012), ratio * tip) for ratio in (0.69, 0.54)]
    model.add(prism_xy(stripe, alt + 0.042 * radius, alt + 0.06 * radius), "paint", 1)
    if model.want(1):
        for start, end in ((0.29, 0.63), (0.65, 0.93)):
            edge = [(length * (rear + (nose - chord - rear) * ratio), ratio * tip) for ratio in (start, end)]
            flap = edge + [(pos + 0.027 * length, lat) for pos, lat in reversed(edge)]
            model.add(prism_xy(flap, alt + 0.043 * radius, alt + 0.053 * radius), "metal_dark")
    if model.want(2):
        for ratio in (0.27, 0.49, 0.69, 0.88):
            pos = length * (rear + (nose - chord - rear) * ratio)
            model.rod(
                (pos - 0.015 * length, ratio * tip, alt),
                (pos + 0.067 * length, ratio * tip, alt),
                0.072 * radius,
                small=True,
                tip=0.12 * radius,
            )


def tail(model, side, jet):
    length, radius = model.spec["length"], model.spec["radius"]
    width = side * length * (0.25 if jet else 0.19)
    alt = radius * (1.19 if jet else 1.77)
    outline = [(-0.23 * length, 0), (-0.425 * length, width), (-0.49 * length, width), (-0.46 * length, 0)]
    model.add(prism_xy(outline, alt, alt + radius * 0.1))
    if model.name == "uav_male":
        profile = [
            (-0.27 * length, alt),
            (-0.39 * length, 3.43 * radius),
            (-0.46 * length, 3.43 * radius),
            (-0.45 * length, alt),
        ]
        model.add(prism_xz(profile, 0.93 * width, 0.96 * width))
    elif jet or side == 1:
        lat = side * radius * 0.76 if jet else 0
        profile = [
            (-0.2 * length, alt),
            (-0.395 * length, 3.8 * radius),
            (-0.49 * length, 3.8 * radius),
            (-0.47 * length, alt),
        ]
        model.add(prism_xz(profile, lat - 0.064 * radius, lat + 0.064 * radius))
        if model.want(1):
            model.panel(
                (-0.445 * length, lat, 3.43 * radius), (0.065 * length, 0.145 * radius, 0.34 * radius), team=True
            )


def cabin(model, jet):
    radius, length = model.spec["radius"], model.spec["length"]
    if jet:
        fuselage(
            model,
            [(0.114, 0.16, 1.77, 0.08), (0.20, 0.5, 1.91, 0.48), (0.29, 0.49, 1.9, 0.53), (0.373, 0.12, 1.51, 0.1)],
            "glass",
        )
        if model.want(2):
            fuselage(model, [(0.25, 0.52, 1.9, 0.54), (0.256, 0.52, 1.9, 0.54)])
    elif model.want(1):
        fuselage(model, [(0.362, 0.91, 1.72, 0.19), (0.416, 0.76, 1.62, 0.17), (0.451, 0.49, 1.39, 0.15)], "glass")
        if model.want(2):
            for side in (-1, 1):
                for index in range(19):
                    pos = (0.32 - index * 0.03) * length
                    model.panel((pos, side * radius * 0.95, radius * 1.34), (0.36, 0.27, 0.43), "glass")
                model.panel((0.33 * length, side * radius * 0.93, 1.14 * radius), (1.07, 0.24, 1.54), team=True)


def build(model):
    if "blades" in model.spec:
        from uk_air_rotor import helicopter

        helicopter(model)
        return
    jet = model.name in ("fighter", "strike")
    drone = model.name == "uav_male"
    radius = model.spec["radius"]
    nose = 0.07 if jet or drone else 0.22
    profile = [
        (-0.5, 0.17, 1.54, 0.18),
        (-0.29, 0.87, 1.14, 0.84),
        (-0.17, 1, 1, 1),
        (0.22, 1, 1, 1),
        (0.36, 0.91, 1.02, 0.92),
        (0.445, 0.51, 0.97, 0.53),
        (0.5, nose, 0.94, nose),
    ]
    if jet:
        profile = [
            (-0.48, 0.42, 1, 0.46),
            (-0.22, 1.14, 1, 0.92),
            (0.16, 1, 1, 1),
            (0.31, 0.72, 1, 0.75),
            (0.5, 0.065, 0.92, 0.08),
        ]
    fuselage(model, profile)
    if not drone:
        cabin(model, jet)
    for side in (-1, 1):
        wing(model, side, jet)
        tail(model, side, jet)
        engines(model, side, jet)
        if model.want(2) and (drone or jet):
            details(model, side)
    if drone:
        from uk_air_rotor import propeller

        model.rod((3.5, 0, 0.32), (3.5, 0, 0.05), 0.29, "sensor", True)
        propeller(model, "prop", (-5.35, 0, radius * 1.54), 1, 3)
    if model.name == "awacs":
        for side in (-1, 1):
            model.panel((-4, side * 1.46, 5.82), (2, 0.32, 3.7), rot=(-side * 0.21, 0, 0))
        model.part("radar_dish", (-4, 0, 7.4))
        model.rod((-4, 0, 7.32), (-4, 0, 8.51), 4.61, "sensor")
        if model.want(1):
            model.panel((-4, 0, 8.52), (8.9, 0.71, 0.04), "steel_bare")


def details(model, side):
    radius, length = model.spec["radius"], model.spec["length"]
    for index in range(7):
        pos = length * (0.039 - index * 0.012)
        model.panel(
            (pos, side * radius * 0.47, radius * 1.865),
            (0.065, 0.29 * radius, 0.066),
            "metal_dark",
            rot=(-side * 0.45, 0, 0),
        )
    for ratio in (0.37, 0.73):
        lat = ratio * side * model.spec["span"] / 2
        front = ((0.14 if model.name == "uav_male" else 0.21) - ratio * model.spec["sweep"]) * length
        alt = (1.4 if model.name == "uav_male" else 1.053) * radius
        model.rod((front, lat, alt), (front + 0.017 * length, lat, alt), 0.045, "sensor", True)
    model.rod(
        (-0.15 * length, 0.63 * side * radius, 1.55 * radius),
        (-0.26 * length, 0.63 * side * radius, 1.48 * radius),
        0.095 * radius,
        "metal_dark",
    )
