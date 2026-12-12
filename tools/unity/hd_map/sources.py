import json
import pickle
from pathlib import Path

import numpy as np
import pyogrio.raw
import shapely
import tifffile
from PIL import Image
from shapely import get_coordinates

from .config import GEO, RAW_BLUEMARBLE, REPO, ISO_FIX


class GeoRaster:
    def __init__(self, data, lon_left, lat_top, dlon, dlat):
        self.data = data
        self.lon_left = lon_left
        self.lat_top = lat_top
        self.dlon = dlon
        self.dlat = dlat
        self.rows, self.cols = data.shape[:2]
        self.cell_km = dlat * 111.32

    def pixel_coords(self, lon, lat):
        x = (lon - self.lon_left) / self.dlon - 0.5
        y = (self.lat_top - lat) / self.dlat - 0.5
        return x, y


def work_dir(out):
    path = Path(out) / "work"
    path.mkdir(parents=True, exist_ok=True)
    return path


def prep_etopo(work):
    target = work / "etopo.npy"
    if not target.exists():
        arr = tifffile.imread(GEO / "etopo2022/raw/ETOPO_2022_v1_60s_N90W180_surface.tif")
        np.save(target, arr.astype(np.float32))


def prep_hybmap(work):
    target = work / "hybmap.npy"
    if not target.exists():
        arr = tifffile.imread(GEO / "hybmap/raw/HYBMAP_IGBP_2000_LC.tif")
        np.save(target, arr.astype(np.int8))


def prep_bluemarble(work):
    target = work / "bluemarble.npy"
    if not target.exists():
        Image.MAX_IMAGE_PIXELS = None
        np.save(target, np.asarray(Image.open(RAW_BLUEMARBLE).convert("RGB")))


def decode_tiff_to_memmap(path, target, convert):
    tf = tifffile.TiffFile(path)
    page = tf.pages[0]
    rows, cols = page.shape
    out = np.lib.format.open_memmap(target, mode="w+", dtype=np.uint8, shape=(rows, cols))
    handle = tf.filehandle
    for index, (offset, count) in enumerate(zip(page.dataoffsets, page.databytecounts)):
        handle.seek(offset)
        seg, idx, _ = page.decode(handle.read(count), index)
        y0, x0 = idx[2], idx[3]
        tile = seg[0, :, :, 0]
        h = min(tile.shape[0], rows - y0)
        w = min(tile.shape[1], cols - x0)
        out[y0 : y0 + h, x0 : x0 + w] = convert(tile[:h, :w], y0, h)
    out.flush()


def built_converter(lat_top, dlat):
    def convert(tile, y0, h):
        lat = lat_top - (y0 + np.arange(h) + 0.5) * dlat
        area = (111320.0 * dlat) ** 2 * np.cos(np.radians(lat))[:, None]
        return np.clip(tile.astype(np.float32) / area * 255.0, 0, 255).astype(np.uint8)

    return convert


def smod_converter(tile, y0, h):
    return np.where(tile < 0, 0, tile).astype(np.uint8)


def prep_ghsl(work):
    built = work / "built.npy"
    if not built.exists():
        path = GEO / "ghsl/built_s/GHS_BUILT_S_E2000_GLOBE_R2023A_4326_30ss_V1_0.tif"
        decode_tiff_to_memmap(path, built, built_converter(89.0995831776456, 0.0083333333))
    smod = work / "smod.npy"
    if not smod.exists():
        path = GEO / "ghsl/smod/GHS_SMOD_E2000_GLOBE_R2023A_4326_30ss_V2_0.tif"
        decode_tiff_to_memmap(path, smod, smod_converter)


def load_rasters(work):
    return {
        "etopo": GeoRaster(np.load(work / "etopo.npy", mmap_mode="r"), -180.0, 90.0, 1 / 60, 1 / 60),
        "hybmap": GeoRaster(np.load(work / "hybmap.npy", mmap_mode="r"), -180.0, 90.0, 1 / 120, 1 / 120),
        "built": GeoRaster(np.load(work / "built.npy", mmap_mode="r"), -180.00124926466006, 89.0995831776456, 1 / 120, 1 / 120),
        "smod": GeoRaster(np.load(work / "smod.npy", mmap_mode="r"), -180.00791593130032, 89.0995831776456, 1 / 120, 1 / 120),
        "bluemarble": GeoRaster(np.load(work / "bluemarble.npy", mmap_mode="r"), -180.0, 90.0, 1 / 60, 1 / 60),
    }


def read_polygons(path):
    wkb = pyogrio.raw.read(path)[2]
    return [g for g in shapely.from_wkb(wkb) if g is not None]


def polygon_rings(geom):
    parts = getattr(geom, "geoms", [geom])
    for poly in parts:
        if poly.is_empty:
            continue
        yield get_coordinates(poly.exterior), [get_coordinates(r) for r in poly.interiors]


def read_lines(path, max_scalerank):
    _, _, wkb, fields = pyogrio.raw.read(path, columns=["scalerank"])
    geoms = shapely.from_wkb(wkb)
    ranks = fields[0]
    lines = []
    for geom, rank in zip(geoms, ranks):
        if geom is None or rank is None or rank > max_scalerank:
            continue
        for part in getattr(geom, "geoms", [geom]):
            lines.append((int(rank), get_coordinates(part)))
    return lines


def load_country_polygons(deps, iso_to_idx):
    geo = json.loads((REPO / "art/source/world/ne_50m_admin_0_countries.geojson").read_text(encoding="utf-8"))
    result = []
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
        for poly in polys:
            if poly and len(poly[0]) >= 3:
                result.append((idx, np.asarray(poly[0], dtype=np.float64)))
    return result


def load_country_index():
    regions = json.loads((REPO / "sources/world2000/normalized/regions_2000.json").read_text(encoding="utf-8"))
    deps = regions.get("dependencies_map_to_sovereign", {})
    countries = json.loads((REPO / "sources/world2000/normalized/countries_2000.json").read_text(encoding="utf-8"))
    iso_to_idx = {c["iso3"].upper(): i for i, c in enumerate(countries["countries"], start=1)}
    return deps, iso_to_idx


def save_pickle(path, obj):
    with open(path, "wb") as handle:
        pickle.dump(obj, handle, protocol=pickle.HIGHEST_PROTOCOL)


def load_pickle(path):
    with open(path, "rb") as handle:
        return pickle.load(handle)
