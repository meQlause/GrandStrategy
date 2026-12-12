import math

import numpy as np

import ev_util
from ev_util import ramp, smooth


def veil(stage, alpha, color="veil"):
    stage.canvas.flat(np.ones((stage.canvas.h, stage.canvas.w), np.float32), stage.color(color), alpha)


def puff(stage, c, age, life, size, color="smoke", drift=(0.0, 0.0)):
    u = age / life
    if not 0 <= u < 1:
        return
    p = (c[0] + drift[0] * age, c[1] + drift[1] * age)
    r = size * (0.35 + 0.65 * math.sqrt(u))
    fade = (1 - u) ** 0.8
    stage.canvas.disc(p, r + stage.canvas.px * 1.2, stage.color("ink"), 0.55 * fade)
    stage.canvas.disc(p, r, stage.color(color), 0.92 * fade)


def puffs(stage, c, t, period, life, size, count=3, spread=3.0, drift=(0.4, 0.2)):
    for i in range(count):
        age = (t - i * period / count) % period
        jitter = ((i * 7919) % 13 / 13 - 0.5) * spread
        puff(stage, (c[0] + jitter, c[1] - jitter * 0.6), age, life, size, drift=drift)


def blast(stage, c, age, radius, life=1.2):
    u = age / life
    if not 0 <= u < 1:
        return
    cv = stage.canvas
    r = radius * (0.25 + 0.75 * math.sqrt(u))
    fade = (1 - u) ** 0.7
    cv.disc(c, r * 1.05 + cv.px, stage.color("ink"), 0.8 * fade)
    cv.disc(c, r, stage.color("fire"), 0.95 * fade)
    cv.disc(c, r * 0.55 * (1 - u * 0.5), stage.color("paper"), 0.95 * fade)
    cv.ring(c, radius * (0.5 + 1.1 * u), radius * 0.12, stage.color("paper"), 0.8 * fade)


def cross(stage, c, size, color, width, alpha=1.0, rotate=0.7854):
    cv = stage.canvas
    for k in (0, math.pi / 2):
        d = (math.cos(rotate + k) * size, math.sin(rotate + k) * size)
        cv.inked([(c[0] - d[0], c[1] - d[1]), (c[0] + d[0], c[1] + d[1])], width, color, stage.color("ink"), alpha, outline=width * 0.25)


def token(stage, c, color, size=4.0, height=2.4, yaw=0.0, alpha=1.0):
    poly = [(size, 0), (size * 0.3, size * 0.55), (-size * 0.8, size * 0.55), (-size * 0.8, -size * 0.55), (size * 0.3, -size * 0.55)]
    z = stage.ground(*c)
    stage.solids.prism((c[0], c[1], z), poly, height, yaw, (*color, alpha), outline=size * 0.12)


def site_icon(stage, c, color, radius, alpha=1.0):
    cv = stage.canvas
    cv.disc(c, radius * 1.15, stage.color("ink"), alpha)
    cv.disc(c, radius, stage.color("paper"), alpha)
    cv.disc(c, radius * 0.55, color, alpha)


def dotted(stage, points, color, alpha, width, pitch, offset=0.0, upto=None):
    stage.canvas.line(points, width, color, alpha, dash=(width * 1.2, pitch), upto=upto, offset=offset)


def flow_dots(stage, points, color, t, speed, spacing, radius, alpha=1.0):
    total = ev_util.path_length(points)
    n = int(total / spacing)
    for i in range(n + 1):
        d = (i * spacing + t * speed) % total
        c = ev_util.along(points, d)
        stage.canvas.disc(c, radius * 1.25, stage.color("ink"), alpha)
        stage.canvas.disc(c, radius, color, alpha)


def sphere_marker(stage, c, color, r, alpha=1.0, outline=0.4):
    stage.solids.sphere(np.array(c), r, (*color, alpha), outline=outline)


def trail_tube(stage, pts, width, color, fade_len, head_alpha=1.0):
    n = len(pts)
    if n < 2:
        return
    a = np.clip(np.arange(n) / max(1, fade_len), 0, 1) * head_alpha
    cols = np.array([(*color, v) for v in a])
    stage.solids.tube(pts, np.full(n, width), cols, outline=width * 0.22)


def flight(stage, a, b, peak, u, color, width, fade_pts=18, track_alpha=0.45, trail_fade=1.0, head=True, samples=44):
    count = max(2, int(samples * max(u, 0.02)))
    pts = np.array([ev_util.arc_point(a, b, peak, u * i / (count - 1), stage.ground) for i in range(count)])
    if trail_fade > 0:
        trail_tube(stage, pts, width, color, fade_pts, trail_fade)
    stage.canvas.line(pts[:, :2], width * 0.9, stage.color("ink"), track_alpha * trail_fade, dash=(width * 1.1, width * 1.4))
    if head and 0 < u < 1:
        sphere_marker(stage, pts[-1], stage.color("paper"), width * 1.5, 1.0, width * 0.5)
    return pts


def sky_burst(stage, p, age, radius, life=0.9):
    u = age / life
    if not 0 <= u < 1:
        return
    r = radius * (0.3 + 0.7 * math.sqrt(u))
    fade = (1 - u) ** 0.6
    stage.solids.sphere(np.array(p), r, (*stage.color("fire"), fade), outline=r * 0.12)
    stage.solids.sphere(np.array(p), r * 0.55, (*stage.color("paper"), fade))
    stage.canvas.ring((p[0], p[1]), radius * (0.6 + 1.4 * u), radius * 0.1, stage.color("paper"), 0.8 * fade)
    for k in range(5):
        a = k * 1.2566 + 0.4
        q = np.array(p) + np.array([math.cos(a) * r * 1.6 * u, math.sin(a) * r * 1.6 * u, -radius * 2.5 * u * u])
        stage.solids.sphere(q, radius * 0.16, (*stage.color("fire"), fade))


def rising_smoke(stage, c, age, count, size, height, color="smoke", life=3.0):
    for i in range(count):
        a = age - i * life / count
        if 0 <= a < life * 1.6:
            u = a / (life * 1.6)
            p = np.array([c[0] + 0.4 * a + math.sin(i * 2.1) * size * 0.4, c[1] + 0.2 * a, stage.ground(*c) + height * u + size * 0.3])
            stage.solids.sphere(p, size * (0.5 + 0.8 * u), (*stage.color(color), 0.9 * (1 - u * u)), squash=0.8, outline=size * 0.12)
