import ev_fx
import ev_util
from ev_util import ramp, smooth


def lit(line, s, t):
    th = line.get("hit")
    if th is None or t < th:
        return True
    reach = line["speed"] * (t - th)
    d = s - line["s0"]
    return not (abs(d) <= reach if line.get("both") else 0 <= d <= reach)


def dark_front(line, t):
    th = line.get("hit")
    return None if th is None or t < th else line["speed"] * (t - th)


def paint_line(stage, line, t, night=False):
    cv, path = stage.canvas, [stage.point(p) for p in line["path"]]
    total = ev_util.path_length(path)
    front = dark_front(line, t)
    lo, hi = (line["s0"], line["s0"] + (front or 0.0))
    if front is not None and line.get("both"):
        lo = line["s0"] - front
    on, off = stage.color("lamp"), stage.color("dark")
    cv.inked(path, line["width"], off, stage.color("ink"), 0.55, outline=0.3)
    parts = [(0.0, lo), (hi, total)] if front is not None else [(0.0, total)]
    for a, b in parts:
        if b - a > 0.5:
            cv.inked(ev_util.sub_path(path, a, min(b, total)), line["width"], on, stage.color("ink"), 0.95, outline=0.3)
    return path, total


def paint_city(stage, c, powered, radius):
    cv = stage.canvas
    if powered:
        cv.disc(c, radius, stage.color("lamp"), 0.28)
        cv.ring(c, radius, 0.7, stage.color("ink"), 0.7)
    else:
        cv.disc(c, radius, stage.color("dark"), 0.5)
        ev_fx.cross(stage, c, radius * 0.55, stage.color("warn"), 1.1, 0.9)
