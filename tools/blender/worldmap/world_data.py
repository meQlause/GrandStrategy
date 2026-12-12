import json
import os

import numpy as np
import shapely
from shapely.geometry import LineString, MultiLineString, shape
from shapely.ops import unary_union


def load_geo(cfg, key):
    path = os.path.join(cfg["data"]["dir"], cfg["data"][key])
    with open(path, encoding="utf-8") as handle:
        return json.load(handle)["features"]


def shapes(features):
    return [shape(f["geometry"]) for f in features if f.get("geometry")]


def apply_merges(cfg, items):
    by_name = {i["name"]: i for i in items}
    seams = []
    for rule in cfg["merges"]:
        parts = [by_name.pop(n) for n in [rule["into"]] + rule["from"]]
        union = unary_union([p["geom"] for p in parts]).buffer(0.002).buffer(-0.002)
        for a in parts[1:]:
            seams.append(shared_lines(parts[0]["geom"], a["geom"]))
        merged = {"name": rule["name"], "geom": union, "dependent": False, "source": [p["name"] for p in parts]}
        by_name[rule["name"]] = merged
    return list(by_name.values()), [s for s in seams if s is not None]


def shared_lines(a, b):
    line = a.boundary.intersection(b.buffer(0.02))
    return None if line.is_empty else line


def build_countries(cfg):
    items = [{"name": f["properties"]["NAME"], "geom": shape(f["geometry"]), "dependent": f["properties"]["NAME"] in cfg["dependent"], "source": [f["properties"]["NAME"]]}
             for f in load_geo(cfg, "countries")]
    items, seams = apply_merges(cfg, items)
    for item in items:
        item["name"] = cfg["renames"].get(item["name"], item["name"])
    return items, seams


def land_borders(countries):
    geoms = [c["geom"].buffer(0) for c in countries]
    tree = shapely.STRtree(geoms)
    out = []
    for i, a in enumerate(geoms):
        for j in tree.query(a.buffer(0.05)):
            if j > i:
                line = a.boundary.intersection(geoms[j].buffer(0.02))
                if not line.is_empty and line.length > 0.05:
                    out.append((line, countries[i]["dependent"] or countries[j]["dependent"]))
    return out


def lines_of(geom):
    if geom.is_empty:
        return []
    if isinstance(geom, LineString):
        return [geom]
    return [g for part in getattr(geom, "geoms", []) for g in lines_of(part)]


def province_lines(cfg, seams, tolerance):
    out = []
    for feat in [f for f in load_geo(cfg, "provinces") if f.get("geometry")]:
        out += lines_of(shape(feat["geometry"]).simplify(tolerance))
    for seam in seams:
        out += lines_of(seam.simplify(tolerance))
    return out


def project_line(proj, line, jump_km=6000.0):
    lon, lat = np.asarray(line.coords).T[:2]
    x, y = proj.xy(lon, lat)
    cuts = np.where(np.hypot(np.diff(x), np.diff(y)) > jump_km)[0] + 1
    return [np.column_stack([xs, ys]) for xs, ys in zip(np.split(x, cuts), np.split(y, cuts)) if len(xs) > 1]


def in_extent(pts, ext, margin=0.0):
    return bool(((pts[:, 0] > ext[0] - margin) & (pts[:, 0] < ext[1] + margin) & (pts[:, 1] > ext[2] - margin) & (pts[:, 1] < ext[3] + margin)).any())


def project_lines(proj, lines, ext, margin):
    return [p for line in lines for p in project_line(proj, line) if in_extent(p, ext, margin)]


def city_class(cfg, pop):
    for name, floor in cfg["city_classes"].items():
        if pop >= floor:
            return name
    return "small"


def cities_for(cfg, proj, ext, min_pop):
    out = []
    for f in load_geo(cfg, "places"):
        pop = f["properties"]["pop_max"] * cfg["pop_2000_factor"]
        lon, lat = f["geometry"]["coordinates"]
        x, y = proj.xy(lon, lat)
        if pop >= min_pop and ext[0] < x < ext[1] and ext[2] < y < ext[3]:
            out.append({"name": f["properties"]["nameascii"], "x": float(x), "y": float(y), "pop": float(pop), "cls": city_class(cfg, pop), "capital": bool(f["properties"]["adm0cap"])})
    return sorted(out, key=lambda c: -c["pop"])


def project_polygon(proj, poly):
    lon, lat = np.asarray(poly.exterior.coords).T[:2]
    x, y = proj.xy(lon, lat)
    return shapely.geometry.Polygon(np.column_stack([x, y]))


def seam_crossing(proj, poly):
    lon = np.asarray(poly.exterior.coords)[:, 0]
    return bool(np.abs(np.diff(proj.wrap(lon))).max() > 180.0)


def seam_anchor(cfg, proj, name):
    if name not in cfg["label_overrides"]:
        return 0.0, 0.0
    return tuple(float(v) for v in proj.xy(*cfg["label_overrides"][name]))


def label_anchor(cfg, proj, name, geom):
    biggest = max(getattr(geom, "geoms", [geom]), key=lambda g: g.area)
    poly = project_polygon(proj, biggest)
    if seam_crossing(proj, biggest):
        return None, *seam_anchor(cfg, proj, name)
    if not poly.is_valid:
        poly = poly.buffer(0)
    if name in cfg["label_overrides"]:
        cx, cy = (float(v) for v in proj.xy(*cfg["label_overrides"][name]))
    else:
        c = shapely.maximum_inscribed_circle(poly, 5.0)
        cx, cy = c.coords[0]
    return poly, cx, cy


def chord_km(poly, cx, cy):
    cut = poly.intersection(LineString([(cx - 12000, cy), (cx + 12000, cy)]))
    parts = [g for g in lines_of(cut) if g.distance(shapely.geometry.Point(cx, cy)) < 1.0]
    return max((g.length for g in parts), default=0.0)


def labels_for(cfg, proj, countries, view, ext):
    out = []
    for c in countries:
        poly, cx, cy = label_anchor(cfg, proj, c["name"], c["geom"])
        seam_label = poly is None and (cx, cy) != (0.0, 0.0)
        if (poly is None and not seam_label) or not (ext[0] < cx < ext[1] and ext[2] < cy < ext[3]):
            continue
        if poly is not None and poly.area < view["label_min_area_km2"]:
            continue
        text = cfg["label_names"].get(c["name"], c["name"]).upper()
        fit = view["label_max_km"] if seam_label else chord_km(poly, cx, cy) * 0.7 / (0.78 * len(text))
        size = min(view["label_max_km"], fit)
        if size >= view["label_size_km"] * 0.5:
            out.append({"text": text, "x": float(cx), "y": float(cy), "size": float(size), "dependent": c["dependent"]})
    return out
