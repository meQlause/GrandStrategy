from war_mesh import assemble, box, disc, link, prism

GREY_DECK, STEEL, WHITE, DARK = "#46505C", "#C5CDD6", "#EEF2F6", "#232B34"


def carrier(name, team):
    hull = [(-9, -1.7), (5.5, -1.9), (9, 0), (5.5, 1.9), (-9, 1.7)]
    deck = [(-9.2, -2.4), (6.5, -2.5), (8.6, -0.9), (8.6, 1.0), (-9.2, 2.6)]
    parts = [prism(hull, -0.6, 0.9, team["colour"], team["colour"]), prism(deck, 0.9, 1.25, "#2B333D", GREY_DECK)]
    parts += [box(-0.8, y, (15.0, 0.45, 0.04), 1.25, team["colour"]) for y in (-2.1, 2.25)]
    parts += [box(x, 0.2, (1.1, 0.14, 0.03), 1.25, WHITE) for x in range(-7, 7, 2)]
    parts += [box(0.5, -2.05, (3.2, 0.9, 2.0), 1.25, (STEEL, WHITE)), box(0.5, -2.05, (3.3, 0.95, 0.3), 3.25, team["colour"])]
    parts += [box(x, 1.1, (1.2, 1.1, 0.25), 1.25, ("#8F9AA6", "#B8C2CC")) for x in (-6.5, -4.8)]
    return assemble(name, parts)


def destroyer(name, team):
    hull = [(-5.5, -1.15), (2.8, -1.3), (5.6, 0), (2.8, 1.3), (-5.5, 1.15)]
    deck = [(-5.2, -0.8), (2.6, -0.9), (4.9, 0), (2.6, 0.9), (-5.2, 0.8)]
    parts = [prism(hull, -0.5, 0.7, team["colour"], team["colour"]), prism(deck, 0.7, 0.8, "#AEB8C2", "#D5DCE3")]
    parts += [box(-0.8, 0, (3.2, 1.3, 1.0), 0.8, (STEEL, WHITE)), box(1.0, 0, (1.0, 1.1, 1.6), 0.8, (STEEL, WHITE))]
    parts += [box(0.2, 0, (0.25, 0.25, 2.6), 0.8, DARK), box(-1.6, 0, (0.8, 0.7, 1.7), 0.8, ("#2E3640", "#3A434D"))]
    parts += [box(3.4, 0, (1.0, 0.9, 0.45), 0.8, ("#AEB8C2", "#C8D0D8")), box(4.3, 0, (1.4, 0.2, 0.2), 1.0, DARK)]
    parts += [box(-4.2, 0, (1.6, 1.4, 0.05), 0.8, team["colour"])]
    return assemble(name, parts)


def submarine(name, team):
    hull = [(-4.5, -0.5), (-3.5, -0.8), (3.5, -0.8), (4.5, 0), (3.5, 0.8), (-3.5, 0.8), (-4.5, 0.5)]
    parts = [prism(hull, -0.4, 0.25, "#1F2A35", "#2F3E4D"), box(1.0, 0, (1.5, 0.55, 1.1), 0.25, ("#1F2A35", team["colour"]))]
    parts += [box(-4.2, 0, (0.6, 1.8, 0.1), 0.05, "#1F2A35")]
    return assemble(name, parts)


def jet(name, team):
    body = [(-2.4, -0.3), (1.4, -0.32), (2.6, 0), (1.4, 0.32), (-2.4, 0.3)]
    wing = [(-1.4, -2.3), (0.9, -0.3), (0.9, 0.3), (-1.4, 2.3), (-2.0, 2.3), (-2.0, -2.3)]
    tail = [(-2.4, -1.0), (-1.8, -0.2), (-1.8, 0.2), (-2.4, 1.0)]
    parts = [prism(body, 0.0, 0.45, "#B9C3CD", WHITE), prism(wing, 0.12, 0.26, team["dark"], team["colour"])]
    parts += [prism(tail, 0.12, 0.24, team["dark"], team["colour"]), box(-2.0, 0, (0.8, 0.12, 0.9), 0.45, team["dark"])]
    parts += [box(1.0, 0, (0.8, 0.3, 0.15), 0.45, "#2A6FB0")]
    return assemble(name, parts, outline_px=0.28)


def token_base(team):
    return [disc(3.0, 0.0, 0.12, WHITE, 24), disc(2.6, 0.12, 0.17, team["colour"], 24)]


def tank(name, team):
    parts = token_base(team)
    parts += [box(0, y, (4.0, 0.8, 0.7), 0.17, DARK) for y in (-1.0, 1.0)]
    parts += [box(0, 0, (3.6, 1.6, 0.8), 0.25, (team["dark"], team["colour"]))]
    parts += [box(-0.2, 0, (1.8, 1.3, 0.6), 1.05, (team["dark"], team["light"])), box(1.7, 0, (2.4, 0.24, 0.24), 1.3, DARK)]
    return assemble(name, parts, outline_px=0.25)


def artillery(name, team):
    parts = token_base(team) + [box(-0.4, 0, (3.0, 2.0, 0.8), 0.17, (team["dark"], team["colour"]))]
    obj = assemble(name, parts, outline_px=0.25)
    barrel = assemble(name + "_gun", [box(1.6, 0, (4.0, 0.34, 0.34), -0.17, DARK)], outline_px=0.2)
    link_child(barrel, obj, (0.0, 0.0, 0.011), (0.0, -0.55, 0.0))
    return obj


def infantry(name, team):
    parts = token_base(team)
    for x, y in ((-1.0, -0.8), (0.2, -1.0), (1.2, -0.2), (-0.6, 0.6), (0.6, 1.0)):
        parts += [box(x, y, (0.5, 0.5, 1.0), 0.17, (team["dark"], team["light"])), box(x, y, (0.45, 0.45, 0.2), 1.17, WHITE)]
    return assemble(name, parts, outline_px=0.22)


def link_child(child, parent, offset, rotation):
    bpy_scene_collection = child.users_collection
    if not bpy_scene_collection:
        link(child)
    child.parent = parent
    child.location = offset
    child.rotation_euler = rotation


BUILDERS = {"carrier": carrier, "destroyer": destroyer, "submarine": submarine, "jet": jet, "tank": tank,
            "artillery": artillery, "infantry": infantry}
SCALE = {"carrier": 1.2, "destroyer": 1.2, "submarine": 1.2, "jet": 1.25, "tank": 1.55, "artillery": 1.55,
         "infantry": 1.55}


def make(kind, name, team):
    obj = BUILDERS[kind](name, team)
    obj.scale = (SCALE[kind],) * 3
    return obj
