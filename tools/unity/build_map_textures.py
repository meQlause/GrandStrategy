import json
import math
import shutil
import sys
from pathlib import Path

import numpy as np
import shapely
import shapely.affinity
from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, str(Path("tools/blender/worldmap").resolve()))
from world_proj import EqualEarth

TEX_W, TEX_H = 2048, 1024
SENSOR_W = 36.0

ISO_FIX = {
    "KOS": "YUG",
    "SRB": "YUG",
    "MNE": "YUG",
    "SSD": "SDN",
    "SOL": "SOM",
    "SDS": "SDN",
    "CYN": "CYP",
    "SAH": "MAR",
    "PSX": "ISR",
    "PSE": "ISR",
    "TLS": "IDN",
    "ATA": "",
}


def make_blender_camera(view_cfg, proj):
    cam = view_cfg["camera"]
    ren = view_cfg["render"]
    cx, cy = proj.xy(cam["lon"], cam["lat"])
    aspect = ren["width"] / ren["height"]
    focal = float(cam["focal"])
    tan_hx = (SENSOR_W * 0.5) / focal
    tan_hy = tan_hx / aspect
    dist = cam["width_km"] / (2.0 * tan_hx)
    tilt = math.radians(cam["tilt"])
    cos_t = math.cos(tilt)
    sin_t = math.sin(tilt)
    cam_pos = (cx, cy - sin_t * dist, cos_t * dist)

    def project(wx, wy, wz=0.0):
        dx = wx - cam_pos[0]
        dy = wy - cam_pos[1]
        dz = wz - cam_pos[2]
        rx = dx
        ry = cos_t * dy + sin_t * dz
        rz = -sin_t * dy + cos_t * dz
        depth = -rz
        if depth <= 1.0:
            return None
        u = 0.5 + (rx / (depth * tan_hx)) * 0.5
        v = 0.5 - (ry / (depth * tan_hy)) * 0.5
        return (u, v)

    def unproject_z0(u_grid, v_grid):
        ndc_x = (u_grid - 0.5) * 2.0 * tan_hx
        ndc_y = (0.5 - v_grid) * 2.0 * tan_hy
        dir_x = ndc_x
        dir_y = cos_t * ndc_y + sin_t
        dir_z = sin_t * ndc_y - cos_t
        t = -cam_pos[2] / dir_z
        wx = cam_pos[0] + dir_x * t
        wy = cam_pos[1] + dir_y * t
        return wx, wy

    return project, unproject_z0


LON_EDGE = 180.0 - 1e-6


def split_antimeridian(ring):
    if len(ring) < 3:
        return []
    lon = np.degrees(np.unwrap(np.radians([p[0] for p in ring])))
    poly = shapely.Polygon(np.column_stack([lon, [p[1] for p in ring]]))
    if not poly.is_valid:
        poly = shapely.make_valid(poly)
    pieces = []
    for shift in (-360.0, 0.0, 360.0):
        moved = shapely.affinity.translate(poly, xoff=shift) if shift else poly
        clipped = moved.intersection(shapely.box(-180.0, -90.0, 180.0, 90.0))
        for part in getattr(clipped, "geoms", [clipped]):
            if part.geom_type == "Polygon" and not part.is_empty:
                xy = shapely.get_coordinates(part.exterior)
                pieces.append([(min(x, LON_EDGE), y) for x, y in xy])
    return pieces


def build():
    out_dir = Path("unity/Assets/Resources/Map")
    out_dir.mkdir(parents=True, exist_ok=True)

    world_cfg = json.loads(Path("tools/blender/worldmap/world.json").read_text(encoding="utf-8"))
    view_cfg = world_cfg["views"]["world_z0"]
    proj = EqualEarth(view_cfg["lon0"])
    project_pt, unproject_z0 = make_blender_camera(view_cfg, proj)

    albedo = Image.open("art/worldmap_world/world_z0.png").convert("RGB")
    albedo.save(out_dir / "world_z0_albedo.png")

    npz = np.load("art/worldmap_world/work/world_z0_fields.npz")
    elev = np.asarray(npz["elev"], dtype=np.float32)
    x_arr = np.asarray(npz["x"], dtype=np.float32)
    y_arr = np.asarray(npz["y"], dtype=np.float32)
    if y_arr[0] > y_arr[-1]:
        y_arr = y_arr[::-1]
        elev = np.flipud(elev)

    us = (np.arange(TEX_W, dtype=np.float32) + 0.5) / TEX_W
    vs = (np.arange(TEX_H, dtype=np.float32) + 0.5) / TEX_H
    ug, vg = np.meshgrid(us, vs)
    wx, wy = unproject_z0(ug, vg)
    ix = np.interp(wx, x_arr, np.arange(len(x_arr), dtype=np.float32), left=-1, right=-1)
    iy = np.interp(wy, y_arr, np.arange(len(y_arr), dtype=np.float32), left=-1, right=-1)
    valid = (ix >= 0) & (iy >= 0)
    sampled = np.zeros((TEX_H, TEX_W), dtype=np.float32)
    xi = np.clip(np.round(ix[valid]).astype(np.int32), 0, len(x_arr) - 1)
    yi = np.clip(np.round(iy[valid]).astype(np.int32), 0, len(y_arr) - 1)
    sampled[valid] = elev[yi, xi]

    regions = json.loads(Path("sources/world2000/normalized/regions_2000.json").read_text(encoding="utf-8"))
    deps = regions.get("dependencies_map_to_sovereign", {})
    w2000 = json.loads(Path("sources/world2000/normalized/countries_2000.json").read_text(encoding="utf-8"))["countries"]
    iso_to_idx = {}
    idx_to_id = {}
    meta = {}
    for idx, c in enumerate(w2000, start=1):
        iso = c["iso3"].upper()
        iso_to_idx[iso] = idx
        idx_to_id[idx] = iso.lower()
        meta[iso] = {"index": idx, "id": iso.lower(), "name": c["name"], "uvX": 0.5, "uvY": 0.5}

    id_img = Image.new("RGB", (TEX_W, TEX_H), (0, 0, 0))
    draw = ImageDraw.Draw(id_img)
    geo = json.loads(Path("art/source/world/ne_50m_admin_0_countries.geojson").read_text(encoding="utf-8"))
    accum = {}
    for feat in geo["features"]:
        props = feat["properties"]
        code = (props.get("ISO_A3") or props.get("ADM0_A3") or "").upper()
        if code == "-99" or not code:
            code = (props.get("ADM0_A3") or "").upper()
        code = ISO_FIX.get(code, deps.get(code, code))
        idx = iso_to_idx.get(code)
        if not idx:
            continue
        geom = feat["geometry"]
        polys = [geom["coordinates"]] if geom["type"] == "Polygon" else geom["coordinates"]
        color = (idx & 255, (idx >> 8) & 255, 0)
        for poly in polys:
            if not poly or len(poly[0]) < 3:
                continue
            for ring in split_antimeridian(poly[0]):
                pts = []
                jump = False
                for lon, lat in ring:
                    px_km, py_km = proj.xy(lon, lat)
                    uv = project_pt(px_km, py_km, 0.0)
                    if uv is None:
                        jump = True
                        break
                    pt = (uv[0] * TEX_W, uv[1] * TEX_H)
                    if pts and abs(pt[0] - pts[-1][0]) > TEX_W * 0.4:
                        jump = True
                        break
                    pts.append(pt)
                if jump or len(pts) < 3:
                    continue
                draw.polygon(pts, fill=color)
                xs = [p[0] for p in pts]
                ys = [p[1] for p in pts]
                area = max(1.0, (max(xs) - min(xs)) * (max(ys) - min(ys)))
                cx = sum(xs) / len(xs) / TEX_W
                cy = 1.0 - (sum(ys) / len(ys) / TEX_H)
                prev = accum.get(code)
                if prev is None or area > prev[0]:
                    accum[code] = (area, cx, cy)

    id_img.save(out_dir / "world_z0_id.png")

    id_arr = np.asarray(id_img, dtype=np.uint8)
    land_bin = ((id_arr[:, :, 0] > 0) | (id_arr[:, :, 1] > 0)).astype(np.uint8) * 255
    land_img = Image.fromarray(land_bin, mode="L")
    land_smooth = np.asarray(land_img.filter(ImageFilter.GaussianBlur(radius=1.3)), dtype=np.float32)
    coast_wide = np.asarray(land_img.filter(ImageFilter.GaussianBlur(radius=4.8)), dtype=np.float32)
    water_mask = np.clip(1.0 - land_smooth / 255.0, 0.0, 1.0)
    shallow = np.clip((coast_wide / 255.0) * water_mask * 2.4, 0.0, 1.0)
    coast_rgb = np.zeros((TEX_H, TEX_W, 3), dtype=np.uint8)
    coast_rgb[:, :, 0] = np.clip(land_smooth, 0, 255).astype(np.uint8)
    coast_rgb[:, :, 1] = np.clip(shallow * 255.0, 0, 255).astype(np.uint8)
    depth = np.clip(-sampled, 0.0, 5500.0) / 5500.0
    depth_smooth = np.asarray(
        Image.fromarray((np.power(depth, 0.65) * 255.0).astype(np.uint8), mode="L").filter(
            ImageFilter.GaussianBlur(radius=3.0)
        ),
        dtype=np.float32,
    )
    coast_rgb[:, :, 2] = np.clip(depth_smooth, 0, 255).astype(np.uint8)
    Image.fromarray(coast_rgb, mode="RGB").save(out_dir / "world_z0_coast_mask.png")

    table = []
    for iso, info in sorted(meta.items(), key=lambda kv: kv[1]["index"]):
        if iso in accum:
            info["uvX"] = round(accum[iso][1], 4)
            info["uvY"] = round(accum[iso][2], 4)
        table.append(info)
    (out_dir / "world_id_table.json").write_text(json.dumps({"countries": table}, indent=2), encoding="utf-8")

    vec = json.loads(Path("art/worldmap_world/work/world_z0_vec.json").read_text(encoding="latin-1"))
    lights = Image.new("L", (TEX_W, TEX_H), 0)
    ldraw = ImageDraw.Draw(lights)
    id_px = id_img.load()
    cities_out = []
    for c in vec.get("cities", []):
        uv = project_pt(float(c["x"]), float(c["y"]), 0.0)
        if uv is None or not (0.0 <= uv[0] <= 1.0 and 0.0 <= uv[1] <= 1.0):
            continue
        px = min(TEX_W - 1, max(0, int(uv[0] * TEX_W)))
        py = min(TEX_H - 1, max(0, int(uv[1] * TEX_H)))
        r_px, g_px, _ = id_px[px, py]
        c_idx = r_px + (g_px << 8)
        cid = idx_to_id.get(c_idx, "")
        pop = float(c.get("pop", 1000000))
        tier = 3 if pop >= 8000000 else (2 if pop >= 3000000 else 1)
        rad = 5 if tier == 3 else (3 if tier == 2 else 2)
        val = 255 if tier == 3 else (210 if tier == 2 else 160)
        ldraw.ellipse((px - rad, py - rad, px + rad, py + rad), fill=val)
        cities_out.append(
            {
                "name": c.get("name", ""),
                "countryId": cid,
                "uvX": round(uv[0], 4),
                "uvY": round(1.0 - uv[1], 4),
                "tier": tier,
                "capital": bool(c.get("capital", False)),
            }
        )
    lights_glow = lights.filter(ImageFilter.GaussianBlur(radius=3.5))
    lights_final = Image.fromarray(
        np.clip(np.asarray(lights, dtype=np.int32) + np.asarray(lights_glow, dtype=np.int32), 0, 255).astype(np.uint8),
        mode="L",
    )
    lights_final.save(out_dir / "world_z0_night_lights.png")
    (out_dir / "world_cities.json").write_text(json.dumps({"cities": cities_out}, indent=2), encoding="utf-8")

    ui_dst = Path("unity/Assets/Resources/UI")
    ui_dst.mkdir(parents=True, exist_ok=True)
    for icon in Path("art/blender_lowpoly/ui").glob("*_64.png"):
        shutil.copy2(icon, ui_dst / icon.name)
    for unit in Path("art/blender_lowpoly/units").glob("*_128.png"):
        shutil.copy2(unit, ui_dst / unit.name)

    print(
        f"Built HD 2.5D map + {len(cities_out)} cities + night lights + UI/unit icons in {out_dir}."
    )


if __name__ == "__main__":
    build()
