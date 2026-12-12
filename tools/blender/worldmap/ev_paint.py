import numpy as np

from wm_field import box_blur


class Canvas:
    def __init__(self, x0, y0, width, height, px):
        self.x0, self.y0, self.px = x0, y0, px
        self.w, self.h = int(width / px), int(height / px)
        self.X, self.Y = np.meshgrid(x0 + (np.arange(self.w) + 0.5) * px, y0 + (np.arange(self.h) + 0.5) * px)
        self.rgb = np.zeros((self.h, self.w, 3), np.float32)
        self.a = np.zeros((self.h, self.w), np.float32)

    def clear(self):
        self.rgb[:] = 0
        self.a[:] = 0

    def window(self, x_lo, x_hi, y_lo, y_hi):
        j0 = max(0, int((x_lo - self.x0) / self.px))
        j1 = min(self.w, int((x_hi - self.x0) / self.px) + 2)
        i0 = max(0, int((y_lo - self.y0) / self.px))
        i1 = min(self.h, int((y_hi - self.y0) / self.px) + 2)
        return (slice(i0, max(i0, i1)), slice(j0, max(j0, j1)))

    def box_window(self, c, r):
        return self.window(c[0] - r, c[0] + r, c[1] - r, c[1] + r)

    def over(self, cov, color, alpha=1.0, sl=None):
        sl = sl or (slice(None), slice(None))
        m = (cov * alpha)[..., None].astype(np.float32)
        self.rgb[sl] = self.rgb[sl] * (1 - m) + np.asarray(color, np.float32) * m
        self.a[sl] = self.a[sl] * (1 - m[..., 0]) + m[..., 0]

    def edge(self, d, half):
        return np.clip((half - d) / self.px + 0.5, 0, 1)

    def disc(self, c, r, color, alpha=1.0):
        sl = self.box_window(c, r + self.px)
        self.over(self.edge(np.hypot(self.X[sl] - c[0], self.Y[sl] - c[1]) - r, 0.0), color, alpha, sl)

    def ring(self, c, r, width, color, alpha=1.0):
        sl = self.box_window(c, r + width + self.px)
        d = np.abs(np.hypot(self.X[sl] - c[0], self.Y[sl] - c[1]) - r)
        self.over(self.edge(d, width / 2), color, alpha, sl)

    def line_cov(self, points, width, dash=None, upto=None, offset=0.0):
        pts = np.asarray(points, float)[:, :2]
        pad = width + self.px * 2
        sl = self.window(pts[:, 0].min() - pad, pts[:, 0].max() + pad, pts[:, 1].min() - pad, pts[:, 1].max() + pad)
        cov = np.zeros(self.X[sl].shape, np.float32)
        done = 0.0
        for a, b in zip(pts, pts[1:]):
            length = float(np.hypot(*(b - a)))
            if length > 1e-9 and (upto is None or done < upto):
                self.segment(cov, sl, a, b, width, done, dash, upto, offset)
            done += length
        return sl, cov

    def segment(self, cov, sl, a, b, width, done, dash, upto, offset):
        ab = b - a
        length = float(np.hypot(*ab))
        sub = self.window(min(a[0], b[0]) - width, max(a[0], b[0]) + width, min(a[1], b[1]) - width, max(a[1], b[1]) + width)
        rows = slice(max(sub[0].start, sl[0].start), min(sub[0].stop, sl[0].stop))
        cols = slice(max(sub[1].start, sl[1].start), min(sub[1].stop, sl[1].stop))
        px, py = self.X[rows, cols] - a[0], self.Y[rows, cols] - a[1]
        t = np.clip((px * ab[0] + py * ab[1]) / length ** 2, 0, 1)
        local = self.edge(np.hypot(px - t * ab[0], py - t * ab[1]), width / 2)
        s = done + t * length
        if dash:
            local = local * (((s + offset) % (dash[0] + dash[1])) < dash[0])
        if upto is not None:
            local = local * (s <= upto)
        dst = (slice(rows.start - sl[0].start, rows.stop - sl[0].start), slice(cols.start - sl[1].start, cols.stop - sl[1].start))
        cov[dst] = np.maximum(cov[dst], local)

    def line(self, points, width, color, alpha=1.0, dash=None, upto=None, offset=0.0):
        sl, cov = self.line_cov(points, width, dash, upto, offset)
        self.over(cov, color, alpha, sl)

    def inked(self, points, width, color, ink, alpha=1.0, outline=0.3, dash=None, upto=None, offset=0.0):
        self.line(points, width + outline * 2, ink, alpha, dash, upto, offset)
        self.line(points, width, color, alpha, dash, upto, offset)

    def triangle(self, tri, color, alpha=1.0):
        a, b, c = (np.asarray(p, float) for p in tri)
        lo, hi = np.minimum(np.minimum(a, b), c), np.maximum(np.maximum(a, b), c)
        sl = self.window(lo[0] - self.px, hi[0] + self.px, lo[1] - self.px, hi[1] + self.px)
        x, y = self.X[sl], self.Y[sl]
        cov = np.ones(x.shape, np.float32)
        for p, q in ((a, b), (b, c), (c, a)):
            side = (q[0] - p[0]) * (y - p[1]) - (q[1] - p[1]) * (x - p[0])
            inside = (c if p is a else a if p is b else b)
            ref = (q[0] - p[0]) * (inside[1] - p[1]) - (q[1] - p[1]) * (inside[0] - p[0])
            cov = cov * self.edge(-np.sign(ref) * side / max(np.hypot(*(q - p)), 1e-9), 0.0)
        self.over(cov, color, alpha, sl)

    def arrow_head(self, tip, direction, size, color, ink, alpha=1.0):
        d = np.asarray(direction, float) / max(np.hypot(*direction), 1e-9)
        n = np.array([-d[1], d[0]])
        tip = np.asarray(tip[:2], float)
        self.triangle((tip + d * size * 0.35, tip - d * size * 0.9 + n * size * 0.8, tip - d * size * 0.9 - n * size * 0.8), ink, alpha)
        k = 0.62
        self.triangle((tip + d * size * 0.35 * k + d * size * 0.12, tip - d * size * 0.7 + n * size * 0.8 * k, tip - d * size * 0.7 - n * size * 0.8 * k), color, alpha)

    def arrow(self, points, progress, width, color, ink, alpha=1.0, head=None):
        pts = np.asarray(points, float)[:, :2]
        total = float(np.sum(np.hypot(*(pts[1:] - pts[:-1]).T)))
        upto = total * progress
        head = head or width * 3.2
        if upto > head * 0.5:
            self.inked(pts, width, color, ink, alpha, upto=upto - head * 0.4)
            self.arrow_head(self.point_at(pts, upto), self.point_at(pts, upto) - self.point_at(pts, max(0.0, upto - head)), head, color, ink, alpha)

    def point_at(self, pts, distance):
        for a, b in zip(pts, pts[1:]):
            step = float(np.hypot(*(b - a)))
            if distance <= step:
                return a + (b - a) * (distance / max(step, 1e-9))
            distance -= step
        return pts[-1]

    def hatch(self, cov, color, alpha, pitch, width, angle=45.0, offset=0.0, sl=None):
        sl = sl or (slice(None), slice(None))
        a = np.radians(angle)
        u = (self.X[sl] * np.cos(a) + self.Y[sl] * np.sin(a) + offset) % pitch
        stripe = np.clip((width - u) / self.px + 0.5, 0, 1) * np.clip(u / self.px + 0.5, 0, 1)
        self.over(cov * stripe, color, alpha, sl)

    def flat(self, cov, color, alpha=1.0):
        self.over(cov, color, alpha)

    def blur(self, mask, km):
        return box_blur(mask.astype(np.float32), max(1, int(km / self.px)))

    def grow(self, mask, km):
        return (self.blur(mask, km) > 0.001).astype(np.float32)

    def pixels(self):
        rgb = self.rgb / np.maximum(self.a, 1e-4)[..., None]
        return np.concatenate([np.clip(rgb, 0, 1), self.a[..., None]], axis=2).astype(np.float32).ravel()
