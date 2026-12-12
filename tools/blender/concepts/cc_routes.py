import numpy as np

from cc_np import F32, hex_rgb, lerp, smoothstep


def resolve(via, cities):
    named = {c["name"]: (c["x"], c["y"]) for c in cities}
    return np.array([named[p] if isinstance(p, str) else p for p in via], F32)


def catmull(points, step):
    padded = np.vstack([points[:1], points, points[-1:]])
    out = []
    for i in range(1, len(padded) - 2):
        p0, p1, p2, p3 = padded[i - 1:i + 3]
        count = max(2, int(np.linalg.norm(p2 - p1) / step))
        t = np.linspace(0, 1, count, endpoint=False, dtype=F32)[:, None]
        out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t ** 2
                          + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3))
    out.append(points[-1:])
    return np.vstack(out)


def sample(field, pts):
    xs = np.clip(np.round(pts[:, 0]).astype(int), 0, field.shape[1] - 1)
    ys = np.clip(np.round(pts[:, 1]).astype(int), 0, field.shape[0] - 1)
    return field[ys, xs]


def snap_inland(pts, coast, margin):
    gy, gx = np.gradient(coast)
    for _ in range(12):
        c = sample(coast, pts)
        need = np.clip(margin - c, 0.0, 2.0)
        grad = np.stack([sample(gx, pts), sample(gy, pts)], axis=1)
        norm = np.linalg.norm(grad, axis=1, keepdims=True) + 1e-4
        pts = pts + grad / norm * need[:, None]
    kernel = np.ones(9, F32) / 9.0
    smooth = np.stack([np.convolve(np.pad(pts[:, k], 4, mode="edge"), kernel, "valid") for k in (0, 1)], 1)
    smooth[0], smooth[-1] = pts[0], pts[-1]
    return smooth


def route_points(route, cities, coast):
    pts = catmull(resolve(route["via"], cities), 1.0)
    return snap_inland(pts, coast, route.get("inland", 2.5))


def distance_field(shape, pts, scale, pad):
    dist = np.full(shape, 1e9, F32)
    along = np.zeros(shape, F32)
    pts = pts * scale + (scale - 1) / 2.0
    run = 0.0
    for a, b in zip(pts[:-1], pts[1:]):
        x0, x1 = int(max(min(a[0], b[0]) - pad, 0)), int(min(max(a[0], b[0]) + pad + 1, shape[1]))
        y0, y1 = int(max(min(a[1], b[1]) - pad, 0)), int(min(max(a[1], b[1]) + pad + 1, shape[0]))
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(F32)
        seg = b - a
        length = float(np.hypot(*seg)) + 1e-6
        t = np.clip(((xx - a[0]) * seg[0] + (yy - a[1]) * seg[1]) / length ** 2, 0, 1)
        d = np.hypot(xx - a[0] - t * seg[0], yy - a[1] - t * seg[1])
        sub = dist[y0:y1, x0:x1]
        closer = d < sub
        sub[closer] = d[closer]
        along[y0:y1, x0:x1][closer] = run + t[closer] * length
        run += length
    return dist, along


def paint_route(col, dist, along, kind, pal):
    width = pal[kind + "_w"]
    case = 1.0 - smoothstep(width + 0.4, width + 1.4, dist)
    col = lerp(col, hex_rgb(pal[kind + "_case"]), case * pal.get("case_amt", 0.85))
    core = 1.0 - smoothstep(width - 0.6, width + 0.2, dist)
    if kind == "rail":
        dash = ((along / pal.get("dash", 7.0)) % 1.0 < 0.5).astype(F32)
        inner = 1.0 - smoothstep(width * 0.45 - 0.3, width * 0.45 + 0.4, dist)
        col = lerp(col, hex_rgb(pal["rail"]), core)
        return lerp(col, hex_rgb(pal["rail_dash"]), inner * dash)
    return lerp(col, hex_rgb(pal["road"]), core)


def paint_routes(col, routes, cities, coast, style, scale):
    pal = style["route"]
    for route in routes:
        pts = route_points(route, cities, coast)
        dist, along = distance_field(col.shape[:2], pts, scale, pal["rail_w"] + 6)
        col = paint_route(col, dist, along, route["kind"], pal)
    return col


def paint_markers(col, cities, labels, style, scale):
    pal = style["marker"]
    yy0 = col.shape[0]
    for city in cities:
        if city["name"] not in labels:
            continue
        radius = pal["capital_r"] if city["capital"] else pal["city_r"]
        cx, cy = city["x"] * scale, city["y"] * scale
        x0, y0 = int(max(cx - radius - 3, 0)), int(max(cy - radius - 3, 0))
        x1, y1 = int(min(cx + radius + 4, col.shape[1])), int(min(cy + radius + 4, yy0))
        yy, xx = np.mgrid[y0:y1, x0:x1].astype(F32)
        d = np.hypot(xx - cx, yy - cy)
        sub = col[y0:y1, x0:x1]
        sub[:] = lerp(sub, hex_rgb(pal["ring"]), 1.0 - smoothstep(radius, radius + 1.0, d))
        sub[:] = lerp(sub, hex_rgb(pal["fill"]), 1.0 - smoothstep(radius - 1.6, radius - 0.8, d))
    return col
