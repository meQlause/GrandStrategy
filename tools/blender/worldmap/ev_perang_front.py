import ev_fx
import ev_util
from ev_front import Territory
from ev_util import ramp, smooth


def setup(stage):
    stage.territory = Territory(stage, stage.ev["territory"])


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    stage.territory.paint(t)
    draw_supply(stage, t, ev["supply"])
    for arrow in ev["arrows"]:
        draw_arrow(stage, t, arrow)
    for c in ev["contacts"]:
        ev_fx.puffs(stage, stage.point(c), t, ev["puff_period"], ev["puff_life"], ev["puff_size"])


def draw_arrow(stage, t, a):
    start, end = stage.point(a["from"]), stage.point(a["to"])
    path = ev_util.bulge(start, end, a["bend"])
    k = smooth(ramp(t, a["start"], a["end"])) * (1 - smooth(ramp(t, *a["retreat"])))
    stage.canvas.arrow(path, k, a["width"], stage.color("side_a"), stage.color("ink"), 0.95)


def draw_supply(stage, t, cfg):
    path = [stage.point(p) for p in cfg["path"]]
    total = ev_util.path_length(path)
    cut = total * cfg["cut_at"]
    f = ramp(t, *cfg["fade"])
    cv, ink = stage.canvas, stage.color("ink")
    flow = -t * cfg["speed"]
    cv.line(path, cfg["width"] + 1.0, ink, 0.35 * (1 - 0.7 * f), upto=cut)
    cv.line(path, cfg["width"], stage.color("side_a"), 0.95, dash=cfg["dash"], upto=cut, offset=flow)
    far = ev_util.along(path, cut)
    rest = path_from(path, cut)
    if f > 0:
        cv.line(rest, cfg["width"], stage.color("warn"), 0.95 * (1 - 0.75 * f), dash=(cfg["dash"][0] * 0.7, cfg["dash"][1] * 2.2))
        ev_fx.cross(stage, far, cfg["cross"], stage.color("warn"), cfg["width"] * 1.4, smooth(ramp(t, cfg["fade"][0], cfg["fade"][0] + 0.3)))
        cv.ring(far, cfg["cross"] * (1 + 3 * (f % 1)), cfg["width"] * 0.6, stage.color("warn"), 0.8 * (1 - f))
    else:
        cv.line(rest, cfg["width"], stage.color("side_a"), 0.95, dash=cfg["dash"], offset=flow)


def path_from(path, distance):
    out = [ev_util.along(path, distance)]
    for a, b in zip(path, path[1:]):
        step = ev_util.path_length([a, b])
        if distance < step:
            out.append(b)
        distance -= step
    return out
