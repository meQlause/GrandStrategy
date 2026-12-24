import json
import math
import re
import urllib.request
from pathlib import Path

import numpy as np
import shapely
from shapely.geometry import shape

ROOT = Path(__file__).parent
CONFIG = ROOT / "borders"
RAW = ROOT.parent / "geo" / "naturalearth" / "raw"
OUT = ROOT / "normalized" / "borders_2000.json"
NE_URL = "https://raw.githubusercontent.com/nvkelso/natural-earth-vector/v5.1.2/geojson/{}.geojson"
UNITS = "ne_10m_admin_1_states_provinces"
SEAS = "ne_10m_geography_marine_polys"
KM_PER_DEGREE = 111.195
CHUNK = 40


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def read_layer(name):
    path = RAW / f"{name}.geojson"
    if not path.exists():
        path.parent.mkdir(parents=True, exist_ok=True)
        urllib.request.urlretrieve(NE_URL.format(name), path)
    return read_json(path)["features"]


def owner_of(props, rules, known):
    if props["adm1_code"] in rules["units"]:
        return rules["units"][props["adm1_code"]]
    if props["geonunit"] in rules["overseas"].get(props["adm0_a3"], ()) or props["name"] in rules["dropUnits"]:
        return None
    code = rules["owners"].get(props["adm0_a3"], props["adm0_a3"])
    return code if code in known else None


def distance(point, anchor):
    lat = math.radians((point[0] + anchor[0]) / 2.0)
    turn = abs(point[1] - anchor[1])
    turn = min(turn, 360.0 - turn)
    return math.hypot(point[0] - anchor[0], turn * math.cos(lat))


def slot_of(props, centre, owner, rules, parts):
    if owner not in parts:
        return 0
    forced = rules["forced"].get(owner, {})
    for key in (props["geonunit"], props["adm0_a3"]):
        if key in forced:
            return forced[key]
    reach = [min(distance(centre, anchor) for anchor in part[1:]) for part in parts[owner]]
    return reach.index(min(reach))


def load_units(rules, parts, known):
    units = []
    for feature in read_layer(UNITS):
        props = feature["properties"]
        area = shapely.make_valid(shape(feature["geometry"]))
        centre = area.representative_point()
        owner = owner_of(props, rules, known)
        slot = slot_of(props, (centre.y, centre.x), owner, rules, parts) if owner else 0
        province = f"{owner.lower()}_p{slot + 1}" if owner else None
        units.append({"code": props["adm1_code"], "land": props["adm0_a3"], "province": province, "area": area})
    return units


def outline(area):
    line = shapely.segmentize(area.boundary, 0.05)
    points, rows = shapely.get_coordinates(shapely.get_parts(line), return_index=True)
    keep = rows[1:] == rows[:-1]
    start, end = points[:-1][keep], points[1:][keep]
    middle = (start + end) / 2.0
    step = (end - start) * np.stack([np.cos(np.radians(middle[:, 1])), np.ones(len(middle))], axis=1)
    return middle, np.hypot(step[:, 0], step[:, 1]) * KM_PER_DEGREE


def edge_index(units):
    pieces, owners = [], []
    for index, unit in enumerate(units):
        for ring in shapely.get_parts(shapely.line_merge(unit["area"].boundary)):
            points = shapely.get_coordinates(ring)
            for start in range(0, len(points) - 1, CHUNK):
                pieces.append(shapely.linestrings(points[start : start + CHUNK + 1]))
                owners.append(index)
    return shapely.STRtree(pieces), np.array(owners)


def sea_index(rules):
    listed = {name for group in rules["zones"].values() for part in group for name in part["seas"]}
    known = listed | set(rules["noZone"])
    areas, names = [], []
    for feature in read_layer(SEAS):
        name = feature["properties"]["name_en"]
        if name in known:
            for part in shapely.get_parts(shapely.simplify(shape(feature["geometry"]).buffer(0), 0.01)):
                areas.append(part)
                names.append(name)
    missing = known - set(names)
    if missing:
        raise ValueError(f"unknown seas: {sorted(missing)}")
    return shapely.STRtree(areas), names


def zones_at(sea, point, rules):
    lon, lat = point
    found = []
    for zone, group in rules["zones"].items():
        for part in group:
            south, north, west, east = part.get("box", (-90, 90, -180, 180))
            if sea in part["seas"] and south <= lat <= north and west <= lon <= east:
                found.append(zone)
                break
    return found


def measure(units, rules):
    tree, owners = edge_index(units)
    seas, names = sea_index(rules)
    borders, coasts, stray = {}, {}, {}
    for index, unit in enumerate(units):
        if unit["province"] is None:
            continue
        middle, lengths = outline(unit["area"])
        dots = shapely.points(middle)
        rows, hits = tree.query(dots, predicate="dwithin", distance=rules["touchDegrees"])
        hits = owners[hits]
        inner = np.zeros(len(dots), dtype=bool)
        others = hits != index
        inner[rows[others]] = True
        for row, hit in sorted(set(zip(rows[others].tolist(), hits[others].tolist()))):
            other = units[hit]["province"] or units[hit]["land"]
            if other != unit["province"]:
                key = (unit["province"], other)
                borders[key] = borders.get(key, 0.0) + lengths[row]
        shore = np.flatnonzero(~inner)
        if len(shore):
            order, near = seas.query_nearest(dots[shore], max_distance=1.0, all_matches=False)
            for row, hit in zip(shore[order].tolist(), near.tolist()):
                coast = coasts.setdefault(unit["province"], {})
                sea = names[hit]
                found = zones_at(sea, middle[row], rules)
                for zone in found or [None]:
                    coast[zone] = coast.get(zone, 0.0) + lengths[row]
                if not found and sea not in rules["noZone"]:
                    key = (unit["province"], sea)
                    stray[key] = stray.get(key, 0.0) + lengths[row]
    for (province, sea), length in sorted(stray.items()):
        print(f"coast outside every zone: {province} {sea} {length:.0f} km")
    return borders, coasts


def link_kin(ids, links, centres):
    group = {name: name for name in ids}

    def root(name):
        while group[name] != name:
            name = group[name]
        return name

    for first, second in links:
        if first in group and second in group:
            group[root(first)] = root(second)
    added = []
    while len({root(name) for name in ids}) > 1:
        pairs = [(distance(centres[a], centres[b]), a, b) for a in ids for b in ids if a < b and root(a) != root(b)]
        _, first, second = min(pairs)
        group[root(first)] = root(second)
        added.append((first, second))
    return added


def natural(name):
    return [int(part) if part.isdigit() else part for part in re.split(r"(\d+)", name)]


def pick_zones(coast, rules):
    seas = {zone: length for zone, length in coast.items() if zone}
    order = sorted(seas, key=lambda zone: (-seas[zone], zone))
    floor = min(rules["minimumCoastKm"], rules["minimumCoastShare"] * sum(seas.values()))
    return [zone for zone in order if seas[zone] >= floor]


def build():
    rules = read_json(CONFIG / "rules_2000.json")
    parts = read_json(CONFIG / "provinces_2000.json")["provinces"]
    known = {row["iso3"] for row in read_json(ROOT / "normalized" / "countries_2000.json")["countries"]}
    units = load_units(rules, parts, known)
    borders, coasts = measure(units, rules)
    owned = {}
    for unit in units:
        if unit["province"]:
            owned.setdefault(unit["province"], []).append(unit)
    lone = {iso.lower() + "_p1" for iso in known} - set(owned)
    if lone:
        raise ValueError(f"no land found for {sorted(lone)}")
    provinces, centres = {}, {}
    for name in sorted(owned, key=natural):
        iso, slot = name.split("_p")
        area = shapely.union_all([unit["area"] for unit in owned[name]])
        biggest = max(shapely.get_parts(area), key=lambda part: part.area)
        centre = biggest.centroid if biggest.contains(biggest.centroid) else biggest.representative_point()
        centres[name] = (centre.y, centre.x)
        coast = coasts.get(name, {})
        record = {"name": parts[iso.upper()][int(slot) - 1][0]} if iso.upper() in parts else {}
        record["centre"] = [round(centre.y, 2), round(centre.x, 2)]
        record["seaZones"] = pick_zones(coast, rules)
        record["coastKm"] = {zone or "tanpa_zona": round(length) for zone, length in sorted(coast.items(), key=lambda item: -item[1]) if length >= 1.0}
        if iso.upper() in parts:
            record["units"] = sorted(unit["code"] for unit in owned[name])
        provinces[name] = record
    links = {}
    for first, second in borders:
        if first in owned and second in owned and first < second:
            both = [borders.get(pair, 0.0) for pair in ((first, second), (second, first))]
            if max(both) >= rules["minimumBorderKm"]:
                links[(first, second)] = sum(both) / 2.0
    land = [[*pair, round(links[pair], 1)] for pair in sorted(links, key=lambda pair: (natural(pair[0]), natural(pair[1])))]
    ferries = []
    for iso in parts:
        ids = [name for name in owned if name.startswith(iso.lower() + "_p")]
        ferries.extend(list(pair) for pair in link_kin(ids, links, centres))
    return rules, provinces, land, sorted(ferries)


def main():
    rules, provinces, land, ferries = build()
    head = {
        "as_of": rules["asOf"],
        "note": "Built by sources/world2000/build_borders.py from Natural Earth 1:10m admin-1 units, corrected to 1 January 2000 by borders/rules_2000.json. land = [province, province, km]; ferries keep the islands of one country connected.",
        "unclaimed": rules["unclaimed"],
        "zones": list(rules["zones"]),
    }
    lines = [f"  {json.dumps(key)}: {json.dumps(value, ensure_ascii=False)}," for key, value in head.items()]
    body = ",\n".join(f"    {json.dumps(name)}: {json.dumps(row, ensure_ascii=False)}" for name, row in provinces.items())
    edges = ",\n".join("    " + json.dumps(edge) for edge in land)
    ties = ",\n".join("    " + json.dumps(edge) for edge in ferries)
    text = "{\n" + "\n".join(lines) + f'\n  "provinces": {{\n{body}\n  }},\n  "land": [\n{edges}\n  ],\n  "ferries": [\n{ties}\n  ]\n}}\n'
    OUT.write_text(text, encoding="utf-8")
    print(f"{len(provinces)} provinces, {len(land)} land links, {len(ferries)} ferries -> {OUT}")


if __name__ == "__main__":
    main()
