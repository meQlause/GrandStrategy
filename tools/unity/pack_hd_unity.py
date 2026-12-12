import argparse
import shutil
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from hd_pack import climate, height, kit, tiles  # noqa: E402

DATA = Path(r"C:\Users\Ardial\GrandStrategy_data")
ASSETS = Path(__file__).resolve().parents[2] / "unity" / "Assets"


def pack_heights(args, cache, base):
    targets = {}
    for level in (int(x) for x in args.height_levels.split(",")):
        targets[level] = base / "heights_L1.bytes" if level == 1 else cache / "baked" / f"heights_L{level}.bin"
    print("heights", height.write_levels(args.hd, targets))
    settings = ASSETS / "Resources" / "Map" / "terrain_hd.json"
    height.write_depth(args.hd, settings, ASSETS / "Resources" / "Map" / "world_hd_depth.png", 2048, 1024)


def main():
    parser = argparse.ArgumentParser(description="Pack HD map tiles and the terrain kit for Unity")
    parser.add_argument("--hd", default=str(DATA / "hd_map"))
    parser.add_argument("--kit", default=str(DATA / "terrain_kit"))
    parser.add_argument("--cache", default=str(DATA / "unity_pack"))
    parser.add_argument("--kit-size", type=int, default=1024)
    parser.add_argument("--levels", default="0,1,2")
    parser.add_argument("--workers", type=int, default=6)
    parser.add_argument("--height-levels", default="1,2")
    parser.add_argument("--skip-tiles", action="store_true")
    args = parser.parse_args()
    cache = Path(args.cache)
    levels = {int(x) for x in args.levels.split(",")}
    print("kit entries", kit.pack_kit(args.kit, cache / "kit", args.kit_size))
    if not args.skip_tiles:
        print("tiles", tiles.pack_tiles(args.hd, cache / "tiles", levels, args.workers))
    base = ASSETS / "Resources" / "Map" / "hd"
    pack_heights(args, cache, base)
    base.mkdir(parents=True, exist_ok=True)
    for plane in range(tiles.PACKED_LAYERS):
        shutil.copyfile(cache / "tiles" / "L0" / f"0_0_{plane}.png", base / f"L0_{plane}.png")
    id_path = ASSETS / "Resources" / "Map" / "world_z0_id.png"
    region = Path(__file__).resolve().parent / "region_tags.json"
    climate.pack_climate(args.kit, id_path, region, ASSETS / "Resources" / "Map" / "world_climate.png")
    print("done")


if __name__ == "__main__":
    main()
