import json
import math
import random
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OUT = ROOT / "art" / "placeholder" / "map" / "map.svg"


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))


def province_list(countries):
    return [(c["id"], p["id"], p["neighbours"]) for c in countries for p in c["provinces"]]


def wave(rng):
    phases = [rng.uniform(0, math.tau) for _ in range(3)]
    return lambda a: sum(math.sin(k * a + ph) / k for k, ph in zip((2, 3, 5), phases)) / 2


def point(cfg, angle, ratio):
    rx, ry = cfg["radii"]
    cx, cy = cfg["centre"]
    return (round(cx + rx * ratio * math.cos(angle), 1), round(cy + ry * ratio * math.sin(angle), 1))


def build_profiles(cfg, rng):
    outer, inner = wave(rng), wave(rng)
    outer_r = lambda a: 1 + cfg["coast_wobble"] * outer(a)
    inner_r = lambda a: cfg["inner_ratio"] * (1 + cfg["inner_wobble"] * inner(a))
    return outer_r, inner_r


def spoke(cfg, rng, angle, outer_r, inner_r):
    lo, hi = inner_r(angle), outer_r(angle)
    n = cfg["border_points"]
    pts = []
    for i in range(n + 1):
        t = i / n
        jitter = 0 if i in (0, n) else rng.uniform(-1, 1) * cfg["border_wobble"]
        pts.append(point(cfg, angle + jitter, lo + (hi - lo) * t))
    return pts


def arc(cfg, a0, a1, radius_of):
    n = cfg["coast_points"]
    return [point(cfg, a0 + (a1 - a0) * i / n, radius_of(a0 + (a1 - a0) * i / n)) for i in range(1, n)]


def polygons(cfg, count):
    rng = random.Random(cfg["seed"])
    outer_r, inner_r = build_profiles(cfg, rng)
    start = math.radians(cfg["start_angle"])
    angles = [start + math.tau * (i + rng.uniform(-0.2, 0.2)) / count for i in range(count)]
    spokes = [spoke(cfg, rng, a, outer_r, inner_r) for a in angles]
    result = []
    for i in range(count):
        a0, a1 = angles[i], angles[(i + 1) % count] + (math.tau if i == count - 1 else 0)
        s0, s1 = spokes[i], spokes[(i + 1) % count]
        ring = s0 + arc(cfg, a0, a1, outer_r) + s1[::-1] + arc(cfg, a1, a0, inner_r)
        result.append(ring)
    return result


def edges(ring):
    return {frozenset((ring[i], ring[(i + 1) % len(ring)])) for i in range(len(ring))}


def verify(ids, neighbours, rings):
    shared = {}
    for a in range(len(ids)):
        for b in range(a + 1, len(ids)):
            if edges(rings[a]) & edges(rings[b]):
                shared[(ids[a], ids[b])] = True
            elif set(rings[a]) & set(rings[b]):
                raise SystemExit(f"point-only contact: {ids[a]} {ids[b]}")
    found = {frozenset(k) for k in shared}
    declared = {frozenset((i, n)) for i, ns in zip(ids, neighbours) for n in ns}
    if found != declared:
        raise SystemExit(f"adjacency mismatch: only geometry {sorted(map(sorted, found - declared))} only data {sorted(map(sorted, declared - found))}")
    for i, ns in zip(ids, neighbours):
        for n in ns:
            if i not in neighbours[ids.index(n)]:
                raise SystemExit(f"asymmetric neighbour: {i} -> {n}")


def mix(hex_colour, target, amount):
    c = [int(hex_colour[i:i + 2], 16) for i in (1, 3, 5)]
    return "#" + "".join(f"{round(v + (target - v) * amount):02x}" for v in c)


def shade(base, index, total, spread):
    t = (index / max(total - 1, 1) - 0.5) * 2 * spread
    return mix(base, 255, t) if t >= 0 else mix(base, 0, -t)


def path_d(ring):
    return "M" + " L".join(f"{x:g},{y:g}" for x, y in ring) + " Z"


def country_borders(rings, owners):
    seen = {}
    for ring, owner in zip(rings, owners):
        for e in edges(ring):
            seen.setdefault(e, []).append(owner)
    segs = [tuple(sorted(e)) for e, o in seen.items() if len(o) == 2 and o[0] != o[1]]
    return " ".join(f"M{a[0]:g},{a[1]:g} L{b[0]:g},{b[1]:g}" for a, b in segs)


def label_position(cfg, indices, count):
    mid = (indices[0] + indices[-1] + 1) / 2 / count
    angle = math.radians(cfg["start_angle"]) + math.tau * mid
    return point(cfg, angle, (1 + cfg["inner_ratio"]) / 2)


def render(cfg, countries, rings):
    sea = cfg["sea"]
    owners = [c["id"] for c in countries for _ in c["provinces"]]
    total = len(rings)
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {cfg["width"]} {cfg["height"]}" width="{cfg["width"]}" height="{cfg["height"]}">',
           f'<rect id="sea" width="{cfg["width"]}" height="{cfg["height"]}" fill="{sea}"/>']
    cursor = 0
    labels = []
    for c in countries:
        spec = cfg["countries"][c["id"]]
        n = len(c["provinces"])
        out.append(f'<g id="{c["id"]}">')
        for k, p in enumerate(c["provinces"]):
            fill = shade(spec["colour"], k, n, cfg["shade_spread"])
            out.append(f'<path id="{p["id"]}" data-country="{c["id"]}" d="{path_d(rings[cursor + k])}" fill="{fill}" stroke="{cfg["border_colour"]}" stroke-width="{cfg["province_stroke"]}" stroke-linejoin="round"/>')
        out.append("</g>")
        x, y = label_position(cfg, range(cursor, cursor + n), total)
        labels.append(f'<text x="{x:g}" y="{y:g}" text-anchor="middle" dominant-baseline="middle">{spec["name"]}</text>')
        cursor += n
    out.append(f'<path id="country-borders" d="{country_borders(rings, owners)}" fill="none" stroke="{cfg["border_colour"]}" stroke-width="{cfg["country_stroke"]}" stroke-linecap="round" pointer-events="none"/>')
    out.append(f'<g id="labels" pointer-events="none" font-family="sans-serif" font-weight="bold" font-size="{cfg["label_size"]}" fill="{cfg["label_colour"]}" fill-opacity="0.8">')
    out.extend(labels)
    out.append("</g></svg>")
    return "\n".join(out) + "\n"


def main():
    cfg = load(HERE / "data" / "placeholder.json")
    countries = load(ROOT / "data" / "proto3" / "countries.json")
    listing = province_list(countries)
    ids = [i for _, i, _ in listing]
    rings = polygons(cfg, len(ids))
    verify(ids, [n for _, _, n in listing], rings)
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(render(cfg, countries, rings), encoding="utf-8")
    print(f"ok: {len(ids)} provinces, adjacency verified, wrote {OUT}")


if __name__ == "__main__":
    sys.exit(main())
