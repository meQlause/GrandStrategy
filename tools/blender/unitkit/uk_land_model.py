from uk_geo import prism_xy
from uk_land_body import armored, truck
from uk_land_squad import squad


def turret(model, roof):
    scale = model.spec["turret"]
    base = model.spec["center"]
    model.part("turret", (base, 0, roof))
    outline = [(-1, -0.67), (0.42, -0.67), (0.88, -0.34), (0.88, 0.34), (0.42, 0.67), (-1, 0.67)]
    top = roof + 0.66 * scale
    model.add(prism_xy([(base + pos * scale, lat * scale) for pos, lat in outline], roof, top))
    model.panel((base - 0.53 * scale, 0, top + 0.015), (0.7 * scale, 0.85 * scale, 0.04), team=True)
    if model.want(1):
        for side in (-1, 1):
            lat = side * scale * 0.34
            model.rod((base + 0.16, lat, top), (base + 0.16, lat, top + 0.08), 0.22 * scale)
            model.panel((base + 0.29, lat, top + 0.15), (0.19, 0.21, 0.15), "sensor")
            model.panel((base - 0.59 * scale, side * 0.68 * scale, top - 0.28), (0.71 * scale, 0.12, 0.34))
            if model.want(2):
                model.rod((base - 0.82 * scale, lat, top), (base - 0.82 * scale, lat, top + 1.03), 0.017, "metal_dark")
                for index in range(5):
                    model.panel((base - 0.18 + index * 0.125, side * 0.67 * scale, top - 0.24), (0.11, 0.1, 0.32))
    if model.name != "apc_wheeled":
        front = base + 0.82 * scale
        height = top - scale * 0.28
        model.part("gun", (front, 0, height))
        model.panel((front, 0, height), (0.53, 0.52, 0.42))
        model.rod((front, 0, height), (model.spec["tip"], 0, height), 0.091 * scale)


def payload(model):
    model.part("launcher", (-1.32, 0, 1.3))
    model.rod((-1.32, 0, 1.28), (-1.32, 0, 1.57), 0.97)
    model.panel((-1.32, 0, 1.62), (3.4, 2.21, 0.22))
    if model.name == "mlrs":
        for side in (-1, 1):
            model.panel((-1.46, side * 0.57, 2.35), (5.2, 1.1, 1.38), rot=(0, 0.13, 0))
            model.panel((-4.045, side * 0.57, 2.69), (0.06, 0.96, 1.24), "metal_dark", rot=(0, 0.13, 0))
            if model.want(1):
                for index in range(5):
                    pos = -3.8 + index * 1.14
                    model.panel((pos, side * 1.12, 2.16 - pos * 0.13), (0.11, 0.09, 1.4), rot=(0, 0.13, 0))
    else:
        for lat in (-0.87, -0.29, 0.29, 0.87):
            model.rod((-4.63, lat, 3.22), (1.34, lat, 1.83), 0.285)
            if model.want(1):
                model.rod((-4.67, lat, 3.23), (-4.59, lat, 3.21), 0.3, "metal_dark")
        model.part("radar_dish", (1.65, 0, 1.24))
        model.rod((1.65, 0, 1.24), (1.65, 0, 3.43), 0.15, "metal_dark", True)
        model.panel((1.65, 0, 3.69), (0.25, 2.13, 1.02), "sensor", rot=(0, -0.28, 0))


def build(model):
    if model.name == "infantry_squad":
        squad(model)
    elif "turret" in model.spec:
        turret(model, armored(model))
    else:
        truck(model)
        if model.name in ("mlrs", "sam_mobile"):
            payload(model)
