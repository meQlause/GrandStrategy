import ev_fx


def draw(stage, t):
    ev_fx.veil(stage, stage.ev["veil"])
    stage.lights.paint(stage, stage.lights.city_power(stage, stage.ev["energy"]))
