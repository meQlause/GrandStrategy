import war_far as far
from war_core import STATE

SHARE = {"carrier": 0.45, "destroyer": 0.2, "submarine": 0.15}


def fleet_items(cfg, ships, t):
    out = {}
    for fleet in cfg["fleets"]:
        total = sum(SHARE[s["kind"]] for s in fleet["ships"])
        for spec in fleet["ships"]:
            ship = ships[f"{fleet['id']}/{spec['id']}"]
            lost = ship.loss is not None and t >= ship.loss["t"]
            value = round(fleet["strength"] * SHARE[spec["kind"]] / total)
            out.setdefault(fleet["owner"], []).append({"at": ship.map_pos(t), "strength": 0 if lost else value,
                                                       "lost": value if lost else 0})
    return out


def army_items(cfg, army_units, t):
    out = {}
    for army, kind, track, _heading in army_units.values():
        share = army["strength"] / len(army["units"])
        out.setdefault(army["owner"], []).append({"at": track(t), "strength": round(share), "lost": 0})
    return out


def place(cfg, groups, kind):
    for owner, items in groups.items():
        team = cfg["countries"][owner]
        for group in far.cluster(items, cfg["far"]["merge_px"]):
            obj, at = far.token(team, group, kind, 16.0 if kind == "fleet" else 12.0)
            lost = sum(i["lost"] for i in group)
            if lost:
                far.label(f"-{lost}", 5.0, obj, (0.0, -9.5, 0.3))
            yield owner, at


def build(cfg, ships, army_units, jets):
    t = cfg["far_camera"]["time"]
    fleets = list(place(cfg, fleet_items(cfg, ships, t), "fleet"))
    armies = list(place(cfg, army_items(cfg, army_units, t), "army"))
    if len(fleets) >= 2:
        mid = (fleets[0][1] + fleets[1][1]) / 2
        far.crossed((mid.x, mid.y + 6))
    for owner, at in armies:
        if any(a["order"] == "advance" and a["owner"] == owner for a in cfg["armies"]):
            far.arrow((at.x - 14, at.y + 16), (at.x - 34, at.y + 16), cfg["countries"][owner]["colour"])
    for city in cfg["cities"]:
        far.marker((city["at"][0], city["at"][1] - 4), "#FF7A1E", "!")
    return STATE
