import json
import sys
from pathlib import Path

ROOT = Path(__file__).parent
FAR_APART = [("ben", "lva"), ("syr", "alb"), ("kwt", "syc"), ("tha", "fsm"), ("dnk", "kna"), ("prk", "mhl")]
DATA = ROOT.parents[1] / "data" / "world2000" / "countries.json"


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def country_pairs(edges):
    pairs = {tuple(sorted((edge[0][:3], edge[1][:3]))) for edge in edges}
    return {pair for pair in pairs if pair[0] != pair[1]}


def check_sources(borders, listed):
    expected = {tuple(key.split("-")) for key in listed["expectedDifference"]}
    known = {tuple(row[:2]) for row in listed["pairs"]}
    mapped = country_pairs(borders["land"])
    return [f"only on the map: {pair}" for pair in sorted(mapped - known)] + [f"missing on the map: {pair}" for pair in sorted(known - mapped - expected)]


def zones_of(provinces, country):
    return [zone for name, row in provinces.items() if name[:3] == country for zone in row.get("seaZones", [])]


def check_data(borders, countries):
    provinces = {row["id"]: row for country in countries for row in country["provinces"]}
    wanted = {frozenset(edge[:2]) for edge in borders["land"] + borders["ferries"]}
    found = {frozenset((name, other)) for name, row in provinces.items() for other in row["neighbours"]}
    faults = [f"neighbours differ: {sorted(edge)}" for edge in sorted(wanted ^ found, key=sorted)]
    faults += [f"one-way link: {name} {other}" for name, row in provinces.items() for other in row["neighbours"] if name not in provinces[other]["neighbours"]]
    faults += [f"sea zones differ: {name}" for name, row in provinces.items() if row.get("seaZones", []) != borders["provinces"][name]["seaZones"]]
    crossed = [f"{first} {second}" for first, second in FAR_APART if set(zones_of(provinces, first)) & set(zones_of(provinces, second))]
    return faults + [f"far apart, but on one sea: {pair}" for pair in crossed]


def main():
    borders = read_json(ROOT / "normalized" / "borders_2000.json")
    faults = check_sources(borders, read_json(ROOT / "borders" / "factbook_land_borders.json")) + check_data(borders, read_json(DATA))
    print("\n".join(faults) or f"OK: {len(country_pairs(borders['land']))} country pairs, {len(borders['provinces'])} provinces")
    return 1 if faults else 0


if __name__ == "__main__":
    sys.exit(main())
