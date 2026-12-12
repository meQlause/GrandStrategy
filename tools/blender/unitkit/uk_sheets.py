import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
CSS = """
body{margin:0;background:#2a2d32;color:#e9ecef;font-family:'Segoe UI',Bahnschrift,sans-serif;width:WIDTHpx}
.wrap{padding:28px 32px}
h1{font-family:Bahnschrift;font-size:34px;margin:0 0 4px}
h2{font-family:Bahnschrift;font-size:22px;margin:26px 0 10px;color:#ffd27a}
.sub{color:#aab3bd;font-size:15px}
.row{display:flex;gap:14px;align-items:flex-start;flex-wrap:wrap}
.card{background:#33373d;border-radius:8px;padding:10px 12px}
.card img{display:block;border-radius:4px}
.cap{font-size:14px;color:#cfd6dd;margin-top:6px}
.sw{display:inline-block;width:92px;margin:0 6px 6px 0;font-size:11px;color:#cfd6dd}
.sw div{height:40px;border-radius:4px;border:1px solid #0006}
table{border-collapse:collapse;font-size:14px}
td,th{border-bottom:1px solid #444a52;padding:4px 10px;text-align:left}
th{color:#ffd27a;font-weight:600}
ul{margin:4px 0 0 18px;padding:0;font-size:14px;line-height:1.45}
.tag{display:inline-block;background:#ffd27a;color:#222;border-radius:4px;padding:1px 6px;font-size:12px;font-weight:700}
"""


def page(width, body):
    return f"<!DOCTYPE html><html><head><meta charset='utf-8'><style>{CSS.replace('WIDTH', str(width))}</style></head><body><div class='wrap'>{body}</div></body></html>"


def card(src, cap, width):
    return f"<div class='card'><img src='{src}' width='{width}'><div class='cap'>{cap}</div></div>"


def swatches(era, materials):
    return "".join(f"<span class='sw'><div style='background:{era[m]}'></div>{m}<br>{era[m]}</span>" for m in materials)


def era_block(style):
    rows = ""
    for key, era in style["eras"].items():
        rows += (f"<div class='row' style='margin-bottom:10px'>{card(f'../shots/era_{key}.png', era['label'], 360)}"
                 f"<div style='width:700px'>{swatches(era, style['materials'])}"
                 f"<div class='cap'>emisi sensor {era['emit']['sensor']} · variasi makro {era['macro_var']}</div></div></div>")
    return "<h2>1. Palet material per era (matid → palet; ganti era = ganti palet, tanpa bake ulang)</h2>" + rows


def mask_block(style):
    slots = "".join(f"<tr><td>{v.get('channel', '')}</td><td>{k}</td><td>{v['use']}</td><td>{v.get('strength', '')}</td></tr>"
                    for k, v in style["mask_slots"].items())
    teams = "".join(card(f"../shots/team_{k}.png", f"{k} {v['colour']}", 360) for k, v in style["team_examples"].items())
    return (f"<h2>2. Slot mask warna negara</h2><div class='row'><div class='card'><table><tr><th>kanal</th><th>slot</th>"
            f"<th>pemakaian</th><th>kuat</th></tr>{slots}</table></div>{teams}</div>")


def rules_block(style):
    prop = style["proportion"]
    boost = ", ".join(f"{k} ×{v}" for k, v in prop["silhouette_boost"].items())
    forbid = "".join(f"<li>{f}</li>" for f in prop["forbid"])
    return (f"<h2>3. Proporsi dan siluet</h2><div class='row'>{card('../shots/turn_side.png', 'samping LOD0, ukuran nyata 1:1 (m)', 520)}"
            f"<div class='card' style='width:560px'><ul><li>{prop['scale_rule']}</li><li>penegasan siluet: {boost}</li>"
            f"<li>{prop['top_read']}</li></ul><div class='cap' style='margin-top:10px'>Dilarang:</div><ul>{forbid}</ul></div></div>")


def wear_block(style):
    cards = "".join(card(f"../shots/wear_{k}.png", f"{k}: aus {v['wear']} · kotor {v['dirt']}", 360)
                    for k, v in style["wear_levels"].items())
    return (f"<h2>4. Tingkat aus tepi dan kotoran (mask B = aus tepi, A = debu/lumpur, warna debu {style['dust']})</h2>"
            f"<div class='row'>{cards}</div>")


def rim_block(style):
    rim = style["rim"]
    return (f"<h2>5. Outline / rim</h2><div class='row'>{card('../shots/crop_new.png', 'baru: rim fresnel tipis + bayangan kontak', 520)}"
            f"{card('../shots/crop_toy.png', 'lama (war concept): outline tebal + piringan = mainan', 520)}"
            f"<div class='card' style='width:330px'><ul><li>{rim['approach']}</li><li>rim {rim['colour']}, pangkat {rim['power']}, kuat {rim['strength']}</li>"
            f"<li>bayangan kontak alfa {rim['contact_shadow']['alpha']}</li></ul></div></div>")


def lod_block(style, stats):
    budgets = "".join(f"<tr><td>{k}</td><td>{v['lod0'][0]}–{v['lod0'][1]}</td><td>{v['lod1'][0]}–{v['lod1'][1]}</td>"
                      f"<td>{v['lod2'][0]}–{v['lod2'][1]}</td><td>{' / '.join(map(str, v['tex']))}</td></tr>"
                      for k, v in style["budgets"].items() if k != "note")
    sw = style["lod"]["switch_screen_px"]
    cards = "".join(card(f"../shots/lod_{k}.png", f"{k}: {stats['tris'][k]} segitiga · {stats['tex'][k]} px · ganti di ≥{sw[k]} px", 300)
                    for k in ("lod0", "lod1", "lod2"))
    return (f"<h2>6. Rantai LOD (sumber {stats['tris']['src']:,} segitiga → bake normal/AO/mask/matid)</h2><div class='row'>{cards}"
            f"<div class='card'><table><tr><th>kategori</th><th>LOD0</th><th>LOD1</th><th>LOD2</th><th>tekstur</th></tr>{budgets}</table>"
            f"<div class='cap'>di bawah {sw['token']} px lebar layar → token SVG</div></div></div>")


def token_block(style):
    toks = "".join(f"<div class='card'><img src='../tank/token_mbt_{k}.svg' width='150'><div class='cap'>{k}</div></div>"
                   for k in style["team_examples"])
    return (f"<h2>7. Token zoom jauh (D-116)</h2><div class='row'>{toks}<div class='card' style='width:520px'><ul>"
            f"<li>{style['token']['style']}</li><li>simbol NATO lapis baja (elips) + laras pendek, angka = kekuatan, lencana = jumlah unit</li>"
            f"<li>token_mbt_mask.svg: isi putih untuk diwarnai shader/UI</li></ul></div></div>")


def style_sheet(style, stats):
    head = ("<h1>Gaya aset unit — realistis-militer, terbaca dari atas</h1><div class='sub'><span class='tag'>USULAN</span> "
            "D-157 · contoh: MBT generik era 2000–2040 · peta D-156 campuran · semua angka di tools/blender/unitkit/unit_style.json</div>")
    body = head + era_block(style) + mask_block(style) + rules_block(style) + wear_block(style) + rim_block(style)
    return page(1760, body + lod_block(style, stats) + token_block(style))


def simple(title, cards, width):
    return page(width, f"<h1>{title}</h1><div class='row' style='margin-top:12px'>{cards}</div>")


def main(stats_path, out_dir):
    style = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
    stats = json.loads(Path(stats_path).read_text(encoding="utf-8"))
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    (out / "style_sheet.html").write_text(style_sheet(style, stats), encoding="utf-8")
    views = {"front34": "depan 3/4", "side": "samping", "rear34": "belakang 3/4", "game": "kamera game (atas)"}
    turn = "".join(card(f"../shots/turn_{k}.png", f"LOD0 · {v}", 780) for k, v in views.items())
    (out / "turntable.html").write_text(simple(f"MBT generik — LOD0 ({stats['tris']['lod0']} segitiga), tanah netral", turn, 1740), encoding="utf-8")
    lods = "".join(card(f"../shots/lod_{k}.png", f"<b>{k.upper()}</b> · {stats['tris'][k]} segitiga · tekstur {stats['tex'][k]} px", 520)
                   for k in ("lod0", "lod1", "lod2"))
    far = "".join(card(f"../shots/lodfar_{k}.png", f"{k} dari jarak jauh", 520) for k in ("lod0", "lod1", "lod2"))
    (out / "lods.html").write_text(simple(f"Rantai LOD (sumber {stats['tris']['src']:,} segitiga)", lods + far, 1780), encoding="utf-8")
    teams = "".join(card(f"../shots/team_{k}.png", f"{k} {v['colour']}", 520) for k, v in style["team_examples"].items())
    (out / "teams.html").write_text(simple("Warna negara lewat slot mask (panel pengenal udara + plat taktis)", teams, 1780), encoding="utf-8")
    ctx = card("../shots/ctx_new.png", "BARU: realistis, LOD0 + bake, rim tipis, bayangan kontak", 1100)
    ctx += card("../shots/ctx_toy.png", "LAMA (war concept): kotak + piringan + outline tebal = mainan", 1100)
    (out / "context.html").write_text(simple("Dalam konteks peta D-156, kamera game dekat", ctx, 2360), encoding="utf-8")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
