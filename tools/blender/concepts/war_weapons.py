from mathutils import Vector

from cc_scene import UNIT
from war_core import arc, rnd
from war_fx import Emitter, Trail

FIRE_HOT = ("#FFF6D0", "#FF7A1E")


def fixed(point):
    return lambda _t: point


def flash(mats, t, point, size, colour=FIRE_HOT, life=0.14):
    Emitter(mats, {"kind": "flash", "source": fixed(point), "start": t, "life": life, "size": (size * 0.6, size),
                   "colour": colour, "fade_in": 0.05, "seed": int(t * 997) % 9973})
    Emitter(mats, {"kind": "glow", "source": fixed(point), "start": t, "life": life * 1.6, "size": (size * 1.6, size * 2.2),
                   "colour": ("#FFC070", "#FF7A2A"), "alpha": 0.7, "fade_in": 0.05, "seed": int(t * 991) % 9973})


def puff(mats, t, point, size, colour=("#8E8E92", "#C9C9CC"), life=1.2, burst=2):
    Emitter(mats, {"kind": "smoke", "source": fixed(point), "start": t, "life": life, "burst": burst,
                   "size": (size * 0.5, size * 1.6), "colour": colour, "alpha": 0.7, "vel": (0, 0, 2.0),
                   "jitter": 1.5, "spread": 0.6, "wind": 0.6, "seed": int(t * 733) % 9973})


def splash(mats, t, point, size=4.0):
    lifted = point + Vector((0, 0, size * 0.75 * UNIT))
    Emitter(mats, {"kind": "splash", "source": fixed(lifted), "start": t, "life": 1.0, "burst": 2,
                   "size": (size * 0.5, size * 1.3), "colour": ("#FFFFFF", "#E8F6FF"), "alpha": 1.0, "stretch": 1.7,
                   "spread": 0.7, "spin": 0.05, "fade_in": 0.05, "seed": int(t * 389) % 9973})
    Emitter(mats, {"kind": "ring", "source": fixed(point + Vector((0, 0, 0.02 * UNIT))), "start": t, "life": 1.1,
                   "size": (size * 0.4, size * 2.0), "colour": ("#FFFFFF", "#FFFFFF"), "alpha": 0.8, "flat": True,
                   "seed": int(t * 211) % 9973})


def explosion(mats, t, point, size):
    flash(mats, t, point + Vector((0, 0, size * 0.3 * UNIT)), size * 2.2, ("#FFFFFF", "#FFB040"), 0.3)
    Emitter(mats, {"kind": "fire", "source": fixed(point + Vector((0, 0, size * 0.4 * UNIT))), "start": t,
                   "life": 0.9, "burst": 4, "size": (size * 0.6, size * 1.5), "colour": ("#FFFFFF", "#FF5A14"),
                   "vel": (0, 0, size * 1.2), "jitter": size * 0.9, "spread": size * 0.2, "spin": 0.08,
                   "seed": int(t * 577) % 9973})
    Emitter(mats, {"kind": "ring", "source": fixed(point + Vector((0, 0, 0.05 * UNIT))), "start": t, "life": 0.7,
                   "size": (size * 0.5, size * 5.0), "colour": ("#FFF4D8", "#FFF4D8"), "alpha": 0.75, "flat": True,
                   "seed": int(t * 131) % 9973})
    puff(mats, t + 0.15, point, size * 1.2, ("#2B2A2C", "#6A6668"), 2.4, 4)


def shell(mats, t0, flight, start, end, look):
    apex = (end - start).length * look.get("apex", 0.12)

    def path(time):
        if time < t0 or time > t0 + flight:
            return None
        return arc(start, end, apex, (time - t0) / flight)

    Trail(mats, {"kind": "tracer", "path": path, "history": look.get("history", 0.1), "samples": 5,
                 "width": (look.get("width", 0.5), look.get("width", 0.5) * 0.4), "colour": look.get("colour", "#FFD27A"),
                 "alpha": (1.0, 0.0)})
    return t0 + flight


def missile_path(t0, flight, start, end, stop):
    def path(time):
        if time < t0:
            return None
        u = min((time - t0) / flight, stop)
        mid = start.lerp(end, 0.45)
        mid.z += max((end - start).length * 0.22, 8.0 * UNIT)
        return (1 - u) ** 2 * start + 2 * u * (1 - u) * mid + u * u * end
    return path


def missile(mats, spec, start, end):
    t0, flight, stop = spec["t"], spec["flight"], spec.get("stop", 1.0)
    path = missile_path(t0, flight, start, end, stop)
    Trail(mats, {"kind": "trail", "path": path, "history": 1.4, "samples": 22, "width": (0.5, 2.4),
                 "colour": "#F4F4F2", "alpha": (0.9, 0.0)})
    head_end = t0 + flight * stop
    Emitter(mats, {"kind": "flash", "source": lambda tt: path(tt), "start": t0, "end": head_end, "period": 1 / 24,
                   "life": 1 / 12, "size": (1.6, 2.2), "colour": ("#FFF3C0", "#FF9A3A"), "fade_in": 0.01,
                   "seed": int(t0 * 101)})
    flash(mats, t0, start, 3.0)
    puff(mats, t0, start, 2.0)
    return head_end, path(head_end)


def burst_at(seed, index, spread_px):
    return Vector(((rnd(seed, index, 7) - 0.5) * 2 * spread_px * UNIT, (rnd(seed, index, 8) - 0.5) * 2 * spread_px * UNIT,
                   0.0))
