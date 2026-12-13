import math

import bpy
from mathutils import Vector
from uk_anim_scene import CONFIG, MOTION, PREVIEW, RANDOM, Actor, box, ease, solid


def cloud(origin, duration, colour):
    puffs = []
    for index in range(13):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2)
        puff = bpy.context.object
        puff.data.materials.append(colour)
        puff.visible_shadow = False
        puffs.append((puff, RANDOM.uniform(-1, 1), index * 0.044))

    def update(seconds):
        for puff, jitter, delay in puffs:
            age = (seconds - delay) / duration
            puff.hide_render = not 0 < age < 1
            distance = age * duration * CONFIG["wind_m_s"]
            heading = math.radians(CONFIG["wind_heading_deg"]) + jitter * 0.34
            puff.location = origin + Vector((distance * math.cos(heading), distance * math.sin(heading), age * 7))
            scale = max(0.001, math.sin(math.pi * age)) * (1 + jitter * 0.35)
            puff.scale = (scale,) * 3

    return update


def group_motion(squad, seconds):
    squad.place((-14 + seconds * squad.spec["speed_m_s"], -13, 0))
    for index, (key, part) in enumerate(squad.parts.items()):
        if key.startswith("figure"):
            phase = seconds * math.tau / squad.spec["cycle_s"] + index * 2.4
            part.location.x = squad.rest[key].x + MOTION["formation_shift_m"] * math.sin(phase)
            part.location.y = squad.rest[key].y + MOTION["formation_shift_m"] * math.cos(phase * 0.6)


def land():
    vehicles = [Actor("ifv"), Actor("ifv"), Actor("spg"), Actor("mlrs"), Actor("sam_mobile")]
    squad = Actor("infantry_squad")
    tracks = [Vector(), Vector()]
    dust = [cloud(track, 2, solid("dust", (0.5, 0.37, 0.18))) for track in tracks]
    effects = [burst(unit, index) for index, unit in enumerate(vehicles[2:])]
    for index in range(3):
        Actor("forest_temperate_v0").place((index * 38 - 49, 44, 0), index + 1)

    def update(seconds):
        group_motion(squad, seconds)
        for index, unit in enumerate(vehicles[:2]):
            east = -26 + 39 * ease(seconds / PREVIEW["seconds"]) + index * unit.spec["spacing_m"]
            unit.place((east, -2, 0), 0, (0.016 * math.sin(seconds + unit.phase), 0))
            unit.parts["turret"].rotation_euler.z = 0.65 * math.sin(seconds * 0.8 + unit.phase)
            unit.parts["gun"].rotation_euler.x = 0.1 * ease(seconds * 0.6)
            tracks[index][:] = (east - 5 - 5 * ease((seconds - 1.2) / 2), -2, 0)
            dust[index](seconds - 1.2 - index * 0.32)
        for effect in effects:
            effect(seconds)

    return update


def burst(unit, index):
    east = -23 + index * 22
    unit.place((east, 11, 0))
    key = "gun" if "gun" in unit.parts else "launcher"
    part = unit.parts[key]
    vertex = max(part.data.vertices, key=lambda item: item.co.y).co.copy()
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2)
    flash = bpy.context.object
    flash.data.materials.append(solid("flare", (1, 0.56, 0.07)))
    origin = Vector()
    smoke = cloud(origin, MOTION["smoke_s"], solid("smoke", (0.37, 0.36, 0.33)))

    def update(seconds):
        elapsed = seconds - (1.6 + index * 1.06)
        lift = ease(1 + elapsed / 1.4) - ease((elapsed - 0.6) / 1.5)
        part.rotation_euler.x = lift * 0.34
        part.location.y = unit.rest[key].y - 0.26 * (ease(elapsed / 0.08) - ease(elapsed / MOTION["recoil_s"]))
        if elapsed <= MOTION["flash_s"]:
            bpy.context.view_layer.update()
            origin[:] = part.matrix_world @ vertex
            flash.location = origin
        flash.hide_render = not 0 <= elapsed < MOTION["flash_s"]
        flash.scale = (0.81, 0.52, 0.53)
        smoke(elapsed)

    return update


def runway():
    pavement = solid("tarmac", (0.14, 0.16, 0.18))
    stripe = solid("white", (0.91, 0.9, 0.81))
    box((0, -12, 0), (460, 34, 0.1), pavement)
    for pos in range(-200, 201, 20):
        box((pos, -12, 0.061), (11, 0.46, 0.015), stripe)
    for side in (-1, 1):
        box((0, -12 + side * 16, 0.061), (460, 0.32, 0.015), stripe)


def helicopter(unit, seconds):
    phase = unit.phase + seconds * unit.rate
    unit.place((-38 + 23 * ease(seconds / 6), 17, 7 + MOTION["hover_m"] * math.sin(phase)), 0, (-0.06, 0))
    rotation = phase * math.tau * MOTION["rotor_rpm"] / 60
    unit.parts["rotor_main"].rotation_euler.z = rotation
    unit.parts["rotor_tail"].rotation_euler.x = rotation * 2.5
    unit.gear(1)


def air():
    runway()
    plane = Actor("plane_narrow")
    heli = Actor("heli_transport")
    for index in range(4):
        Actor("forest_temperate_v0").place((index * 52 - 80, 54, 0), index)

    def update(seconds):
        helicopter(heli, seconds)
        progress = seconds / PREVIEW["seconds"]
        flight = ease((progress - 0.24) / 0.28) - ease((progress - 0.64) / 0.26)
        bank = math.sin(math.tau * progress) * math.radians(plane.spec["bank_deg"]) * flight
        pitch = 0.19 * math.sin(math.tau * (progress - 0.07)) * flight + 0.07 * flight
        east = -54 + 108 * (0.4 * progress + 0.6 * ease(progress))
        plane.place((east, -12 + 7 * flight, 0.06 + 24 * flight), 0.1 * bank, (pitch, bank))
        plane.gear(ease((flight - 0.22) / 0.65))

    return update
