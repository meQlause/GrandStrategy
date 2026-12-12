import math


def level(state, key):
    return state["infrastructure"].get(key, 0)


def city_scales(cfg, state):
    low, high = cfg["rules"]["radius_scale"]
    return {c["name"]: min(high, max(low, math.sqrt(state["cities"].get(c["name"], c["base_pop"]) / c["base_pop"]))) for c in cfg["cities"]}


def corridors(cfg, state):
    rule = cfg["rules"]["corridor"]
    base = {c["name"]: c["base_pop"] for c in cfg["cities"]}
    out = []
    if level(state, "jalan") < rule["min_road_level"]:
        return out
    for a, b in rule["pairs"]:
        smaller = min(state["cities"].get(a, base[a]), state["cities"].get(b, base[b]))
        if smaller >= rule["min_population"]:
            fill = min(1.0, smaller / rule["full_population"])
            out.append({"a": a, "b": b, "width": rule["width"] * math.sqrt(fill), "strength": fill})
    return out


def tech_effects(cfg, state):
    kinds, core = {0, 1}, 1.0
    for tech in state["tech"]:
        effect = cfg["rules"]["tech_effects"].get(tech)
        if effect:
            kinds |= set(effect["kinds"])
            core = max(core, effect["core_height"])
    return kinds, core


def networks(cfg, state):
    techs = set(state["tech"])
    return [n for n in cfg["networks"] if (n.get("needs_tech") is None or n["needs_tech"] in techs) and (n.get("infra") is None or level(state, n["infra"]) >= n["min_level"])]


def harbours(cfg, state):
    lv = level(state, "pelabuhan")
    piers = cfg["rules"]["harbour_piers"][str(lv)]
    return [dict(h, piers=piers) for h in cfg["rules"]["harbours"] if lv >= h["min_level"]]


def dyke(cfg, state):
    rule = cfg["rules"]["dyke"]
    return rule if rule["needs_tech"] in state["tech"] else None


def landmarks(cfg, state):
    techs = set(state["tech"])
    return {m["name"] for m in cfg["landmarks"] if m["name"] in state["landmarks"] and (m["needs_tech"] is None or m["needs_tech"] in techs)}


def resolve(cfg, name):
    state = cfg["states"][name]
    kinds, core = tech_effects(cfg, state)
    return {"scales": city_scales(cfg, state), "corridors": corridors(cfg, state), "kinds": kinds, "core_height": core, "networks": networks(cfg, state),
            "harbours": harbours(cfg, state), "dyke": dyke(cfg, state), "landmarks": landmarks(cfg, state),
            "upland_cover": state["forest_cover"]["upland"], "lowland_loss": state["forest_cover"]["lowland_loss"]}
