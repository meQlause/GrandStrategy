from uk_geo import prism_xz


def gear(model):
    if model.name == "air_drone":
        from uk_civil_future import skids

        skids(model)
        return
    spec = model.spec
    radius = spec["radius"]
    front, rear, half = spec["gear"]
    height = radius * 0.33
    model.part("gear", ((front + rear) * spec["length"] / 2, 0, height))
    for ratio, side in ((front, 0), (rear, -1), (rear, 1)):
        pos = ratio * spec["length"]
        lat = side * half * radius
        if not model.want(1):
            profile = [
                (pos + offset * radius, alt * radius)
                for offset, alt in ((-0.21, -0.86), (0.21, -0.86), (0.066, 0.33), (-0.066, 0.33))
            ]
            model.add(prism_xz(profile, lat - 0.091 * radius, lat + 0.091 * radius), "rubber")
        else:
            wheel(model, (pos, lat, height), radius)


def wheel(model, pivot, scale):
    pos, lat = pivot[:2]
    axle = -0.62 * scale
    width = 0.092 * scale
    model.rod(pivot, (pos, lat, axle), 0.061 * scale, "steel_bare", True)
    model.rod((pos, lat - width, axle), (pos, lat + width, axle), 0.24 * scale, "rubber")
    if model.want(2):
        model.rod(pivot, (pos, lat, -0.29 * scale), 0.085 * scale, "metal_dark")
        model.rod((pos, lat - 1.1 * width, axle), (pos, lat + 1.1 * width, axle), 0.134 * scale, "steel_bare")
        for side in (-1, 1):
            outer = lat + side * width
            model.rod((pos, lat, -0.28 * scale), (pos, outer, axle), 0.042 * scale, "metal_dark", True)
