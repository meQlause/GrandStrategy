import json

import numpy as np
import shapely
from shapely.geometry import box

from . import sources
from .config import REPO

FLAG_LOW = 0.7
FLAG_HIGH = 1.4
MIN_REF_KM2 = 60000.0


def unwrap_ring(ring):
    lon = np.unwrap(np.radians(ring[:, 0])) * 180.0 / np.pi
    return np.column_stack([lon, ring[:, 1]])


def split_polygon(exterior, holes):
    poly = shapely.Polygon(unwrap_ring(exterior), [unwrap_ring(h) for h in holes])
    if not poly.is_valid:
        poly = shapely.make_valid(poly)
    pieces = []
    for shift in (-360.0, 0.0, 360.0):
        moved = shapely.affinity.translate(poly, xoff=shift) if shift else poly
        clip = moved.intersection(box(-180.0, -90.0, 180.0, 90.0))
        if not clip.is_empty:
            pieces.append(clip)
    return pieces


def piece_area_km2(camera, piece):
    total = 0.0
    for part in getattr(piece, "geoms", [piece]):
        if part.geom_type != "Polygon":
            continue
        ring = shapely.get_coordinates(part.exterior)
        x, y = camera.proj.xy(np.minimum(ring[:, 0], 180.0 - 1e-6), ring[:, 1])
        area = shapely.Polygon(np.column_stack([x, y])).area
        for hole in part.interiors:
            hr = shapely.get_coordinates(hole)
            hx, hy = camera.proj.xy(np.minimum(hr[:, 0], 180.0 - 1e-6), hr[:, 1])
            area -= shapely.Polygon(np.column_stack([hx, hy])).area
        total += area
    return total


def reference_areas(camera):
    deps, iso_to_idx = sources.load_country_index()
    geo = json.loads((REPO / "art/source/world/ne_50m_admin_0_countries.geojson").read_text(encoding="utf-8"))
    from .config import ISO_FIX

    areas = {}
    for feat in geo["features"]:
        props = feat["properties"]
        code = (props.get("ISO_A3") or props.get("ADM0_A3") or "").upper()
        if code == "-99" or not code:
            code = (props.get("ADM0_A3") or "").upper()
        idx = iso_to_idx.get(ISO_FIX.get(code, deps.get(code, code)))
        if not idx:
            continue
        geom = feat["geometry"]
        polys = [geom["coordinates"]] if geom["type"] == "Polygon" else geom["coordinates"]
        for poly in polys:
            ext = np.asarray(poly[0], dtype=np.float64)
            holes = [np.asarray(h, dtype=np.float64) for h in poly[1:]]
            for piece in split_polygon(ext, holes):
                areas[idx] = areas.get(idx, 0.0) + piece_area_km2(camera, piece)
    return areas


def pixel_areas(camera, ids, width, height):
    u = (np.arange(width) + 0.5) / width
    v = (np.arange(height) + 0.5) / height
    uu, vv = np.meshgrid(u, v)
    wx, wy = camera.unproject(uu, vv)
    cell = np.abs(np.gradient(wx, axis=1) * np.gradient(wy, axis=0))
    return np.bincount(ids.ravel(), weights=cell.ravel(), minlength=ids.max() + 1)


def sanity_table(camera, ids, width, height):
    ref = reference_areas(camera)
    px = pixel_areas(camera, ids, width, height)
    names = {i: c["iso3"] for i, c in enumerate(
        json.loads((REPO / "sources/world2000/normalized/countries_2000.json").read_text(encoding="utf-8"))["countries"], start=1)}
    rows = []
    for idx, area in ref.items():
        got = float(px[idx]) if idx < len(px) else 0.0
        ratio = got / area if area > 0 else 0.0
        rows.append({"iso3": names[idx], "ref_km2": round(area), "pixel_km2": round(got), "ratio": round(ratio, 3),
                     "flag": area >= MIN_REF_KM2 and not FLAG_LOW <= ratio <= FLAG_HIGH})
    return sorted(rows, key=lambda r: -r["ref_km2"])
