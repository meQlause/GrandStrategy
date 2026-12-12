import json
import math
import textwrap
from xml.sax.saxutils import escape
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OUT = ROOT / "art" / "placeholder" / "tech"


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))


def blend(a, b, t):
    ca = [int(a[i:i + 2], 16) for i in (1, 3, 5)]
    cb = [int(b[i:i + 2], 16) for i in (1, 3, 5)]
    return "#" + "".join(f"{round(x + (y - x) * t):02x}" for x, y in zip(ca, cb))


def colour(base, spec):
    return blend(base, spec["to"], spec["mix"]), spec.get("alpha", 1)


def paint(attr, c):
    hex_value, alpha = c
    return f'{attr}="{hex_value}"' + (f' {attr}-opacity="{alpha:g}"' if alpha < 1 else "")


def ring_path(points):
    return "M" + " L".join(f"{x:.1f},{y:.1f}" for x, y in points) + " Z"


def star_points(cx, cy, ro, ri, n):
    return [(cx + (ro if i % 2 == 0 else ri) * math.sin(math.pi * i / n), cy - (ro if i % 2 == 0 else ri) * math.cos(math.pi * i / n)) for i in range(2 * n)]


def gear_points(cx, cy, ro, ri, n):
    step = math.tau / n
    marks = ((0.05, ri), (0.2, ro), (0.45, ro), (0.6, ri))
    return [(cx + r * math.sin(step * (i + f)), cy - r * math.cos(step * (i + f))) for i in range(n) for f, r in marks]


SHAPES = {
    "p": lambda d, f=0: (f'<path d="{d}"', f),
    "c": lambda x, y, r, f=0: (f'<circle cx="{x}" cy="{y}" r="{r}"', f),
    "r": lambda x, y, w, h, rx=0, f=0: (f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}"', f),
    "e": lambda x, y, rx, ry, rot, f=0: (f'<ellipse cx="{x}" cy="{y}" rx="{rx}" ry="{ry}" transform="rotate({rot} {x} {y})"', f),
    "gear": lambda x, y, ro, ri, n, f=0: (f'<path d="{ring_path(gear_points(x, y, ro, ri, n))}"', f),
    "star": lambda x, y, ro, ri, n, f=0: (f'<path d="{ring_path(star_points(x, y, ro, ri, n))}"', f),
}


def draw(prims, fill):
    out = []
    for p in prims:
        tag, filled = SHAPES[p[0]](*p[1:])
        out.append(tag + (f" {fill}" if filled else "") + "/>")
    return "".join(out)


def group(content, width, ink, era):
    pen = f'fill="none" {paint("stroke", ink)} stroke-linecap="round" stroke-linejoin="round"'
    main = f'<g {pen} stroke-width="{width:g}">{content}</g>'
    if not era["glow"]:
        return main
    return f'<g {pen} stroke-width="{width * era["glow_width"]:g}" opacity="{era["glow"]}">{content}</g>' + main


def place(prims, cx, cy, half, scale, width, fill, ink, era):
    inner = group(draw(prims, fill), width / scale, ink, era)
    return f'<g transform="translate({cx - half * scale:g} {cy - half * scale:g}) scale({scale:g})">{inner}</g>'


def frame_part(tech, cfg, era, tint):
    lay = cfg["layout"]
    path = cfg["frames"][cfg["branches"][tech["branch"]]["frame"]]
    fill = paint("fill", tint["frame"])
    body = f'<path d="{path}" {fill}/>'
    if era["inner"]:
        s = era["inner"]
        body += f'<path d="{path}" transform="translate(48 48) scale({s}) translate(-48 -48)" fill="none" stroke-width="0.8"/>'
    if not era["frame_w"]:
        return f'<path d="{path}" {fill}/>'
    return group(body, era["frame_w"], tint["ink"], era)


def pips_part(tech, cfg, tint, era):
    p = cfg["layout"]["pips"]
    dots = []
    for i in range(5):
        fill = paint("fill", tint["ink"]) if i < tech["tier"] else 'fill="none"'
        dots.append(f'<circle cx="{p["x"]}" cy="{p["y0"] + i * p["dy"]}" r="{p["r"]}" {fill}/>')
    return group("".join(dots), 1.1, tint["ink"], era)


def bar(x, y, width, height, tick, interval, ink):
    lo, hi = interval["min"], interval["max"]
    x0, x1 = x + lo * width, x + max(hi, lo + 0.02) * width
    track = f'<rect x="{x}" y="{y - height / 2:g}" width="{width}" height="{height}" rx="1" {paint("fill", (ink[0], 0.25))} stroke="none"/>'
    span = f'<rect x="{x0:g}" y="{y - height / 2:g}" width="{x1 - x0:g}" height="{height}" {paint("fill", (ink[0], 0.75))} stroke="none"/>'
    ticks = f'<path d="M{x0:g} {y - tick / 2:g}V{y + tick / 2:g}M{x1:g} {y - tick / 2:g}V{y + tick / 2:g}"/>'
    return track + span + ticks


def axes_part(tech, cfg, tint, era):
    a = cfg["layout"]["axes"]
    out = []
    for row, interval in enumerate(tech["axes"][:a["max_rows"]]):
        y = a["row0"] + row * a["dy"]
        sym = cfg["axes"][interval["sym"]]
        out.append(place(sym, a["sym_x"] + 4, y, 4, 0.9, era["axis_w"], paint("fill", tint["ink"]), tint["ink"], era))
        out.append(group(bar(a["bar_x"], y, a["bar_w"], a["bar_h"], a["tick_h"], interval, tint["ink"]), 1.4, tint["ink"], era))
    return "".join(out)


def tint_for(tech, cfg, era):
    base = cfg["branches"][tech["branch"]]["colour"]
    return {k: colour(base, era[k]) for k in ("frame", "ink", "glyph_fill")}


def icon_body(tech, cfg, era_name):
    era, lay = cfg["eras"][era_name], cfg["layout"]
    tint = tint_for(tech, cfg, era)
    fill = paint("fill", tint["glyph_fill"])
    g, m, d = lay["glyph"], lay["motif"], lay["divider"]
    parts = [frame_part(tech, cfg, era, tint), pips_part(tech, cfg, tint, era)]
    parts.append(place(cfg["branches"][tech["branch"]]["glyph"], g["cx"], g["cy"], 24, g["scale"], era["glyph_w"], fill, tint["ink"], era))
    motif = cfg["motifs"].get(tech.get("subline"))
    if motif:
        badge = f'<circle cx="{m["cx"]}" cy="{m["cy"]}" r="{m["r"]}" {paint("fill", tint["frame"])}/>'
        parts.append(group(badge, 1.4, tint["ink"], era))
        parts.append(place(motif, m["cx"], m["cy"], 8, 1, era["motif_w"], fill, tint["ink"], era))
    parts.append(group(f'<path d="M{d["x0"]} {d["y"]}H{d["x1"]}" opacity="0.5"/>', 1, tint["ink"], era))
    parts.append(axes_part(tech, cfg, tint, era))
    return "".join(parts)


def icon_svg(tech, cfg, era_name):
    size = cfg["layout"]["size"]
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {size} {size}" width="{size}" height="{size}">{icon_body(tech, cfg, era_name)}</svg>\n'


def wrap_name(name, width=21, lines=3):
    parts = textwrap.wrap(name, width)
    if len(parts) > lines:
        parts = parts[:lines]
        parts[-1] = parts[-1][:width - 1] + "…"
    return parts


def sheet_svg(techs, cfg, era_name):
    s, era = cfg["layout"]["sheet"], cfg["eras"][era_name]
    rows = math.ceil(len(techs) / s["cols"])
    w, h = s["cols"] * s["cell_w"], rows * s["cell_h"]
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}"><rect width="{w}" height="{h}" fill="{era["page"]}"/>']
    for i, tech in enumerate(techs):
        x, y = (i % s["cols"]) * s["cell_w"], (i // s["cols"]) * s["cell_h"]
        ox = x + (s["cell_w"] - 96 * s["scale"]) / 2
        out.append(f'<g transform="translate({ox:g} {y + s["pad"]}) scale({s["scale"]})">{icon_body(tech, cfg, era_name)}</g>')
        ty = y + s["pad"] + 96 * s["scale"] + s["label_size"] + 4
        for k, line in enumerate(wrap_name(tech["name"])):
            out.append(f'<text x="{x + s["cell_w"] / 2:g}" y="{ty + k * (s["label_size"] + 2):g}" text-anchor="middle" font-family="{era["font"]}" font-size="{s["label_size"]}" fill="{era["label"]}">{escape(line)}</text>')
    return "".join(out) + "</svg>\n"


def card_axis_row(interval, y, cfg, tint, era):
    c = cfg["layout"]["card"]
    x, w, ink = c["col_x"], c["col_w"], tint["ink"]
    out = [place(cfg["axes"][interval["sym"]], x + 6, y - 3, 4, 1.5, 1.2, paint("fill", ink), ink, era)]
    out.append(f'<text x="{x + 18}" y="{y}" font-family="{era["font"]}" font-size="11" {paint("fill", ink)}>{escape(interval["name"])}</text>')
    value = f'{round(interval["min"] * 100)}–{round(interval["max"] * 100)}'
    out.append(f'<text x="{x + w}" y="{y}" text-anchor="end" font-family="{era["font"]}" font-size="11" {paint("fill", ink)}>{value}</text>')
    out.append(group(bar(x, y + 8, w, 6, 10, interval, ink), 1.6, ink, era))
    return "".join(out)


def variant_rows(tech, chosen, c, era):
    out = [f'<text x="16" y="{c["var_y"]}" font-family="{era["font"]}" font-size="10" fill="{era["label"]}" fill-opacity="0.75">Arah varian (dipilih saat riset selesai)</text>']
    for i, v in enumerate(tech["variants"]):
        mark = "▶ " if i == chosen else "○ "
        weight = "bold" if i == chosen else "normal"
        opacity = 1 if i == chosen else 0.6
        text = f'{mark}{v["name"]}: +{v["gain"]} / −{v["loss"]}'
        out.append(f'<text x="16" y="{c["var_y"] + 15 * (i + 1)}" font-family="{era["font"]}" font-size="10" font-weight="{weight}" fill="{era["label"]}" fill-opacity="{opacity}">{escape(text[:62])}</text>')
    return "".join(out)


def card_svg(tech, chosen, cfg, era_name):
    c, era = cfg["layout"]["card"], cfg["eras"][era_name]
    tint = tint_for(tech, cfg, era)
    ink = tint["ink"]
    w, h = c["w"], c["h"]
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}">',
           f'<rect x="1" y="1" width="{w - 2}" height="{h - 2}" rx="8" fill="{era["page"]}" {paint("stroke", ink)} stroke-width="1.5"/>',
           f'<g transform="translate(16 18) scale({c["icon_scale"]})">{icon_body(tech, cfg, era_name)}</g>']
    name_lines = wrap_name(tech["name"], 24, 2)
    for k, line in enumerate(name_lines):
        out.append(f'<text x="{c["col_x"]}" y="{28 + 16 * k}" font-family="{era["font"]}" font-size="14" font-weight="bold" fill="{era["label"]}">{escape(line)}</text>')
    branch = cfg["branches"][tech["branch"]]["name"]
    out.append(f'<text x="{c["col_x"]}" y="{28 + 16 * len(name_lines)}" font-family="{era["font"]}" font-size="10" fill="{era["label"]}" fill-opacity="0.75">{escape(branch)} · tingkat {tech["tier"]} / 5</text>')
    for row, interval in enumerate(tech["axes"][:3]):
        out.append(card_axis_row(interval, c["row0"] + row * c["row_dy"], cfg, tint, era))
    out.append(variant_rows(tech, chosen, c, era))
    return "".join(out) + "</svg>\n"


def preview_html(techs, cfg, cards):
    eras = list(cfg["eras"])
    html = ["<!DOCTYPE html><html lang=\"id\"><meta charset=\"utf-8\"><title>Ikon teknologi</title>",
            "<style>body{font-family:sans-serif;background:#777;margin:16px;color:#fff}.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(236px,1fr));gap:6px}.t{background:#555;padding:4px;font-size:11px;text-align:center}.t div{display:flex;justify-content:center;gap:2px}.small img{width:48px;height:48px;margin:2px}.small{padding:4px}.atlas{background:#e4dcc0}.digital{background:#e9eef2}.hologram{background:#03090d}.cards{display:flex;flex-wrap:wrap;gap:12px}</style>",
            "<h2>Uji 48 px (satu per cabang, tiga era)</h2>"]
    firsts = {t["branch"]: t for t in techs}
    for e in eras:
        imgs = "".join(f'<img src="{e}/{t["id"]}.svg">' for t in firsts.values())
        html.append(f'<div class="small {e}">{imgs}</div>')
    html.append("<h2>Kartu tooltip</h2><div class=\"cards\">")
    for tech_id, _ in cards:
        html.extend(f'<img src="card_{tech_id}_{e}.svg">' for e in eras)
    html.append("</div><h2>Semua teknologi: atlas | digital | hologram</h2><div class=\"grid\">")
    for tech in techs:
        imgs = "".join(f'<img src="{e}/{tech["id"]}.svg" width="76" height="76">' for e in eras)
        html.append(f'<div class="t"><div>{imgs}</div>{escape(tech["name"])}<br>{tech["branch"]} T{tech["tier"]}</div>')
    html.append("</div></html>")
    return "\n".join(html) + "\n"


def validate(techs, cfg):
    for t in techs:
        assert t["branch"] in cfg["branches"], t["id"]
        assert 1 <= t["tier"] <= 5, t["id"]
        assert t.get("subline") is None or t["subline"] in cfg["motifs"], t["id"]
        for iv in t["axes"]:
            assert iv["sym"] in cfg["axes"] and 0 <= iv["min"] <= iv["max"] <= 1, (t["id"], iv["name"])


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


def main():
    cfg = load(HERE / "tech_icons.json")
    techs = load(HERE / "tech_list.json")
    validate(techs, cfg)
    for era in cfg["eras"]:
        for tech in techs:
            write(OUT / era / f'{tech["id"]}.svg', icon_svg(tech, cfg, era))
        write(OUT / f"sheet_{era}.svg", sheet_svg(techs, cfg, era))
    by_id = {t["id"]: t for t in techs}
    cards = [(c["tech"], c["variant"]) for c in cfg["cards"]]
    for tech_id, variant in cards:
        for era in cfg["eras"]:
            write(OUT / f"card_{tech_id}_{era}.svg", card_svg(by_id[tech_id], variant, cfg, era))
    write(OUT / "preview.html", preview_html(techs, cfg, cards))
    print(f"ok: {len(techs)} techs x {len(cfg['eras'])} eras, wrote {OUT}")


if __name__ == "__main__":
    sys.exit(main())
