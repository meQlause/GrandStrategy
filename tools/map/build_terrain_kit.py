import argparse
import json
import sys
import time
import zlib
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))

from terrain_kit import agriculture, geology, surface, urban, vegetation  # noqa: E402

BUILDERS = {
    "forest": vegetation.forest,
    "grassland": vegetation.grassland,
    "shrubland": vegetation.shrubland,
    "wetland": vegetation.wetland,
    "cropland": agriculture.cropland,
    "dunes": geology.dune_field,
    "rock_plain": geology.rock_plain,
    "mountains": geology.mountains,
    "ice": geology.ice_sheet,
    "city": urban.city,
}
THUMB = 384


def variant_seed(material_id, variant):
    return zlib.crc32(f"{material_id}:{variant}".encode("utf-8"))


def jittered_params(material, rng):
    params = dict(material["params"])
    for key, (low, high) in material.get("jitter", {}).items():
        value = params[key] * (low + rng.random() * (high - low))
        params[key] = int(round(value)) if isinstance(params[key], int) else value
    return params


def build_variant(material, variant, size, normal_strength, out_dir):
    seed = variant_seed(material["id"], variant)
    rng = np.random.default_rng(seed)
    params = jittered_params(material, rng)
    result = BUILDERS[material["kind"]](rng, size, params)
    result.albedo = surface.macro_variation(rng, result.albedo, material.get("macro_variation", 0.12))
    stem = out_dir / f"{material['id']}_v{variant}"
    albedo = surface.save(str(stem), result, normal_strength)
    entry = {"id": material["id"], "variant": variant, "seed": seed, "kind": material["kind"]}
    entry.update({"land_cover": material["land_cover"], "regions": material["regions"]})
    entry.update({"albedo_height": stem.name + "_albedo_height.png", "normal": stem.name + "_normal.png"})
    entry["roughness"] = result.roughness
    return entry, albedo


def seam_check(albedo):
    tiled = np.tile(albedo, (2, 2, 1))
    return surface.preview_tile(tiled, THUMB)


def contact_sheet(rows, out_path):
    columns = max(len(row) for row in rows)
    sheet = Image.new("RGB", (columns * THUMB, len(rows) * THUMB), (20, 20, 20))
    for row_index, row in enumerate(rows):
        for column_index, image in enumerate(row):
            sheet.paste(image, (column_index * THUMB, row_index * THUMB))
    sheet.save(out_path)


def parse_args():
    parser = argparse.ArgumentParser()
    parser.add_argument("--out", default=r"C:\Users\Ardial\GrandStrategy_data\terrain_kit")
    parser.add_argument("--size", type=int, default=0)
    parser.add_argument("--variants", type=int, default=0)
    parser.add_argument("--only", default="")
    return parser.parse_args()


def selected_materials(catalog, only):
    wanted = {name for name in only.split(",") if name}
    return [material for material in catalog["materials"] if not wanted or material["id"] in wanted]


def run():
    args = parse_args()
    catalog = json.loads((Path(__file__).resolve().parent / "terrain_kit_catalog.json").read_text("utf-8"))
    size = args.size or catalog["size"]
    variants = args.variants or catalog["variants_per_material"]
    out_dir = Path(args.out)
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest, rows = [], []
    for material in selected_materials(catalog, args.only):
        started = time.time()
        row = []
        for variant in range(variants):
            strength = material.get("normal_strength", catalog["normal_strength"])
            entry, albedo = build_variant(material, variant, size, strength, out_dir)
            manifest.append(entry)
            row.append(surface.preview_tile(albedo, THUMB))
        row.append(seam_check(albedo))
        rows.append(row)
        print(f"{material['id']}: {variants} variants in {time.time() - started:.1f}s", flush=True)
    contact_sheet(rows, out_dir / "contact_sheet.png")
    (out_dir / "terrain_kit_manifest.json").write_text(json.dumps({"size": size, "entries": manifest}, indent=1))


if __name__ == "__main__":
    run()
