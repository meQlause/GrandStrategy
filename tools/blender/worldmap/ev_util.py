import math

import numpy as np


def smooth(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3 - 2 * t)


def ramp(t, start, end):
    return min(1.0, max(0.0, (t - start) / (end - start)))


def lerp(a, b, f):
    return a + (b - a) * f


def lerp_point(a, b, f):
    return tuple(lerp(p, q, f) for p, q in zip(a, b))


def path_length(points):
    return float(sum(math.dist(a, b) for a, b in zip(points, points[1:])))


def along(points, distance):
    for a, b in zip(points, points[1:]):
        step = math.dist(a, b)
        if distance <= step or b is points[-1]:
            return lerp_point(a, b, min(1.0, distance / max(step, 1e-9)))
        distance -= step
    return tuple(points[-1])


def bezier(a, b, c, count=24):
    out = []
    for i in range(count + 1):
        u = i / count
        out.append(tuple((1 - u) ** 2 * p + 2 * u * (1 - u) * q + u * u * r for p, q, r in zip(a, b, c)))
    return out


def bulge(a, b, amount):
    mid = lerp_point(a, b, 0.5)
    dx, dy = b[0] - a[0], b[1] - a[1]
    norm = math.hypot(dx, dy) or 1.0
    return bezier(a, (mid[0] - dy / norm * amount, mid[1] + dx / norm * amount), b)


def arc_point(a, b, peak, u, ground):
    x, y = lerp(a[0], b[0], u), lerp(a[1], b[1], u)
    return np.array([x, y, lerp(ground(*a), ground(*b), u) + peak * 4 * u * (1 - u)])


def arc_points(a, b, peak, ground, count=40):
    return np.array([arc_point(a, b, peak, i / count, ground) for i in range(count + 1)])


def pulse(t, start, length):
    return math.sin(math.pi * ramp(t, start, start + length))


def fade_window(t, a, b, c, d):
    return smooth(ramp(t, a, b)) * (1 - smooth(ramp(t, c, d)))


def sub_path(points, s0, s1):
    out, done = [along(points, s0)], 0.0
    for a, b in zip(points, points[1:]):
        step = math.dist(a, b)
        if s0 < done + step and done < s1 and done > s0:
            out.append(tuple(a))
        done += step
    out.append(along(points, s1))
    return out
