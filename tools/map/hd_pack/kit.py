import json
from pathlib import Path

from PIL import Image


def pack_kit(kit_dir, out_dir, size):
    kit = Path(kit_dir)
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((kit / "terrain_kit_manifest.json").read_text(encoding="utf-8"))
    for entry in manifest["entries"]:
        for key, mode in (("albedo_height", "RGBA"), ("normal", "RGB")):
            name = entry[key]
            image = Image.open(kit / name).convert(mode).resize((size, size), Image.LANCZOS)
            image.save(out / name, compress_level=3)
    (out / "terrain_kit_manifest.json").write_text(json.dumps(manifest), encoding="utf-8")
    return len(manifest["entries"])
