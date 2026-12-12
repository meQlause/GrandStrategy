import json
import re
import sys
import zlib
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OUT = HERE / "data" / "tech_list.json"


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))


def slug(text):
    return re.sub(r"[^a-z0-9]+", "_", text.lower()).strip("_")


def rows(path):
    branch = None
    for line in Path(path).read_text(encoding="utf-8").splitlines():
        head = re.match(r"### 3\.\d+ (.*)", line)
        if line.startswith("## "):
            branch = None
        if head:
            branch = head.group(1).strip()
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if branch and line.startswith("| ") and len(cells) >= 5 and cells[0] != "Teknologi" and not set(cells[0]) <= set("-: "):
            yield branch, cells


def first_rule(rules, text, fallback=None):
    for pattern, target in rules:
        if re.search(pattern, text, re.IGNORECASE):
            return target
    return fallback


def tier_of(era, years):
    year = int(re.search(r"\d{4}", era).group())
    return max(1, min(5, (year - 2000) // years + 1))


def variants_of(text):
    out = []
    for part in text.split(" / "):
        m = re.match(r"(.*?)\s*\((.*?)\)\s*$", part.strip())
        gain, _, loss = (m.group(2) if m else "").partition(";")
        out.append({"name": m.group(1) if m else part.strip(), "gain": gain.strip(), "loss": loss.strip()})
    return out


def placeholder(tech_id, name, tier, cfg):
    h = zlib.crc32(f"{tech_id}{name}".encode()) % 100 / 100
    lo = min(cfg["seed_base"] + cfg["seed_step"] * (tier - 1) + 0.1 * h, 0.8)
    return {"min": round(lo, 2), "max": round(min(lo + 0.12 + 0.12 * h, 1), 2)}


def axes_of(tech_id, text, tier, cfg, icons):
    out = []
    for name in text.split(" · "):
        sym = first_rule(icons["axis_rules"], name, "umum")
        out.append({"name": name, "sym": sym, **placeholder(tech_id, name, tier, cfg)})
    return out


def build(icons):
    cfg, by_name = icons["extract"], {b["name"]: k for k, b in icons["branches"].items()}
    techs, order = [], {}
    for file in cfg["files"]:
        for branch_name, c in rows(ROOT / "docs" / file):
            branch = by_name[branch_name]
            order[branch] = order.get(branch, 0) + 1
            tier, tid = tier_of(c[1], cfg["tier_years"]), slug(c[0])
            tech = {"id": tid, "name": c[0], "branch": branch, "order": order[branch], "tier": tier,
                    "axes": axes_of(tid, c[3], tier, cfg, icons), "variants": variants_of(c[4])}
            motif = first_rule(icons["subline_rules"].get(branch, []), c[0])
            techs.append({**tech, **({"subline": motif} if motif else {})})
    return techs


def main():
    icons = load(HERE / "data" / "tech_icons.json")
    techs = build(icons)
    ids = [t["id"] for t in techs]
    assert len(ids) == len(set(ids)), "duplicate tech id"
    OUT.write_text(json.dumps(techs, ensure_ascii=False, indent=1), encoding="utf-8")
    generic = sum(a["sym"] == "umum" for t in techs for a in t["axes"])
    bare = sum("subline" not in t for t in techs)
    print(f"ok: {len(techs)} techs, {generic} axis names generic, {bare} techs without motif")


if __name__ == "__main__":
    sys.exit(main())
