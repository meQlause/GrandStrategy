import ev_fx
import ev_ruin
from ev_util import lerp


def setup(stage):
    ev_ruin.prepare(stage)


def draw(stage, t):
    ev = stage.ev
    years = lerp(ev["years"][0], ev["years"][1], t / ev["duration"])
    ev_fx.veil(stage, ev["veil"])
    c = stage.point(ev["centre"])
    p = ev["params"]
    ev_ruin.regrowth(stage, c, years, p)
    ev_ruin.nuke(stage, c, years, p)
    ev_ruin.rebuild(stage, c, years, p)
