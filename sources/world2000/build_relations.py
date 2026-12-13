import csv
import json
from pathlib import Path

ROOT = Path(__file__).parent
RAW = ROOT / "raw" / "relations" / "unga_voting"
CONFIG = ROOT / "relations"
OUT = ROOT / "normalized" / "relations_2000.json"


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def code_map():
    codes = {}
    with open(RAW / "ideal_points_1946-2025_fp.csv", encoding="utf-8") as handle:
        for row in csv.DictReader(handle):
            codes.setdefault(row["iso3c"], set()).add(int(row["ccode"]))
    return codes


def agreement():
    scores = {}
    with open(RAW / "unga_agreement_scores_2000.csv", encoding="utf-8") as handle:
        for row in csv.DictReader(handle):
            if row["agree"] and min(float(row["NVotesFP.x"] or 0), float(row["NVotesFP.y"] or 0)) >= 0:
                scores[(int(row["ccode1"]), int(row["ccode2"]))] = (float(row["agree"]), float(row["NVotesFP.x"] or 0), float(row["NVotesFP.y"] or 0))
    return scores


def code_means(scores):
    sums = {}
    for (left, _), hit in scores.items():
        total, count = sums.get(left, (0.0, 0))
        sums[left] = (total + hit[0], count + 1)
    return {code: total / count for code, (total, count) in sums.items()}


def mean_of(iso, codes, means):
    found = [means[c] for c in codes.get(iso, ()) if c in means]
    return found[0] if found else None


def unga_value(first, second, tables, cfg):
    codes, scores, means = tables
    best = None
    for left in codes.get(first, ()):
        for right in codes.get(second, ()):
            hit = scores.get((left, right))
            if hit and hit[1] >= cfg["minimumVotes"] and hit[2] >= cfg["minimumVotes"]:
                best = hit[0]
    if best is None:
        return None
    grand = sum(means.values()) / len(means)
    lift = cfg["outlierShare"] * ((grand - mean_of(first, codes, means)) + (grand - mean_of(second, codes, means)))
    return max(cfg["floor"], min(cfg["ceiling"], (best + lift - cfg["center"]) * cfg["gain"]))


def members_of(bloc, records):
    if "flag" in bloc:
        return {r["iso3"] for r in records if r["keanggotaan"].get(bloc["flag"]) is True}
    return set(bloc["members"])


def side(names, records):
    out = set()
    for name in names:
        if name.startswith("@"):
            out |= {r["iso3"] for r in records if r["keanggotaan"].get(name[1:]) is True}
        else:
            out.add(name)
    return out


def bloc_bonus(first, second, blocs, cap):
    total = sum(bonus for bonus, members in blocs if first in members and second in members)
    return min(total, cap)


def hostility(first, second, rows, cap):
    total = sum(p for p, left, right in rows if (first in left and second in right) or (first in right and second in left))
    return min(total, cap)


def main():
    cfg = read_json(CONFIG / "relations_config.json")
    records = read_json(OUT.parent / "countries_2000.json")["countries"]
    isos = sorted(r["iso3"] for r in records)
    codes, scores = code_map(), agreement()
    tables = (codes, scores, code_means(scores))
    blocs = [(b["bonus"], members_of(b, records)) for b in read_json(CONFIG / "blocs_2000.json")["blocs"]]
    hostile = [(h["penalty"], side(h["a"], records), side(h["b"], records)) for h in read_json(CONFIG / "hostilities_2000.json")["hostilities"]]
    pairs = {}
    unmatched = {iso for iso in isos if not any(c in tables[2] for c in codes.get(iso, ()))}
    for index, first in enumerate(isos):
        for second in isos[index + 1:]:
            base = unga_value(first, second, tables, cfg["unga"])
            value = (base or 0.0) + bloc_bonus(first, second, blocs, cfg["blocCap"]) - hostility(first, second, hostile, cfg["hostilityCap"])
            value = round(max(cfg["pairFloor"], min(cfg["pairCeiling"], value)), 3)
            if abs(value) >= cfg["dropBelow"]:
                pairs.setdefault(first.lower(), {})[second.lower()] = value
    note = "Symmetric start relation per country pair (iso3 lowercase, alphabetical holder first); missing pair = neutral. D-158."
    OUT.write_text(json.dumps({"note": note, "config": cfg, "no_unga_data": sorted(unmatched), "pairs": pairs}, indent=1), encoding="utf-8")
    print(sum(len(v) for v in pairs.values()), "pairs; no UN vote data:", sorted(unmatched))


if __name__ == "__main__":
    main()
