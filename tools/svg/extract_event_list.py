import json
import re
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent.parent
OUT = HERE / "event_list.json"
MIN_FIXED = 70


def blocks(text):
    cur = None
    for line in text.splitlines():
        head = re.match(r"### (\S+) (.+)", line)
        if line.startswith("## ") or line.startswith("# "):
            cur = None
        if head:
            cur = {"id": head.group(1), "name": head.group(2).strip(), "lines": []}
            yield cur
        elif cur is not None:
            cur["lines"].append(line)


def field(lines, key):
    for line in lines:
        found = re.search(rf"{key}:\s*(.*?)(?:\s+·\s+|$)", line)
        if found and line.lstrip().startswith("- "):
            return found.group(1).strip()
    return ""


def visual(lines):
    for line in lines:
        found = re.search(r"Visual:\s*(.*)", line)
        if found:
            return re.sub(r";?\s*peta:.*$", "", found.group(1)).strip()
    return ""


def contoh(lines):
    for line in lines:
        found = re.search(r"Contoh:\s*(.*)", line)
        if found:
            return found.group(1)[:300]
    return ""


def entry(block, category):
    family = bool(re.fullmatch(r"[A-Z]+F-\d+", block["id"]))
    kind = field(block["lines"], "Jenis") or ("procedural" if family else "")
    return {"id": re.sub(r"[^A-Za-z0-9_-]", "_", block["id"]), "name": block["name"], "category": category,
            "jenis": kind, "family": family or kind.startswith("procedural"), "cakupan": field(block["lines"], "Cakupan"),
            "visual": visual(block["lines"]) or contoh(block["lines"])}


def extract(path):
    category = re.sub(r"^12[a-z]-katalog-event-|\.md$", "", Path(path).name)
    return [entry(b, category) for b in list(blocks(Path(path).read_text(encoding="utf-8"))) if re.fullmatch(r"[A-Z]+F?-\d+", b["id"])]


def main():
    files = sorted((ROOT / "docs").glob("12[a-d]-katalog-event-*.md"))
    events = []
    for f in files:
        got = extract(f)
        fixed = sum(not e["family"] for e in got)
        print(f"{f.name}: {fixed} fixed, {len(got) - fixed} families" + ("" if fixed >= MIN_FIXED else "  INCOMPLETE"))
        events += got
    OUT.write_text(json.dumps(events, ensure_ascii=False, indent=1), encoding="utf-8")
    print(f"wrote {len(events)} events, files found: {len(files)}/4")


if __name__ == "__main__":
    sys.exit(main())
