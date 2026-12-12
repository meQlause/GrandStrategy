from mathutils import Vector

from cc_scene import UNIT
from war_core import rnd
from war_weapons import burst_at, flash, missile, puff, shell, splash

GUN = {"apex": 0.14, "width": 1.0, "history": 0.2, "colour": "#FFD27A"}
CIWS = {"apex": 0.0, "width": 0.55, "history": 0.07, "colour": "#FFF0B0"}


def alive(ship, t):
    return ship.loss is None or t < ship.loss["t"]


def pick_target(ships, keys, k, t):
    for step in range(len(keys)):
        ship = ships[keys[(k + step) % len(keys)]]
        if alive(ship, t + 0.5):
            return ship
    return None


def gunnery(mats, cfg, ships):
    fleets = {f["id"]: f for f in cfg["fleets"]}
    for fleet_id, spec in cfg["gunnery"].items():
        fleet = fleets[fleet_id]
        shooters = [ships[f"{fleet_id}/{s['id']}"] for s in fleet["ships"] if s["kind"] == "destroyer"]
        period = spec["period"] * 40.0 / fleet["strength"]
        k = 0
        while spec["start"] + k * period < cfg["seconds"]:
            t = spec["start"] + k * period
            shooter = shooters[k % len(shooters)]
            target = pick_target(ships, spec["targets"], k, t)
            if alive(shooter, t) and target is not None:
                fire_gun(mats, t, shooter, target, k + len(fleet_id) * 31)
                fire_gun(mats, t + 0.16, shooter, target, k + len(fleet_id) * 31 + 500)
            k += 1


def fire_gun(mats, t, shooter, target, seed):
    muzzle = shooter.local(t, 5.0, 0.0, 1.2)
    flight = 0.7 + (target.pos(t) - shooter.pos(t)).length / UNIT / 220.0
    miss = burst_at(seed, 3, 5.5)
    miss += miss.normalized() * 1.5 * UNIT if miss.length > 0 else Vector((0, 0, 0))
    impact = target.pos(t + flight, 0.0) + miss
    flash(mats, t, muzzle, 6.5, life=0.18)
    puff(mats, t + 0.02, muzzle, 2.4, life=1.1, burst=1)
    shell(mats, t, flight, muzzle, impact, GUN)
    splash(mats, t + flight, impact, 4.8 + rnd(seed, 1) * 2.0)


def missiles(mats, cfg, ships):
    for index, spec in enumerate(cfg["missiles"]):
        shooter, target = ships[spec["from"]], ships[spec["to"]]
        arrive = spec["t"] + spec["flight"]
        start = shooter.local(spec["t"], -1.5, 0.0, 1.6)
        if spec["result"] == "miss":
            end = target.pos(arrive, 0.0) + burst_at(index + 5, 1, 4.0) + Vector((0, 6.0 * UNIT, 0))
            missile(mats, spec, start, end)
            splash(mats, arrive, end, 7.0)
        elif spec["result"] == "hit":
            missile(mats, spec, start, target.pos(arrive, 1.0))
        else:
            intercept(mats, {**spec, "stop": 0.78}, start, target, index)


def intercept(mats, spec, start, target, index):
    end_t, point = missile(mats, spec, start, target.pos(spec["t"] + spec["flight"], 1.0))
    gun = target.local(end_t, 1.0, 0.0, 2.0)
    for i in range(7):
        t0 = end_t - 0.5 + i * 0.065
        aim = point + burst_at(index * 13 + 3, i, 1.2 + (6 - i) * 0.5)
        shell(mats, t0, 0.12, gun, aim, CIWS)
    flash(mats, end_t, point, 6.0, ("#FFFFFF", "#FFC060"), 0.25)
    puff(mats, end_t + 0.05, point, 3.0, ("#4A4A4E", "#9A9A9E"), 1.6, 3)


def air_defence(mats, cfg, ships, jets):
    for index, spec in enumerate(cfg["air_defence"]):
        ship, jet = ships[spec["from"]], jets[spec["at"]]
        w0, w1 = spec["window"]
        count = int((w1 - w0) / 0.07)
        for i in range(count):
            t0 = w0 + i * 0.07
            gun = ship.local(t0, 1.0, 0.0, 2.0)
            aim = jet.pos(t0 + 0.2) + burst_at(index * 7 + 11, i, 3.0)
            shell(mats, t0, 0.2, gun, aim, CIWS)
            if i % 4 == 0:
                flash(mats, t0 + 0.2, aim, 2.6, ("#FFFFFF", "#FFB040"), 0.12)
                puff(mats, t0 + 0.22, aim, 1.6, ("#3A3A3E", "#8A8A8E"), 1.2, 1)


def build(mats, cfg, ships, jets):
    gunnery(mats, cfg, ships)
    missiles(mats, cfg, ships)
    air_defence(mats, cfg, ships, jets)
