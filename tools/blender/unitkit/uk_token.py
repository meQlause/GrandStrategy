import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent

FRAME = ('<rect x="3" y="3" width="90" height="58" rx="9" fill="{fill}" stroke="{stroke}" stroke-width="3"/>'
         '<rect x="12" y="15" width="42" height="34" rx="3" fill="none" stroke="{symbol}" stroke-width="3.5"/>'
         '<ellipse cx="33" cy="32" rx="13.5" ry="8.5" fill="none" stroke="{symbol}" stroke-width="3.5"/>'
         '<line x1="46.5" y1="32" x2="54" y2="32" stroke="{symbol}" stroke-width="3" stroke-linecap="round"/>')
STRENGTH = ('<text x="75" y="41" text-anchor="middle" font-family="Bahnschrift, Segoe UI, sans-serif" '
            'font-weight="700" font-size="24" fill="{symbol}">{value}</text>')
BADGE = ('<circle cx="88" cy="8" r="7.5" fill="{badge}" stroke="{stroke}" stroke-width="2"/>'
         '<text x="88" y="12" text-anchor="middle" font-family="Bahnschrift, Segoe UI, sans-serif" '
         'font-weight="700" font-size="11" fill="{stroke}">{count}</text>')


def token(fill, cfg, value, count):
    parts = {"fill": fill, "stroke": cfg["stroke"], "symbol": cfg["symbol"], "badge": cfg["badge_fill"],
             "value": value, "count": count}
    body = FRAME.format(**parts) + STRENGTH.format(**parts) + BADGE.format(**parts)
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-2 -2 100 68" width="200" height="136">{body}</svg>\n'


def main(out_dir):
    style = json.loads((HERE / "unit_style.json").read_text(encoding="utf-8"))
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    cfg = style["token"]
    for name, team in style["team_examples"].items():
        (out / f"token_mbt_{name}.svg").write_text(token(team["colour"], cfg, 24, 3), encoding="utf-8")
    (out / "token_mbt_mask.svg").write_text(token("#FFFFFF", {**cfg, "symbol": "#000000"}, 24, 3), encoding="utf-8")


if __name__ == "__main__":
    main(sys.argv[1])
