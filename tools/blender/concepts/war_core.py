import math

from mathutils import Vector

from cc_scene import UNIT, sample_bilinear

STATE = {"shape": (1, 1), "zfield": None, "fps": 24, "tilt": 0.6}


def setup(zfield, fps, tilt_deg):
    STATE["zfield"] = zfield
    STATE["shape"] = zfield.shape
    STATE["fps"] = fps
    STATE["tilt"] = math.radians(tilt_deg)


def world(px, py, zpx=0.0):
    rows, cols = STATE["shape"]
    return Vector(((px - cols / 2.0) * UNIT, (rows / 2.0 - py) * UNIT, zpx * UNIT))


def ground(px, py):
    import numpy as np
    value = sample_bilinear(STATE["zfield"], np.array([px - 0.5]), np.array([py - 0.5]))
    return float(value[0])


def on_ground(px, py, lift_px=0.0):
    spot = world(px, py)
    spot.z = ground(px, py) + lift_px * UNIT
    return spot


def rnd(seed, index, salt=0):
    value = (seed * 374761393 + index * 668265263 + salt * 2246822519) & 0xFFFFFFFF
    value = ((value ^ (value >> 13)) * 1274126177) & 0xFFFFFFFF
    return ((value ^ (value >> 16)) & 0xFFFFFF) / float(0xFFFFFF)


def smooth(value):
    value = min(max(value, 0.0), 1.0)
    return value * value * (3.0 - 2.0 * value)


def ramp(t, start, length):
    return smooth((t - start) / max(length, 1e-6))


def catmull(points, times, t):
    if t <= times[0]:
        return Vector(points[0])
    if t >= times[-1]:
        return Vector(points[-1])
    seg = max(i for i in range(len(times) - 1) if times[i] <= t)
    u = (t - times[seg]) / (times[seg + 1] - times[seg])
    p0 = Vector(points[max(seg - 1, 0)])
    p1, p2 = Vector(points[seg]), Vector(points[seg + 1])
    p3 = Vector(points[min(seg + 2, len(points) - 1)])
    return 0.5 * (2 * p1 + (p2 - p0) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u * u
                  + (3 * p1 - p0 - 3 * p2 + p3) * u * u * u)


def arc(start, end, apex, u):
    point = start.lerp(end, u)
    point.z += apex * 4.0 * u * (1.0 - u)
    return point


def hide(obj):
    obj.scale = (0.0, 0.0, 0.0)


def facing(obj, spin=0.0):
    obj.rotation_mode = "ZXY"
    obj.rotation_euler = (STATE["tilt"], 0.0, spin)


def to_map(vec):
    rows, cols = STATE["shape"]
    return vec.x / UNIT + cols / 2.0, rows / 2.0 - vec.y / UNIT
