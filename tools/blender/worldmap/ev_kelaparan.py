import math

import numpy as np

import ev_fx
import ev_util
from ev_util import lerp, ramp, smooth


def setup(stage):
    ev, cv, hf = stage.ev, stage.canvas, stage.hf
    stage.farm = hf.sample(hf.farm, cv.X, cv.Y).astype(np.float32)
    stage.routes = []
    for r in ev["routes"]:
        pts = [stage.point(p) for p in r["path"]]
        stage.routes.append((r, pts, ev_util.path_length(pts)))


def draw(stage, t):
    ev = stage.ev
    ev_fx.veil(stage, ev["veil"])
    withered_fields(stage, t)
    supply_routes(stage, t)
    hungry_cities(stage, t)


def withered_fields(stage, t):
    ev, cv = stage.ev, stage.canvas
    k = smooth(ramp(t, *ev["famine_time"]))
    if k <= 0.01:
        return
    spread = np.zeros(cv.X.shape, np.float32)
    for city in ev["cities"]:
        c = stage.point(city["at"])
        local_k = smooth(ramp(t, city["start"], city["start"] + 2.2))
        if local_k <= 0.01:
            continue
        r = city["field_radius"] * (0.35 + 0.65 * local_k)
        sl = cv.box_window(c, r + 20.0)
        d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
        spread[sl] = np.maximum(spread[sl], np.clip((r - d) / 18.0 + 0.5, 0, 1) * local_k)
    field_mask = spread * np.clip(stage.farm * 2.4 + 0.18, 0, 1) * stage.land
    cv.flat(field_mask, stage.color("famine_soil"), 0.72 * k)
    cv.hatch(field_mask, stage.color("ink"), 0.45 * k, 4.4, 1.0, -35.0)


def supply_routes(stage, t):
    ev, cv = stage.ev, stage.canvas
    for r, pts, total in stage.routes:
        if r["kind"] == "cut":
            cut_u = smooth(ramp(t, r["cut_time"], r["cut_time"] + 0.55))
            if cut_u < 0.96:
                cv.inked(pts, r["width"], stage.color("trade"), stage.color("ink"), 0.9 * (1 - cut_u), outline=0.4)
                ev_fx.flow_dots(stage, pts, stage.color("paper"), t, r["speed"], r["spacing"], r["width"] * 0.44, 0.9 * (1 - cut_u))
            if cut_u > 0.04:
                cv.line(pts, r["width"] * 0.85, stage.color("warn"), 0.85 * cut_u, dash=(3.8, 3.2))
                cut_pt = ev_util.along(pts, total * r["cut_at"])
                ev_fx.cross(stage, cut_pt, r["cross"], stage.color("warn"), r["width"] * 0.9, cut_u)
                pu = ((t - r["cut_time"]) % 1.3) / 1.3
                cv.ring(cut_pt, r["cross"] * (0.8 + 1.4 * pu), r["width"] * 0.45, stage.color("warn"), 0.8 * (1 - pu) * cut_u)
        else:
            aid_u = smooth(ramp(t, r["start"], r["start"] + 0.75))
            if aid_u <= 0.02:
                continue
            upto = total * smooth(ramp(t, r["start"], r["arrive"]))
            cv.inked(pts, r["width"], stage.color("safe"), stage.color("ink"), 0.92 * aid_u, outline=0.45, upto=upto)
            if upto > 4.0:
                sub = ev_util.sub_path(pts, 0.0, upto)
                ev_fx.flow_dots(stage, sub, stage.color("paper"), t - r["start"], r["speed"], r["spacing"], r["width"] * 0.46, 0.95 * aid_u)
                for k in range(r["convoys"]):
                    s = ((t - r["start"]) * r["convoy_speed"] + k * (total / r["convoys"])) % max(upto, 1.0)
                    if s < upto - 3.0:
                        p = ev_util.along(pts, s)
                        q = ev_util.along(pts, min(total, s + 2.0))
                        ev_fx.token(stage, p, stage.color("safe"), size=ev["convoy_size"], height=ev["convoy_height"], yaw=math.atan2(q[1] - p[1], q[0] - p[0]), alpha=aid_u)


def hungry_cities(stage, t):
    ev, cv = stage.ev, stage.canvas
    for city in ev["cities"]:
        c = stage.point(city["at"])
        g = stage.ground(*c)
        sev = smooth(ramp(t, city["start"], city["peak"]))
        relief = smooth(ramp(t, city["relief"], city["relief"] + 1.0)) if "relief" in city else 0.0
        net_sev = sev * (1.0 - 0.35 * relief)
        if sev > 0.03:
            r = city["radius"] * (0.4 + 0.6 * sev)
            sl = cv.box_window(c, r * 1.35 + cv.px * 2)
            d = np.hypot(cv.X[sl] - c[0], cv.Y[sl] - c[1])
            cov = np.clip((r - d) / cv.px + 0.5, 0, 1).astype(np.float32) * stage.land[sl]
            cv.over(cov, stage.color("warn"), 0.24 * net_sev, sl)
            cv.hatch(cov, stage.color("warn"), 0.62 * net_sev, 4.2, 1.3, 45.0, sl=sl)
            cv.ring(c, r, 2.0, stage.color("warn"), 0.94 * net_sev)
            pu = ((t - city["start"]) % 1.2) / 1.2
            cv.ring(c, r * (0.42 + 0.95 * pu), 1.4, stage.color("paper"), 0.88 * (1 - pu) * net_sev)

        col = stage.color("warn") if net_sev > 0.45 else stage.color("fire") if net_sev > 0.15 else stage.color("gold")
        ev_fx.site_icon(stage, c, col, ev["icon"])
        if net_sev > 0.5:
            ev_fx.cross(stage, c, ev["icon"] * 0.85, stage.color("warn"), 1.5, net_sev)

        gx, gy = c[0] + ev["gauge_offset"][0], c[1] + ev["gauge_offset"][1]
        gz = stage.ground(gx, gy) + 0.35
        gsz = ev["gauge_size"]
        max_h = ev["gauge_height"]
        fill = max(0.14, 1.0 - 0.86 * net_sev)
        stage.solids.frustum((gx, gy, gz), gsz * 1.15, gsz * 1.15, max_h * 0.14, (*stage.color("ink"), 0.96), outline=gsz * 0.1)
        stage.solids.frustum((gx, gy, gz + max_h * 0.14), gsz * 0.85, gsz * 0.72, max_h * fill, (*col, 0.98), outline=gsz * 0.14)
        if net_sev > 0.35:
            bob = 1.6 * math.sin(t * 5.0 + city["start"])
            stage.solids.sphere(np.array([gx, gy, gz + max_h + 3.2 + bob]), gsz * 0.65 * net_sev, (*stage.color("warn"), 0.98), outline=gsz * 0.12)
        if relief > 0.15:
            ev_fx.site_icon(stage, c, stage.color("safe"), ev["icon"] * 0.55 * relief, relief)


def look(stage, t):
    ev = stage.ev
    k = smooth(ramp(t, *ev["famine_time"]))
    stage.wm.sun.data.energy = lerp(ev["sun_day"], ev["sun_famine"], k)
    stage.wm.sun.data.color = tuple(lerp(a, b, k) for a, b in zip(stage.color("sun_day"), stage.color("sun_famine")))
    bg = stage.wm.scene.world.node_tree.nodes["Background"]
    bg.inputs["Strength"].default_value = lerp(ev["world_day"], ev["world_famine"], k)
