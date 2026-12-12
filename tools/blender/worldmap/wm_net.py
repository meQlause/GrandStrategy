import math

import numpy as np

from wm_geo import box, instance, ribbon, wall


def densify(points, step):
    out = [points[0]]
    for a, b in zip(points[:-1], points[1:]):
        n = max(1, int(math.hypot(b[0] - a[0], b[1] - a[1]) / step))
        out += [(a[0] + (b[0] - a[0]) * k / n, a[1] + (b[1] - a[1]) * k / n) for k in range(1, n + 1)]
    return np.array(out)


def moving_average(pts, window):
    k = np.ones(window) / window
    padded = np.pad(pts, ((window // 2, window // 2), (0, 0)), mode="edge")
    smooth = np.column_stack([np.convolve(padded[:, i], k, mode="valid") for i in range(2)])
    smooth[0], smooth[-1] = pts[0], pts[-1]
    return smooth


def snap_to_valley(hf, pts, radius):
    for _ in range(4):
        d = np.gradient(pts, axis=0)
        d /= np.maximum(np.linalg.norm(d, axis=1, keepdims=True), 1e-9)
        normal = np.stack([-d[:, 1], d[:, 0]], -1)
        offsets = np.linspace(-radius, radius, 11)
        cand = pts[:, None, :] + normal[:, None, :] * offsets[None, :, None]
        depth = hf.sample(hf.valley, cand[..., 0], cand[..., 1]) + 0.15 * np.abs(offsets)[None, :]
        pts = moving_average(cand[np.arange(len(pts)), depth.argmin(1)], 7)
    return pts


def land_runs(hf, proj, lonlat, step, lift, snap=0.0):
    pts = densify([proj.xy(lon, lat) for lon, lat in lonlat], step)
    if snap:
        pts = snap_to_valley(hf, pts, snap)
    inside = (pts[:, 0] > hf.x[0]) & (pts[:, 0] < hf.x[-1]) & (pts[:, 1] > hf.y[0]) & (pts[:, 1] < hf.y[-1])
    pts = pts[inside]
    elev = hf.elev_at(pts[:, 0], pts[:, 1])
    cuts = np.where(np.diff((elev > 0.5).astype(int)) != 0)[0] + 1
    runs = [(r, e) for r, e in zip(np.split(pts, cuts), np.split(elev, cuts)) if len(r) > 1 and e[0] > 0.5]
    return [np.column_stack([r, hf.z_at(r[:, 0], r[:, 1]) + lift]) for r, _ in runs]


def rail_ties(pc, pts, width):
    d = np.gradient(pts[:, :2], axis=0)
    yaw = np.arctan2(d[:, 1], d[:, 0])[::2] + np.pi / 2
    scale = np.tile([width * 2.6, width * 0.5, width * 0.5], (len(yaw), 1))
    return instance(box((0, 0, 0), 1, 1, 1, pc["rail_tie"], 4.0), pts[::2], yaw, scale)


def run_parts(pc, kind, pts, width):
    if kind == "river":
        return [ribbon(pts, width, pc["river"], 5.0)]
    if kind == "road":
        return [ribbon(pts, width, pc["road"], 4.0)]
    return [ribbon(pts, width * 0.3, pc["rail"], 4.0), rail_ties(pc, pts, width)]


def network_parts(hf, proj, pc, shot, world):
    out = []
    widths = shot["ribbon"]
    for item in world["networks"]:
        width = widths[item["kind"]]
        snap = widths["snap"] if item["kind"] == "river" else 0.0
        for pts in land_runs(hf, proj, item["points"], widths["step"], width * 0.4, snap):
            out += run_parts(pc, item["kind"], pts, width)
    return out


def dyke_parts(hf, proj, pc, shot, world):
    spec = world["dyke"]
    if not spec:
        return []
    pts = densify([proj.xy(lon, lat) for lon, lat in spec["points"]], shot["dyke"]["step"])
    pts = np.column_stack([pts, np.full(len(pts), 0.0)])
    return [wall(pts, shot["dyke"]["width"], shot["dyke"]["height"], pc["quay"])]
