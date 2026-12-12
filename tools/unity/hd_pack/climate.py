import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

REPO = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(REPO / "tools" / "unity"))
from hd_map.world_camera import WorldCamera  # noqa: E402

WIDTH, HEIGHT = 512, 256
BLUR_SIGMA = 2.5


def region_of_country(tag_map):
    geo = json.loads((REPO / "art/source/world/ne_50m_admin_0_countries.geojson").read_text(encoding="utf-8"))
    out = {}
    for feat in geo["features"]:
        props = feat["properties"]
        tag = tag_map.get(props.get("SUBREGION"))
        for key in ("ISO_A3", "ADM0_A3"):
            code = (props.get(key) or "").upper()
            if tag and code and code != "-99":
                out.setdefault(code, tag)
    return out


def style_of_tag(manifest):
    styles = {}
    for entry in manifest["entries"]:
        if entry["kind"] == "cropland" and entry["variant"] == 0:
            for tag in entry["regions"]:
                styles[tag] = entry["id"]
    return styles


def country_styles(kit_manifest, tag_map, order):
    countries = json.loads((REPO / "sources/world2000/normalized/countries_2000.json").read_text(encoding="utf-8"))
    tags = region_of_country(tag_map)
    styles = style_of_tag(kit_manifest)
    table = np.full(len(countries["countries"]) + 1, -1, dtype=np.int16)
    for index, country in enumerate(countries["countries"], start=1):
        style = styles.get(tags.get(country["iso3"].upper()))
        if style in order:
            table[index] = order.index(style)
    return table


def style_planes(id_path, table, count):
    ids = np.asarray(Image.open(id_path))
    index = ids[..., 0].astype(np.int32) + ids[..., 1].astype(np.int32) * 256
    small = index[:: index.shape[0] // HEIGHT, :: index.shape[1] // WIDTH][:HEIGHT, :WIDTH]
    style = table[np.clip(small, 0, len(table) - 1)]
    style[small == 0] = -1
    near = ndimage.distance_transform_edt(style < 0, return_distances=False, return_indices=True)
    filled = style[near[0], near[1]]
    planes = [ndimage.gaussian_filter((filled == i).astype(np.float32), BLUR_SIGMA) for i in range(count)]
    total = np.maximum(sum(planes), 1e-4)
    return [p / total for p in planes]


def latitude_plane():
    camera = WorldCamera()
    u, v = np.meshgrid((np.arange(WIDTH) + 0.5) / WIDTH, (np.arange(HEIGHT) + 0.5) / HEIGHT)
    _, lat, _, _, _ = camera.uv_to_lonlat(u, v)
    return np.abs(lat) / 90.0


def pack_climate(kit_dir, id_path, region_json, out_png):
    kit_manifest = json.loads((Path(kit_dir) / "terrain_kit_manifest.json").read_text(encoding="utf-8"))
    tag_map = json.loads(Path(region_json).read_text(encoding="utf-8"))["subregionToTag"]
    order = ["cropland_small", "cropland_medium", "cropland_large"]
    planes = style_planes(id_path, country_styles(kit_manifest, tag_map, order), len(order))
    rgba = np.dstack([*planes, latitude_plane()])
    Image.fromarray((np.clip(rgba, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA").save(out_png)
