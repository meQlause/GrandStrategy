import math

from uk_geo import cyl, loft


def torso(model, pos, lat, hip):
    rings = []
    for height, width, depth, lean in [
        (0, 0.17, 0.132, 0),
        (0.29, 0.197, 0.14, 0.04),
        (0.49, 0.227, 0.149, 0.073),
        (0.58, 0.169, 0.11, 0.087),
    ]:
        rings.append(
            [
                (pos + lean + math.sin(angle) * depth, lat + math.cos(angle) * width, hip + height)
                for angle in [math.tau * index / 8 for index in range(8)]
            ]
        )
    model.add(loft(rings))
    model.panel((pos - 0.146, lat, hip + 0.337), (0.161, 0.32, 0.368), "canvas", rot=(0, 0.14, 0))
    model.rod((pos + 0.09, lat, hip + 0.545), (pos + 0.102, lat, hip + 0.763), 0.115, "canvas")
    model.add(cyl((pos + 0.102, lat, hip + 0.696), (pos + 0.111, lat, hip + 0.783), 0.157, model.seg(), 0.141))
    model.add(cyl((pos + 0.111, lat, hip + 0.78), (pos + 0.114, lat, hip + 0.852), 0.141, model.seg(), 0.074))
    model.panel((pos + 0.111, lat, hip + 0.852), (0.109, 0.135, 0.021), team=True)
    model.panel((pos + 0.225, lat, hip + 0.67), (0.046, 0.185, 0.063), "glass")


def limb(model, origin, joint, end):
    model.rod(origin, joint, 0.081, small=True, tip=0.065)
    model.rod(joint, end, 0.071, small=True, tip=0.055)
    model.rod(end, (end[0] + 0.045, end[1], end[2] + 0.035), 0.062, "metal_dark", True)


def figure(model, pos, lat, stand):
    hip = 0.86 if stand else 0.47
    torso(model, pos, lat, hip)
    for side in (-1, 1):
        foot = pos + side * (0.173 if stand else 0.378)
        knee = pos + (0.12 + side * 0.095 if stand else 0.327 if side == 1 else -0.052)
        height = 0.46 if stand or side == 1 else 0.113
        bend = (knee, lat + side * 0.127, height)
        model.rod((pos, lat + side * 0.094, hip + 0.042), bend, 0.107, small=True, tip=0.087)
        model.rod(bend, (foot, lat + 0.16 * side, 0.083), 0.091, small=True, tip=0.068)
        model.panel((foot + 0.042, lat + side * 0.16, 0.072), (0.24, 0.134, 0.144), "rubber")
        model.panel((pos + 0.155, lat + side * 0.111, hip + 0.14), (0.091, 0.129, 0.161), "canvas")
        limb(
            model,
            (pos + 0.056, lat + side * 0.196, hip + 0.477),
            (pos + 0.131, lat + side * 0.257, hip + 0.226),
            (pos + 0.286, lat + side * 0.063, hip + 0.376 + side * 0.043),
        )


def squad(model):
    for index, (pos, lat) in enumerate(model.spec["positions"]):
        model.part(f"figure_{index + 1:02d}", (pos, lat, 0))
        stand = index % 3 != 0
        if model.want(2):
            figure(model, pos, lat, stand)
            continue
        height = 1.39 if stand else 1.02
        if model.want(1):
            model.panel((pos, lat, height - 0.29), (0.33, 0.464, 0.58))
            for side in (-1, 1):
                model.rod(
                    (pos, lat + side * 0.109, height - 0.57),
                    (pos + side * 0.16, lat + side * 0.134, 0.06),
                    0.113,
                    small=True,
                )
                model.rod(
                    (pos, lat + side * 0.22, height - 0.12),
                    (pos + 0.26, lat + side * 0.11, height - 0.27),
                    0.083,
                    small=True,
                )
        else:
            model.panel((pos, lat, height / 2), (0.33, 0.46, height))
        model.add(
            cyl((pos + 0.08, lat, height), (pos + 0.11, lat, height + 0.29), 0.146, model.seg(True), 0.102), "paint", 1
        )
