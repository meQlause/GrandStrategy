import ev_fx
import ev_ruin


def setup(stage):
    ev_ruin.prepare(stage)


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    c = stage.point(ev["centre"])
    ev_ruin.KINDS[ev["kind"]](stage, c, ev["years"], ev["params"])
    if stage.lights:
        stage.lights.paint(stage, stage.lights.city_power(stage, ev["energy"]) * ev_ruin.lights_mask(stage, c, ev))
