import os

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage
from scipy.io import netcdf_file

import world_data as wd
from wm_field import fbm, smoothstep


def dem_path(cfg, name):
    f = cfg["data"]["dem_world"] if name == "world_z0" else f"etopo180_{name[len('region_'):]}_s2.nc"
    p = os.path.join(cfg["data"]["dir"], f)
    return p if os.path.exists(p) else os.path.join(cfg["data"]["dir"], cfg["data"]["dem_world"])


def load_dem(path):
    f = netcdf_file(path, mmap=False)
    lats, lons = f.variables["latitude"].data.copy(), f.variables["longitude"].data.copy()
    grid = f.variables["altitude"].data.astype(np.float32)
    f.close()
    return lats, lons, grid


def sample_dem(dem, lon, lat):
    lats, lons, grid = dem
    pad = 6
    if lons[-1] - lons[0] > 359:
        grid = np.concatenate([grid[:, -pad - 1:-1], grid, grid[:, 1:pad + 1]], axis=1)
        lons = np.concatenate([lons[-pad - 1:-1] - 360, lons, lons[1:pad + 1] + 360])
    fx = (np.clip(lon, lons[0], lons[-1]) - lons[0]) / (lons[1] - lons[0])
    fy = (np.clip(lat, lats[0], lats[-1]) - lats[0]) / (lats[1] - lats[0])
    return ndimage.map_coordinates(grid, [fy, fx], order=3, mode="nearest")


def view_extent(proj, view):
    if view.get("extent") == "full":
        hw, hh = proj.xy(proj.lon0 + 180 - 1e-9, 0)[0], proj.xy(0, 90)[1]
        return -float(hw), float(hw), -float(hh), float(hh)
    cx, cy = (float(v) for v in proj.xy(*view["center"]))
    sx, sy = view["span_km"]
    return cx - sx / 2, cx + sx / 2, cy - sy / 2, cy + sy / 2


def grid_axes(ext, cell):
    x = np.arange(ext[0], ext[1] + cell * 0.5, cell)
    y = np.arange(ext[2], ext[3] + cell * 0.5, cell)
    return x, y


def oval_distance(proj, X, Y):
    ymax = float(proj.xy(0, 90)[1])
    lat = proj.inverse(np.zeros_like(Y), np.clip(Y, -ymax, ymax))[1]
    hw = proj.half_width(lat)
    slope = np.gradient(hw, axis=0) / max(float(np.abs(np.diff(Y[:, 0])).mean()), 1e-6)
    dx = (hw - np.abs(X)) / np.sqrt(1 + slope ** 2)
    return np.minimum(dx, ymax - np.abs(Y)).astype(np.float32)


def raster(polys_xy, X, Y, ss=2):
    h, w = X.shape
    step = X[0, 1] - X[0, 0]
    img = Image.new("L", (w * ss, h * ss), 0)
    draw = ImageDraw.Draw(img)
    for pts in polys_xy:
        px = ((pts[:, 0] - X[0, 0]) / step * ss).tolist()
        py = ((pts[:, 1] - Y[0, 0]) / step * ss).tolist()
        draw.polygon(list(zip(px, py)), fill=255)
    small = img.resize((w, h), Image.BILINEAR)
    return np.asarray(small, np.float32) / 255.0


def polys_to_xy(proj, geoms, ext, margin):
    out = []
    for g in geoms:
        for part in getattr(g, "geoms", [g]):
            for ring in [part.exterior]:
                for pts in wd.project_line(proj, ring, 3000.0):
                    if wd.in_extent(pts, ext, margin) and len(pts) > 2:
                        out.append(pts)
    return out


def mask_from(proj, geoms, X, Y, ext, blur):
    m = raster(polys_to_xy(proj, geoms, ext, 500.0), X, Y)
    return ndimage.gaussian_filter(m, blur) if blur else m


def forest_mask(cfg, proj, X, Y, ext):
    pts = [np.column_stack(proj.xy(np.array([p[0] for p in ring]), np.array([p[1] for p in ring]))) for ring in cfg["forests"]]
    return raster(pts, X, Y)


def desert_geoms(cfg):
    feats = [f for f in wd.load_geo(cfg, "regions") if f["properties"]["FEATURECLA"] == "Desert" and f["properties"]["NAME"] not in cfg["desert_exclude"]]
    return wd.shapes(feats)


def ice_geoms(cfg):
    return wd.shapes(wd.load_geo(cfg, "glaciers")) + wd.shapes(wd.load_geo(cfg, "shelves"))


def city_density(cities, X, Y, view):
    total = np.zeros_like(X)
    x0, y0, step = X[0, 0], Y[0, 0], X[0, 1] - X[0, 0]
    for c in cities:
        r = view["city_radius_km"] * np.sqrt(c["pop"] / 1e6)
        i0, i1 = max(0, int((c["y"] - 3 * r - y0) / step)), min(X.shape[0], int((c["y"] + 3 * r - y0) / step) + 1)
        j0, j1 = max(0, int((c["x"] - 3 * r - x0) / step)), min(X.shape[1], int((c["x"] + 3 * r - x0) / step) + 1)
        d2 = (X[i0:i1, j0:j1] - c["x"]) ** 2 + (Y[i0:i1, j0:j1] - c["y"]) ** 2
        total[i0:i1, j0:j1] += np.exp(-1.8 * d2 / r ** 2)
    return np.clip(total * 1.15, 0, 1)


def coast_distance(land, step):
    inside = ndimage.distance_transform_edt(land) * step
    outside = ndimage.distance_transform_edt(~land) * step
    return np.where(land, -inside, outside)


def build(cfg, proj, view, name):
    ext = view_extent(proj, view)
    x, y = grid_axes(ext, view["cell_km"])
    X, Y = np.meshgrid(x, y)
    lon, lat = proj.inverse(X, Y)
    lat = np.nan_to_num(lat, nan=90.0)
    lon = proj.lon0 + np.clip(np.nan_to_num(proj.wrap(lon)), -180, 180)
    elev = sample_dem(load_dem(dem_path(cfg, name)), lon, lat).astype(np.float32)
    lake = mask_from(proj, wd.shapes(wd.load_geo(cfg, "lakes")), X, Y, ext, 0.8)
    elev = np.where((lake > 0.5) & (elev < 800), np.minimum(elev, -15.0), elev)
    land = elev > 0
    step = view["cell_km"]
    n1, n2 = fbm(X.shape, 90, 5), fbm(X.shape, 40, 9)
    desert = np.clip(mask_from(proj, desert_geoms(cfg), X, Y, ext, view["desert_blur_km"] / view["cell_km"]) * 1.4 * smoothstep(0.25, 0.6, n1 + 0.15), 0, 1)
    ice = np.clip(mask_from(proj, ice_geoms(cfg), X, Y, ext, 0.9) + smoothstep(cfg["ice_lat"] + 2, cfg["ice_lat"] - 3, lat) * (elev > 150), 0, 1) * land
    forest = ndimage.gaussian_filter(forest_mask(cfg, proj, X, Y, ext), view["forest_blur_km"] / view["cell_km"]) * smoothstep(0.32, 0.62, n2 + 0.2) * (1 - desert) * (1 - ice) * (1 - smoothstep(3000, 4200, elev)) * land
    cities = wd.cities_for(cfg, proj, ext, view["city_min_pop"])
    urban = city_density(cities, X, Y, view) * land * (1 - ice)
    gy, gx = np.gradient(elev, step)
    return {"x": x.astype(np.float32), "y": y.astype(np.float32), "elev": elev, "coast": coast_distance(land, step).astype(np.float32),
            "forest": (forest * (1 - desert * 0.9)).astype(np.float32), "farm": np.zeros_like(elev), "grad": np.maximum(np.hypot(gx, gy), 3.0).astype(np.float32),
            "urban": urban.astype(np.float32), "desert": (desert * land * (1 - ice)).astype(np.float32), "ice": ice.astype(np.float32),
            "oval": oval_distance(proj, X, Y)}, ext, cities
