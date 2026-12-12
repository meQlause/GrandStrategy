import json
import math
import shutil
import sys
from pathlib import Path

sys.path.insert(0, str(Path("tools/blender/worldmap").resolve()))
from world_proj import EqualEarth

SENSOR_W = 36.0
GRID_U = 16
GRID_V = 8


def make_camera(view_cfg, proj):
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

    def project(wx, wy):
        dx = wx - cam_pos[0]
        dy = wy - cam_pos[1]
        dz = -cam_pos[2]
        rx = dx
        ry = cos_t * dy + sin_t * dz
        rz = -sin_t * dy + cos_t * dz
        depth = -rz
        if depth <= 1.0:
            return None
        u = 0.5 + (rx / (depth * tan_hx)) * 0.5
        v = 0.5 - (ry / (depth * tan_hy)) * 0.5
        return (u, v)

    def unproject_z0(u, v):
        ndc_x = (u - 0.5) * 2.0 * tan_hx
        ndc_y = (0.5 - v) * 2.0 * tan_hy
        dir_x = ndc_x
        dir_y = cos_t * ndc_y + sin_t
        dir_z = sin_t * ndc_y - cos_t
        t = -cam_pos[2] / dir_z
        return cam_pos[0] + dir_x * t, cam_pos[1] + dir_y * t

    return project, unproject_z0


def build():
    world_cfg = json.loads(Path("tools/blender/worldmap/world.json").read_text(encoding="utf-8"))
    z0_view = world_cfg["views"]["world_z0"]
    proj_z0 = EqualEarth(z0_view["lon0"])
    proj_z0_pt, _ = make_camera(z0_view, proj_z0)

    tiles_dir = Path("unity/Assets/Resources/Map/Tiles")
    tiles_dir.mkdir(parents=True, exist_ok=True)
    world_dir = Path("art/worldmap_world")

    tiles = []
    for name, view_cfg in world_cfg["views"].items():
        is_z1 = name.startswith("region_")
        is_z2 = name.startswith("z2_")
        if not (is_z1 or is_z2):
            continue
        src_png = world_dir / f"{name}.png"
        if not src_png.exists():
            continue
        shutil.copy2(src_png, tiles_dir / f"{name}.png")

        proj_reg = EqualEarth(view_cfg["lon0"])
        _, unproj_reg = make_camera(view_cfg, proj_reg)

        grid_uv = []
        valid_all = True
        for iv in range(GRID_V + 1):
            tv = iv / GRID_V
            for iu in range(GRID_U + 1):
                tu = iu / GRID_U
                rx, ry = unproj_reg(tu, 1.0 - tv)
                lon, lat = proj_reg.inverse(rx, ry)
                lon = float(lon)
                lat = max(-85.0, min(85.0, float(lat)))
                gx, gy = proj_z0.xy(lon, lat)
                wuv = proj_z0_pt(gx, gy)
                if wuv is None:
                    valid_all = False
                    grid_uv.append(0.5)
                    grid_uv.append(0.5)
                else:
                    grid_uv.append(round(float(wuv[0]), 5))
                    grid_uv.append(round(float(1.0 - wuv[1]), 5))
        if not valid_all:
            continue

        cx, cy = proj_z0.xy(view_cfg["camera"]["lon"], view_cfg["camera"]["lat"])
        cuv = proj_z0_pt(cx, cy)
        tiles.append(
            {
                "id": name,
                "level": 2 if is_z2 else 1,
                "gridU": GRID_U,
                "gridV": GRID_V,
                "centerUvX": round(float(cuv[0]), 5),
                "centerUvY": round(float(1.0 - cuv[1]), 5),
                "worldUvs": grid_uv,
            }
        )

    manifest_path = Path("unity/Assets/Resources/Map/world_tiles.json")
    manifest_path.write_text(json.dumps({"tiles": tiles}, indent=2), encoding="utf-8")
    print(f"Built Multi-Zoom Tile Manifest: {len(tiles)} HD tiles ({[t['id'] for t in tiles]}).")


if __name__ == "__main__":
    build()
