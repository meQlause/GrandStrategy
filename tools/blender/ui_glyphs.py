import math

G, B = "g", "b"


def rect(cx, cy, width, height, turn=0.0):
    corners = [(-width / 2, -height / 2), (width / 2, -height / 2), (width / 2, height / 2), (-width / 2, height / 2)]
    return place(corners, cx, cy, turn)


def ellipse(cx, cy, rx, ry, turn=0.0, steps=16):
    ring = [(rx * math.cos(2 * math.pi * i / steps), ry * math.sin(2 * math.pi * i / steps)) for i in range(steps)]
    return place(ring, cx, cy, turn)


def place(points, cx, cy, turn):
    cos, sin = math.cos(math.radians(turn)), math.sin(math.radians(turn))
    return [(cx + x * cos - y * sin, cy + x * sin + y * cos) for x, y in points]


def star(radius, inner, points=5):
    return [
        ((radius if i % 2 == 0 else inner) * math.cos(math.pi / 2 + math.pi * i / points),
         (radius if i % 2 == 0 else inner) * math.sin(math.pi / 2 + math.pi * i / points))
        for i in range(2 * points)
    ]


def negara():
    columns = [(rect(x, -0.05, 0.16, 0.5), G) for x in (-0.36, 0, 0.36)]
    return [([(-0.65, 0.2), (0, 0.65), (0.65, 0.2)], G)] + columns + [(rect(0, -0.4, 1.3, 0.14), G), (rect(0, -0.56, 1.0, 0.1), G)]


def ekonomi():
    bars = [(rect(-0.4, -0.3, 0.26, 0.4), G), (rect(0, -0.15, 0.26, 0.7), G), (rect(0.4, 0.05, 0.26, 1.1), G)]
    return bars + [(rect(0, -0.58, 1.3, 0.1), G)]


def militer():
    shield = [(-0.55, 0.6), (0.55, 0.6), (0.55, 0.0), (0.0, -0.7), (-0.55, 0.0)]
    return [(shield, G), (place(star(0.4, 0.17), 0, 0.12, 0), B)]


def riset():
    flask = [(-0.16, 0.65), (0.16, 0.65), (0.16, 0.2), (0.6, -0.5), (0.6, -0.6), (-0.6, -0.6), (-0.6, -0.5), (-0.16, 0.2)]
    return [(flask, G), (rect(0, 0.68, 0.5, 0.1), G), (ellipse(0.05, -0.3, 0.14, 0.14), B), (ellipse(-0.2, -0.46, 0.09, 0.09), B)]


def dunia():
    return [
        (ellipse(0, 0, 0.7, 0.7, steps=24), G),
        (rect(0, 0, 1.4, 0.1), B),
        (rect(0, 0, 0.1, 1.4), B),
        (ellipse(0, 0, 0.4, 0.7, steps=20), B),
        (ellipse(0, 0, 0.3, 0.7, steps=20), G),
    ]


def pangan():
    leaves = []
    for y in (0.5, 0.2, -0.1):
        leaves += [(ellipse(-0.2, y, 0.22, 0.09, 35), G), (ellipse(0.2, y, 0.22, 0.09, -35), G)]
    return leaves + [(ellipse(0, 0.7, 0.09, 0.2), G), (rect(0, -0.25, 0.08, 0.9), G)]


def energi():
    return [([(0.1, 0.8), (-0.45, -0.05), (-0.05, -0.05), (-0.2, -0.8), (0.45, 0.1), (0.05, 0.1), (0.3, 0.8)], G)]


def mineral():
    gem = [(-0.45, 0.5), (0.45, 0.5), (0.75, 0.15), (0, -0.7), (-0.75, 0.15)]
    return [(gem, G), ([(-0.75, 0.15), (0.75, 0.15), (0.72, 0.09), (-0.72, 0.09)], B), ([(-0.12, 0.5), (0, 0.15), (0.12, 0.5)], B)]


def barang_industri():
    roofs = [([(x, 0.0), (x, 0.3), (x + 0.4, 0.0)], G) for x in (-0.7, -0.3)]
    windows = [(rect(x, -0.3, 0.18, 0.2), B) for x in (-0.45, 0.0, 0.45)]
    return [(rect(0, -0.3, 1.5, 0.6), G), (rect(0.5, 0.35, 0.22, 0.7), G)] + roofs + windows


def modal():
    coins = [(rect(0, y, 1.1, 0.26), G) for y in (-0.5, -0.2, 0.1)]
    return coins + [(rect(0, y + 0.13, 1.1, 0.05), B) for y in (-0.5, -0.2)] + [([(-0.25, 0.3), (0.25, 0.3), (0.0, 0.75)], G)]


def uang():
    return [
        (rect(0, 0, 1.5, 0.9), G),
        (ellipse(0, 0, 0.26, 0.26), B),
        (ellipse(0, 0, 0.14, 0.14), G),
        (ellipse(-0.55, 0.0, 0.08, 0.08), B),
        (ellipse(0.55, 0.0, 0.08, 0.08), B),
    ]


def stabilitas():
    left = [(-0.85, 0.15), (-0.25, 0.15), (-0.55, -0.2)]
    right = [(0.85, 0.15), (0.25, 0.15), (0.55, -0.2)]
    return [
        (rect(0, 0.05, 0.12, 1.1), G),
        (rect(0, 0.5, 1.7, 0.1), G),
        (left, G),
        (right, G),
        (rect(0, -0.58, 0.7, 0.12), G),
        (ellipse(0, 0.62, 0.12, 0.12), G),
    ]


def utang():
    arrow = [(-0.2, 0.7), (0.2, 0.7), (0.2, 0.15), (0.5, 0.15), (0, -0.4), (-0.5, 0.15), (-0.2, 0.15)]
    return [(arrow, G), (rect(0, -0.62, 1.2, 0.14), G)]


GLYPHS = {
    "negara": negara, "ekonomi": ekonomi, "militer": militer, "riset": riset, "dunia": dunia,
    "pangan": pangan, "energi": energi, "mineral": mineral, "barang_industri": barang_industri,
    "modal": modal, "uang": uang, "stabilitas": stabilitas, "utang": utang,
}
