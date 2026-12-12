import json
import math
import struct
from pathlib import Path

import numpy as np

COMP_FMT = {
    5120: ("b", 1),
    5121: ("B", 1),
    5122: ("h", 2),
    5123: ("H", 2),
    5125: ("I", 4),
    5126: ("f", 4),
}
TYPE_CNT = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4, "MAT4": 16}


def load_glb(path: Path):
    data = path.read_bytes()
    magic, version, length = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF":
        raise ValueError(f"Not a GLB file: {path}")
    off = 12
    gltf = None
    bin_chunk = b""
    while off < length:
        clen, ctype = struct.unpack_from("<II", data, off)
        off += 8
        chunk = data[off : off + clen]
        off += clen
        if ctype == 0x4E4F534A:
            gltf = json.loads(chunk.decode("utf-8"))
        elif ctype == 0x004E4942:
            bin_chunk = chunk
    return gltf, bin_chunk


def read_accessor(gltf, bin_chunk, idx):
    acc = gltf["accessors"][idx]
    bv = gltf["bufferViews"][acc["bufferView"]]
    comp_fmt, comp_size = COMP_FMT[acc["componentType"]]
    num_comp = TYPE_CNT[acc["type"]]
    count = acc["count"]
    stride = bv.get("byteStride", comp_size * num_comp)
    base = bv.get("byteOffset", 0) + acc.get("byteOffset", 0)
    out = np.empty((count, num_comp), dtype=np.float64)
    fmt = "<" + comp_fmt * num_comp
    for i in range(count):
        out[i] = struct.unpack_from(fmt, bin_chunk, base + i * stride)
    return out


def node_matrix(node):
    if "matrix" in node:
        return np.array(node["matrix"], dtype=np.float64).reshape((4, 4), order="F")
    t = np.array(node.get("translation", [0.0, 0.0, 0.0]), dtype=np.float64)
    r = node.get("rotation", [0.0, 0.0, 0.0, 1.0])
    s = np.array(node.get("scale", [1.0, 1.0, 1.0]), dtype=np.float64)
    x, y, z, w = r
    rot = np.array(
        [
            [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w), 0],
            [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w), 0],
            [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y), 0],
            [0, 0, 0, 1],
        ],
        dtype=np.float64,
    )
    mat = np.eye(4, dtype=np.float64)
    mat[:3, :3] = rot[:3, :3] * s[None, :]
    mat[:3, 3] = t
    return mat


def convert_one(glb_path: Path, out_dir: Path, prefix: str = ""):
    gltf, bin_chunk = load_glb(glb_path)
    stem = f"{prefix}{glb_path.stem}"
    obj_path = out_dir / f"{stem}.obj"
    mtl_path = out_dir / f"{stem}.mtl"

    materials = gltf.get("materials", [])
    mtl_lines = []
    if not materials:
        mtl_lines.append("newmtl mat_0\nKd 0.78 0.72 0.60\nd 1.0\n")
    else:
        for mi, mat in enumerate(materials):
            pbr = mat.get("pbrMetallicRoughness", {})
            col = pbr.get("baseColorFactor", [0.78, 0.72, 0.60, 1.0])
            mtl_lines.append(f"newmtl mat_{mi}\nKd {col[0]:.4f} {col[1]:.4f} {col[2]:.4f}\nd {col[3]:.4f}\n")
    mtl_path.write_text("\n".join(mtl_lines), encoding="utf-8")

    nodes = gltf.get("nodes", [])
    scenes = gltf.get("scenes", [])
    roots = scenes[gltf.get("scene", 0)].get("nodes", []) if scenes else list(range(len(nodes)))

    all_verts = []
    prim_faces = []

    def visit(n_idx, parent_m):
        node = nodes[n_idx]
        world_m = parent_m @ node_matrix(node)
        if "mesh" in node:
            mesh = gltf["meshes"][node["mesh"]]
            for prim in mesh.get("primitives", []):
                pos = read_accessor(gltf, bin_chunk, prim["attributes"]["POSITION"])
                ones = np.ones((len(pos), 1), dtype=np.float64)
                hom = np.hstack([pos, ones]) @ world_m.T
                v_base = len(all_verts)
                for p in hom:
                    all_verts.append((p[0], p[1], p[2]))
                mat_id = prim.get("material", 0)
                if "indices" in prim:
                    inds = read_accessor(gltf, bin_chunk, prim["indices"]).astype(np.int64).ravel()
                else:
                    inds = np.arange(len(pos), dtype=np.int64)
                tris = []
                for k in range(0, len(inds) - 2, 3):
                    tris.append((v_base + int(inds[k]) + 1, v_base + int(inds[k + 1]) + 1, v_base + int(inds[k + 2]) + 1))
                prim_faces.append((mat_id, tris))
        for ch in node.get("children", []):
            visit(ch, world_m)

    for r in roots:
        visit(r, np.eye(4, dtype=np.float64))

    if not all_verts:
        return False

    arr = np.array(all_verts, dtype=np.float64)
    min_y = float(arr[:, 1].min())
    cx = float((arr[:, 0].min() + arr[:, 0].max()) * 0.5)
    cz = float((arr[:, 2].min() + arr[:, 2].max()) * 0.5)
    span = max(float(arr[:, 0].max() - arr[:, 0].min()), float(arr[:, 2].max() - arr[:, 2].min()), 1e-4)
    norm_s = 1.0 / span

    lines = [f"mtllib {stem}.mtl", f"o {stem}"]
    for vx, vy, vz in all_verts:
        lines.append(f"v {(vx - cx) * norm_s:.5f} {(vy - min_y) * norm_s:.5f} {(vz - cz) * norm_s:.5f}")
    for mat_id, tris in prim_faces:
        lines.append(f"usemtl mat_{mat_id}")
        for a, b, c in tris:
            lines.append(f"f {a} {b} {c}")
    obj_path.write_text("\n".join(lines), encoding="utf-8")
    return True


def main():
    out_dir = Path("unity/Assets/Resources/Models")
    out_dir.mkdir(parents=True, exist_ok=True)
    sources = [
        (Path("art/worldmap_sample/props"), ""),
        (Path("art/worldmap_sample/landmarks"), "lm_"),
        (Path("art/blender_lowpoly/units"), "unit_"),
    ]
    total = 0
    for src, pref in sources:
        for glb in sorted(src.glob("*.glb")):
            if convert_one(glb, out_dir, pref):
                total += 1
    print(f"Converted {total} Blender GLB models to Unity-native OBJ+MTL in {out_dir}.")


if __name__ == "__main__":
    main()
