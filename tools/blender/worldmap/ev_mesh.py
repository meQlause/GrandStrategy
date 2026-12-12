import math

import numpy as np


def unit_sphere(rings=8, seg=14):
    verts = [(0, 0, 1)]
    for i in range(1, rings):
        phi = math.pi * i / rings
        verts += [(math.sin(phi) * math.cos(2 * math.pi * j / seg), math.sin(phi) * math.sin(2 * math.pi * j / seg), math.cos(phi)) for j in range(seg)]
    verts.append((0, 0, -1))
    tris = [(0, 1 + j, 1 + (j + 1) % seg) for j in range(seg)]
    for i in range(rings - 2):
        a, b = 1 + i * seg, 1 + (i + 1) * seg
        for j in range(seg):
            k = (j + 1) % seg
            tris += [(a + j, b + j, b + k), (a + j, b + k, a + k)]
    last = len(verts) - 1
    tris += [(last, last - seg + (j + 1) % seg, last - seg + j) for j in range(seg)]
    return np.array(verts, float), np.array(tris)


SPHERE = unit_sphere()


class Batch:
    def __init__(self):
        self.v, self.t, self.c = [], [], []
        self.count = 0

    def add(self, verts, tris, color):
        verts = np.asarray(verts, float)
        self.v.append(verts)
        self.t.append(np.asarray(tris) + self.count)
        self.c.append(np.broadcast_to(np.asarray(color, float), (len(verts), 4)))
        self.count += len(verts)

    def arrays(self):
        if not self.v:
            return np.zeros((0, 3)), np.zeros((0, 3), int), np.zeros((0, 4))
        return np.concatenate(self.v), np.concatenate(self.t), np.concatenate(self.c)


class Solids:
    def __init__(self, ink):
        self.main, self.ink, self.ink_color, self.ink_width = Batch(), Batch(), ink, 0.0

    def sphere(self, c, r, color, squash=1.0, outline=0.0):
        rr = np.array([r, r, r * squash]) if np.isscalar(r) else np.asarray(r, float)
        for batch, grow, col in self.pairs(color, outline):
            batch.add(SPHERE[0] * (rr + grow) + c, SPHERE[1], col)

    def pairs(self, color, outline):
        pairs = [(self.main, 0.0, color)]
        if outline > 0:
            pairs.append((self.ink, outline, (*self.ink_color, color[3])))
        return pairs

    def frustum(self, c, r0, r1, height, color, outline=0.0, seg=12):
        ang = np.linspace(0, 2 * math.pi, seg, endpoint=False)
        for batch, grow, col in self.pairs(color, outline):
            bot = [(c[0] + (r0 + grow) * math.cos(a), c[1] + (r0 + grow) * math.sin(a), c[2] - grow) for a in ang]
            top = [(c[0] + (r1 + grow) * math.cos(a), c[1] + (r1 + grow) * math.sin(a), c[2] + height + grow) for a in ang]
            tris = [(j, (j + 1) % seg, seg + (j + 1) % seg) for j in range(seg)] + [(j, seg + (j + 1) % seg, seg + j) for j in range(seg)]
            tris += [(2 * seg, seg + j, seg + (j + 1) % seg) for j in range(seg)]
            batch.add(bot + top + [(c[0], c[1], c[2] + height + grow)], tris, col)

    def prism(self, c, poly, height, yaw, color, outline=0.0):
        poly = np.asarray(poly, float)
        cs, sn = math.cos(yaw), math.sin(yaw)
        for batch, grow, col in self.pairs(color, outline):
            p = poly * (1 + grow / max(np.abs(poly).max(), 1e-9))
            xy = np.stack([p[:, 0] * cs - p[:, 1] * sn, p[:, 0] * sn + p[:, 1] * cs], 1) + (c[0], c[1])
            n = len(xy)
            verts = [(x, y, c[2] - grow) for x, y in xy] + [(x, y, c[2] + height + grow) for x, y in xy]
            tris = [(0, i + 1, i) for i in range(1, n - 1)] + [(n, n + i, n + i + 1) for i in range(1, n - 1)]
            tris += [t for i in range(n) for t in ((i, n + (i + 1) % n, (i + 1) % n), (i, n + i, n + (i + 1) % n))]
            batch.add(verts, tris, col)

    def tube(self, pts, radii, colors, sides=6, outline=0.0):
        pts = np.asarray(pts, float)
        if len(pts) < 2:
            return
        for batch, grow, _ in self.pairs((0, 0, 0, 1), outline):
            verts, cols = self.rings(pts, np.asarray(radii, float) + grow, sides), []
            cols = np.repeat(np.asarray(colors, float), sides, axis=0)
            if grow:
                cols = np.concatenate([np.tile(self.ink_color, (len(cols), 1)), cols[:, 3:]], axis=1)
            n = len(pts)
            tris = [t for i in range(n - 1) for j in range(sides) for t in (
                (i * sides + j, (i + 1) * sides + j, i * sides + (j + 1) % sides),
                (i * sides + (j + 1) % sides, (i + 1) * sides + j, (i + 1) * sides + (j + 1) % sides))]
            batch.v.append(verts)
            batch.t.append(np.asarray(tris) + batch.count)
            batch.c.append(cols)
            batch.count += len(verts)

    def rings(self, pts, radii, sides):
        tangent = np.gradient(pts, axis=0)
        tangent /= np.maximum(np.linalg.norm(tangent, axis=1, keepdims=True), 1e-9)
        side = np.cross(tangent, (0, 0, 1.0))
        bad = np.linalg.norm(side, axis=1) < 1e-6
        side[bad] = (1.0, 0.0, 0.0)
        side /= np.linalg.norm(side, axis=1, keepdims=True)
        up = np.cross(side, tangent)
        ang = np.linspace(0, 2 * math.pi, sides, endpoint=False)
        ring = np.cos(ang)[None, :, None] * side[:, None] + np.sin(ang)[None, :, None] * up[:, None]
        return (pts[:, None] + ring * radii[:, None, None]).reshape(-1, 3)
