import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "tools" / "svg" / "data" / "unit_tokens"
CHANNELS = {"#FFFFFF": "#FF0000", "#16222E": "#0000FF", "#000000": "#00FF00"}
WIDTH, HEIGHT = 256, 174


def to_channels(svg):
    svg = re.sub(r"<text[^>]*>.*?</text>", "", svg)
    svg = re.sub(r"<circle[^>]*/>", "", svg)
    for source, target in CHANNELS.items():
        svg = svg.replace(source, target)
    return re.sub(r'width="\d+" height="\d+"', f'width="{WIDTH}" height="{HEIGHT}"', svg, count=1)


def wrap(svg):
    return (
        '<!DOCTYPE html><html><head><style>html,body{margin:0;background:#000;overflow:hidden}'
        "svg{display:block}</style></head><body>" + svg + "</body></html>"
    )


def main(out_dir):
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    for path in sorted(SOURCE.glob("*.svg")):
        (out / f"{path.stem}.html").write_text(wrap(to_channels(path.read_text())), encoding="utf-8")
        print(path.stem)


if __name__ == "__main__":
    main(sys.argv[1])
