import json
import re
import sys
import textwrap
import zlib
from pathlib import Path
from xml.sax.saxutils import escape

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OUT = ROOT / "art" / "placeholder" / "events"


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))


def write(path, text):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


def seed_of(event):
    return zlib.crc32(event["id"].encode("utf-8"))


def split_opts(rest):
    if rest and isinstance(rest[-1], dict):
        return rest[:-1], rest[-1]
    return rest, {}


def anim_attrs(opts):
    delay = f' style="--d:{opts["d"]}"' if "d" in opts else ""
    return f' class="an {opts["an"]}"' + delay


def geom(kind, g, opts):
    pl = ' pathLength="1"' if opts.get("an") == "dw" else ""
    if kind == "p":
        return f'd="{g[0]}"{pl}'
    if kind == "c":
        return f'cx="{g[0]}" cy="{g[1]}" r="{g[2]}"{pl}'
    if kind == "e":
        rot = g[4] if len(g) > 4 else 0
        tr = f' transform="rotate({rot} {g[0]} {g[1]})"' if rot else ""
        return f'cx="{g[0]}" cy="{g[1]}" rx="{g[2]}" ry="{g[3]}"{tr}{pl}'
    return f'x="{g[0]}" y="{g[1]}" width="{g[2]}" height="{g[3]}" rx="{g[4] if len(g) > 4 else 0}"'


TAGS = {"p": "path", "c": "circle", "e": "ellipse", "r": "rect"}


def shape(item):
    role, kind, *rest = item
    g, opts = split_opts(rest)
    cls = f"{role} an {opts['an']}" if "an" in opts else role
    delay = f' style="--d:{opts["d"]}"' if "d" in opts else ""
    alpha = f' opacity="{opts["o"]}"' if "o" in opts else ""
    return f'<{TAGS[kind]} class="{cls}"{delay}{alpha} {geom(kind, g, opts)}/>'


def wrap(inner, opts, transform=None):
    body = f"<g{anim_attrs(opts)}>{inner}</g>" if "an" in opts else inner
    return f'<g transform="{transform}">{body}</g>' if transform else body


def render(items, parts):
    out = []
    for item in items:
        if item[0] == "G":
            out.append(wrap(render(item[2], parts), item[1], item[1].get("t")))
        elif item[0] == "P":
            _, name, x, y, s, *rest = item
            opts = rest[0] if rest else {}
            out.append(wrap(render(parts[name], parts), opts, f"translate({x} {y}) scale({s})"))
        else:
            out.append(shape(item))
    return "".join(out)


def match_scope(event, cfg):
    text = re.split(r"[,/(\s]", event.get("cakupan", "").lower().strip())[0]
    for pattern, scope in cfg["scopes"]:
        if re.search(pattern, text):
            return scope
    return cfg["default_scope"]


def hits(event, cfg):
    found = []
    for text in (event.get("visual", ""), event["name"]):
        for motif, pattern in cfg["rules"]:
            if motif not in found and re.search(pattern, text.lower()):
                found.append(motif)
    return found


def pick_motifs(event, cfg):
    found = hits(event, cfg)
    if event.get("visual", "").startswith("@"):
        return event["visual"][1:], None, True
    if not found:
        return cfg["fallback"].get(event["category"], "front"), None, False
    return found[0], (found[1] if len(found) > 1 else None), True


def pick_tone(event, motif, cfg):
    text = f'{event["name"]} {event.get("visual", "")}'.lower()
    for tone, pattern in cfg["severity"]:
        if re.search(pattern, text):
            return tone
    return cfg["motifs"][motif].get("tone", cfg["default_tone"])


def pick_mood(event, motif, cfg):
    text = event.get("visual", "").lower()
    for mood, pattern in cfg["mood_rules"]:
        if re.search(pattern, text):
            return mood
    return cfg["motifs"][motif].get("mood", "none")


def pick_tod(motif, seed, cfg):
    return cfg["motifs"][motif].get("tod") or cfg["tod_pick"][(seed >> 3) % len(cfg["tod_pick"])]


def style_vars(era, tod, accent):
    merged = {**era["vars"], **era["tod"][tod], "a": accent}
    return ";".join(f"--{k}:{v}" for k, v in merged.items())


def gradients(uid, cfg):
    lay = cfg["layout"]
    return (
        f'<linearGradient id="sk{uid}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" style="stop-color:var(--sky1)"/><stop offset="1" style="stop-color:var(--sky2)"/></linearGradient>'
        f'<radialGradient id="vg{uid}" cx="0.5" cy="0.45" r="0.75"><stop offset="0.55" stop-color="#000" stop-opacity="0"/><stop offset="1" style="stop-color:var(--a)"/></radialGradient>'
        f'<linearGradient id="sc{uid}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" style="stop-color:var(--paper);stop-opacity:0"/><stop offset="1" style="stop-color:var(--paper);stop-opacity:{lay["scrim"]}"/></linearGradient>'
        f'<pattern id="sl{uid}" width="4" height="4" patternUnits="userSpaceOnUse"><path d="M0 0H4" stroke="var(--ink)" stroke-opacity=".12"/></pattern>'
    )


def layer(items, cfg, width, flip=False):
    inner = render(items, cfg["parts"])
    open_tag = f'<g stroke-width="{width}" stroke-linejoin="round" stroke-linecap="round"'
    return open_tag + (' transform="translate(640 0) scale(-1 1)"' if flip else "") + f">{inner}</g>"


def backdrop(scope, cfg, era, seed, tod, uid):
    spec = cfg["backdrops"][scope]
    lay = cfg["layout"]
    if spec["base"] == "sky":
        base = f'<rect width="{lay["w"]}" height="{lay["h"]}" fill="url(#sk{uid})"/>'
    else:
        shade = cfg["layout"]["shade"][tod] if era["glow"] == 0 else 0
        base = f'<rect width="{lay["w"]}" height="{lay["h"]}" style="fill:var(--sea)"/><rect width="{lay["w"]}" height="{lay["h"]}" fill="#000" opacity="{shade}"/>'
    return base + layer(spec["items"], cfg, era["w"], seed & 1 == 1)


def motif_group(name, cfg, era, scale, transform):
    items = render(cfg["motifs"][name]["i"], cfg["parts"])
    width = round(era["w"] / scale, 2)
    pen = 'stroke-linejoin="round" stroke-linecap="round"'
    glow = f'<g class="gl" {pen} stroke-width="{round(width * 4, 2)}" opacity="{era["glow"]}">{items}</g>' if era["glow"] else ""
    return f'<g transform="{transform}">{glow}<g {pen} stroke-width="{width}">{items}</g></g>'


def motif_transform(cfg, flip):
    m = cfg["layout"]["motif"]
    if flip:
        return f'translate({m["x"] + m["box_w"] * m["scale"]:g} {m["y"]}) scale({-m["scale"]} {m["scale"]})'
    return f'translate({m["x"]} {m["y"]}) scale({m["scale"]})'


def shadow(cfg):
    m = cfg["layout"]["motif"]
    return f'<ellipse class="m" cx="320" cy="{m["y"] + m["shadow_y"] * m["scale"]:g}" rx="120" ry="9"/>'


def badge(name, cfg, era):
    b = cfg["layout"]["badge"]
    sc = b["scale"]
    tr = f'translate({b["cx"] - b["box_w"] * sc / 2:g} {b["cy"] - b["box_h"] * sc / 2:g}) scale({sc})'
    ring = f'<circle class="b" cx="{b["cx"]}" cy="{b["cy"]}" r="{b["r"]}" stroke-width="{era["w"]}"/>'
    return ring + motif_group(name, cfg, era, sc, tr)


def mood_layer(mood, cfg, era, where):
    spec = cfg["moods"][mood]
    return layer(spec["items"], cfg, era["w"]) if spec["layer"] == where and spec["items"] else ""


def foreground(uid, cfg, era, tone):
    lay = cfg["layout"]
    vig = cfg["tones"][tone]["vig"]
    out = f'<rect width="{lay["w"]}" height="{lay["h"]}" fill="url(#vg{uid})" opacity="{vig}"/>'
    if era["overlay"]:
        out += f'<rect width="{lay["w"]}" height="{lay["h"]}" fill="url(#sl{uid})"/><rect class="sc" width="{lay["w"]}" height="14" fill="var(--ink)" opacity=".1"/>'
    s = lay["safe"]
    return out + f'<rect y="{s["y"]}" width="{lay["w"]}" height="{s["h"]}" fill="url(#sc{uid})"/>'


def scene_info(event, cfg):
    primary, second, matched = pick_motifs(event, cfg)
    seed = seed_of(event)
    return {"scope": match_scope(event, cfg), "primary": primary, "second": second, "matched": matched,
            "seed": seed, "tone": pick_tone(event, primary, cfg), "mood": pick_mood(event, primary, cfg),
            "tod": pick_tod(primary, seed, cfg)}


def scene_inner(info, cfg, era_name, uid):
    era = cfg["eras"][era_name]
    parts = [f"<defs>{gradients(uid, cfg)}</defs>", backdrop(info["scope"], cfg, era, info["seed"], info["tod"], uid),
             mood_layer(info["mood"], cfg, era, "under"), shadow(cfg),
             motif_group(info["primary"], cfg, era, cfg["layout"]["motif"]["scale"], motif_transform(cfg, info["seed"] & 2 == 2))]
    if info["second"]:
        parts.append(badge(info["second"], cfg, era))
    parts += [mood_layer(info["mood"], cfg, era, "over"), foreground(uid, cfg, era, info["tone"])]
    return "".join(parts)


def scene_style_attr(info, cfg, era_name):
    era = cfg["eras"][era_name]
    return style_vars(era, info["tod"], cfg["tones"][info["tone"]][era_name])


def scene_svg(event, cfg, era_name):
    info = scene_info(event, cfg)
    lay = cfg["layout"]
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {lay["w"]} {lay["h"]}" width="{lay["w"]}" height="{lay["h"]}" '
            f'data-safe="0 {lay["safe"]["y"]} {lay["w"]} {lay["safe"]["h"]}" style="{scene_style_attr(info, cfg, era_name)}">'
            f'<style>{cfg["css"]}</style>{scene_inner(info, cfg, era_name, "e")}</svg>\n')


def nested(event, cfg, era_name, uid, x, y, scale):
    info = scene_info(event, cfg)
    lay = cfg["layout"]
    return (f'<svg x="{x:g}" y="{y:g}" width="{lay["w"] * scale:g}" height="{lay["h"] * scale:g}" viewBox="0 0 {lay["w"]} {lay["h"]}" '
            f'style="{scene_style_attr(info, cfg, era_name)}">{scene_inner(info, cfg, era_name, uid)}</svg>')


def label(text, x, y, size, era, anchor="middle", extra=""):
    return f'<text x="{x:g}" y="{y:g}" text-anchor="{anchor}" font-family="{era["ui"]["font"]}" font-size="{size}" fill="{era["ui"]["text"]}"{extra}>{escape(text)}</text>'


def sheet_svg(events, cfg, era_name):
    s, era = cfg["layout"]["sheet"], cfg["eras"][era_name]
    rows = -(-len(events) // s["cols"])
    w, h = s["cols"] * s["cell_w"], rows * s["cell_h"]
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}"><style>{cfg["css"]}</style><rect width="{w}" height="{h}" fill="{era["ui"]["page"]}"/>']
    for i, ev in enumerate(events):
        x, y = (i % s["cols"]) * s["cell_w"] + s["pad"], (i // s["cols"]) * s["cell_h"] + s["pad"]
        out.append(nested(ev, cfg, era_name, f"s{i}", x, y, s["scale"]))
        out.append(label(f'{ev["id"]} {ev["name"]}'[:46], x + 320 * s["scale"], y + 180 + s["label_size"] + 4, s["label_size"], era))
    return "".join(out) + "</svg>\n"


def wrapped_text(text, x, y, size, era, width, color, line=1.35):
    lines = textwrap.wrap(text, width)
    return "".join(label(t, x, y + k * size * line, size, era, "start").replace(f'fill="{era["ui"]["text"]}"', f'fill="{color}"') for k, t in enumerate(lines)), len(lines)


def choice(x, y, w, h, spec, era, size):
    ui = era["ui"]
    box = f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="8" fill="{ui["btn"]}" stroke="{ui["line"]}" stroke-width="1.5"/>'
    main = label(spec["label"], x + 14, y + 26, size, era, "start", ' font-weight="bold"')
    tip = label(spec["tip"], x + 14, y + 48, 11, era, "start").replace(f'fill="{ui["text"]}"', f'fill="{ui["tip"]}"')
    return box + main + tip


def mockup_svg(event, spec, cfg):
    era_name, m = spec["era"], cfg["layout"]["mock"]
    era, lay = cfg["eras"][era_name], cfg["layout"]
    pad, w = m["pad"], m["w"]
    body_y = lay["h"] + m["title_h"] + 6
    body, nlines = wrapped_text(spec["body"], pad, body_y, 13, era, 80, era["ui"]["tip"])
    y0 = body_y + nlines * 18 + 10
    h = y0 + len(spec["choices"]) * (m["btn_h"] + m["gap"]) + pad
    info = scene_info(event, cfg)
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h:g}" width="{w}" height="{h:g}"><style>{cfg["css"]}</style>',
           f'<rect width="{w}" height="{h:g}" fill="{era["ui"]["panel"]}"/>',
           nested(event, cfg, era_name, "m", 0, 0, 1),
           f'<path d="M0 {lay["h"]}H{w}" stroke="{era["ui"]["line"]}" stroke-width="2"/>',
           label(event["name"], pad, lay["h"] + 36, 22, era, "start", ' font-weight="bold"'), body]
    for k, c in enumerate(spec["choices"]):
        out.append(choice(pad, y0 + k * (m["btn_h"] + m["gap"]), w - 2 * pad, m["btn_h"], c, era, m["label_size"]))
    return "".join(out) + "</svg>\n"


def pick_mockup(events, cfg, spec):
    for ev in events:
        if ev["category"] == spec["category"] and pick_motifs(ev, cfg)[0] == spec["motif"]:
            return ev
    pool = [e for e in events if e["category"] == spec["category"]] or events
    return {**pool[0], "visual": spec["motif"], "name": pool[0]["name"]}


def motif_events(cfg):
    return [{"id": f"motif_{m}", "name": m, "category": "motif", "jenis": "", "cakupan": "negara", "visual": f"@{m}"} for m in cfg["motifs"]]


def pick_samples(events, cfg, n):
    seen, out = set(), []
    for ev in events:
        m = pick_motifs(ev, cfg)[0]
        if m not in seen:
            seen.add(m)
            out.append(ev)
        if len(out) == n:
            break
    return out


def preview_html(events, cfg, mock_files):
    eras = list(cfg["eras"])
    n = cfg["layout"]["preview_per_category"]
    html = ['<!DOCTYPE html><html lang="id"><meta charset="utf-8"><title>Ilustrasi event</title>',
            "<style>body{font-family:sans-serif;background:#555;color:#fff;margin:16px}.r{display:flex;gap:8px;margin:6px 0;flex-wrap:wrap}.r img{width:320px;height:180px}.c{font-size:12px;opacity:.8}.m img{width:420px}</style>",
            "<h2>Contoh per kategori x tiga era (animasi, loop 4 dtk atau kurang)</h2>"]
    for cat in sorted({e["category"] for e in events}):
        html.append(f"<h3>{escape(cat)}</h3>")
        for ev in pick_samples([e for e in events if e["category"] == cat], cfg, n):
            imgs = "".join(f'<img src="{e}/{ev["id"]}.svg">' for e in eras)
            html.append(f'<div class="c">{escape(ev["id"])} {escape(ev["name"])}</div><div class="r">{imgs}</div>')
    html.append('<h2>Mockup pop-up</h2><div class="r m">' + "".join(f'<img src="{f}.svg">' for f in mock_files) + "</div></html>")
    return "\n".join(html) + "\n"


def validate(events, cfg):
    for key in ("fallback",):
        assert all(v in cfg["motifs"] for v in cfg[key].values())
    for motif, _ in cfg["rules"]:
        assert motif in cfg["motifs"], motif
    for ev in events:
        assert re.fullmatch(r"[A-Za-z0-9_-]+", ev["id"]), ev["id"]


def unmatched_report(events, cfg):
    return [e["id"] for e in events if not pick_motifs(e, cfg)[2]]


def write_all(events, cfg):
    for era in cfg["eras"]:
        for ev in events:
            write(OUT / era / f'{ev["id"]}.svg', scene_svg(ev, cfg, era))
        for cat in sorted({e["category"] for e in events}):
            write(OUT / f"sheet_{cat}_{era}.svg", sheet_svg([e for e in events if e["category"] == cat], cfg, era))
        write(OUT / f"sheet_motifs_{era}.svg", sheet_svg(motif_events(cfg), cfg, era))
    files = []
    for spec in cfg["mockups"]:
        write(OUT / f'{spec["file"]}.svg', mockup_svg(pick_mockup(events, cfg, spec), spec, cfg))
        files.append(spec["file"])
    write(OUT / "preview.html", preview_html(events, cfg, files))


def main():
    cfg = load(HERE / "event_art.json")
    events = load(sys.argv[1] if len(sys.argv) > 1 else HERE / "event_list.json")
    validate(events, cfg)
    write_all(events, cfg)
    print(f"ok: {len(events)} events x {len(cfg['eras'])} eras, unmatched={unmatched_report(events, cfg)}")


if __name__ == "__main__":
    sys.exit(main())
