import math

import bpy
from uk_anim_scene import CONFIG, MOTION, PREVIEW, Actor, arc, box, ease, solid


def road():
    asphalt = solid("asphalt", (0.12, 0.14, 0.15))
    paint = solid("stripe", (0.86, 0.82, 0.62))
    box((0, 0, 0), (210, 12, 0.12), asphalt)
    for side in (-1, 1):
        box((0, side * 5.2, 0.07), (210, 0.16, 0.01), paint)
    for pos in range(-96, 100, 8):
        box((pos, 0, 0.07), (4, 0.18, 0.01), paint)
    cars = [Actor(name) for name in ("veh_bus", "veh_car", "veh_truck", "veh_car", "veh_car", "veh_car")]
    for index in range(7):
        side = (-1) ** index
        Actor("forest_temperate_v0").place((index * 24 - 72, side * 39, 0), index)

    def update(seconds):
        for index, car in enumerate(cars):
            direction = (-1) ** index
            speed = min(car.spec["speed_m_s"], cars[index % 2].spec["speed_m_s"])
            offset = (1 - index // 2) * (speed * MOTION["headway_s"] + 11)
            pos = offset + speed * (seconds - PREVIEW["seconds"] / 2) * car.rate
            car.place((direction * pos, -direction * 2.6, 0.07), 0 if direction > 0 else math.pi)

    return update


def tracks(radius):
    gravel = solid("gravel", (0.26, 0.24, 0.2))
    metal = solid("rail", (0.51, 0.52, 0.54))
    wood = solid("tie", (0.115, 0.085, 0.06))
    for index in range(-60, 61):
        east, north, angle = arc(index * 2, radius)
        box((east, north - 9, 0), (2.15, 5, 0.28), gravel, angle)
        for offset in (-0.5, 0.5):
            pos, lat, heading = arc(index * 2 + offset, radius)
            box((pos, lat - 9, 0.17), (0.32, 3, 0.13), wood, heading)
        for side in (-0.72, 0.72):
            center = (east - side * math.sin(angle), north - 9 + side * math.cos(angle), 0.29)
            box(center, (2.04, 0.15, 0.18), metal, angle)


def rail():
    train = Actor("train_electric")
    radius = train.spec["turn_radius_m"]
    tracks(radius)
    wagon = train.parts["wagon"]
    spacing = abs(train.parts["head"].location.y - wagon.location.y)
    wagons = [train.parts["head"], wagon]
    for index in range(2):
        clone = wagon.copy()
        bpy.context.collection.objects.link(clone)
        wagons.append(clone)
    wagons.append(train.parts["tail"])
    for part in wagons:
        part.parent = None
    for index in range(4):
        Actor("forest_temperate_v0").place((index * 54 - 80, 47, 0), index)

    def update(seconds):
        distance = 135 * ease(seconds / PREVIEW["seconds"]) - 33
        for index, part in enumerate(wagons):
            east, north, angle = arc(distance - index * spacing, radius)
            part.location = (east, north - 9, 0.38)
            part.rotation_euler = (
                0,
                math.radians(train.spec["bank_deg"]) * math.sin(seconds * math.pi / 6),
                angle - math.pi / 2,
            )

    return update


def foam(ship):
    length = ship.stats["size_m"][0]
    white = solid("foam", (0.66, 0.84, 0.89))
    bubbles = []
    for side in (-1, 1):
        for index in range(38):
            bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1)
            obj = bpy.context.object
            obj.data.materials.append(white)
            obj.parent = ship.body
            bubbles.append((obj, side, index / 38))

    def update(seconds):
        for obj, side, offset in bubbles:
            phase = (offset + seconds * ship.spec["speed_m_s"] / length) % 1
            ripple = math.sin(phase * 86 + side * seconds * 4) * 0.006
            obj.location = (side * length * (0.036 + phase * 0.17 + ripple), -length * (0.45 + phase), 0.15)
            width = (1 - phase) * length * (0.017 + ripple)
            obj.scale = (width, width * 1.85, 0.12)

    return update


def sea():
    ships = [Actor("ship_container"), Actor("ship_fishing")]
    wakes = [foam(ship) for ship in ships]

    def update(seconds):
        for index, ship in enumerate(ships):
            spec = ship.spec
            distance = spec["speed_m_s"] * ship.rate * (seconds - 3)
            east, north, angle = arc(distance, spec["turn_radius_m"])
            phase = math.tau * seconds / spec["cycle_s"] + ship.phase
            sway = math.radians(spec["sway_deg"])
            tilt = (sway * 0.42 * math.sin(phase), sway * math.cos(phase))
            heading = index * 2.6
            pos = east * math.cos(heading) - north * math.sin(heading)
            lat = east * math.sin(heading) + north * math.cos(heading)
            ship.place((pos + index * 53, lat + 24 - index * 114, 0), angle + heading, tilt)
            wakes[index](seconds)

    return update


def energy_port():
    port = Actor("port_container")
    port.place((-70, -87, 0))
    turbines = [Actor("energy_wind_farm"), Actor("energy_wind_offshore")]
    for index, unit in enumerate(turbines):
        unit.place((133, index * 115 - 94, 0), math.radians(CONFIG["wind_heading_deg"]))

    def update(seconds):
        for unit in turbines:
            spin = unit.phase + seconds * unit.rate * math.tau / unit.spec["cycle_s"]
            unit.parts["wind_rotor"].rotation_euler.x = -spin
        for index, suffix in enumerate(("", "_2")):
            phase = port.phase + index * 2.3 + seconds * math.tau / port.spec["cycle_s"]
            key = "trolley" + suffix
            port.parts[key].location.x = port.rest[key].x + 19 * math.sin(phase)

    return update
