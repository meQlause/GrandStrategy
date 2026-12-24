import json
import math
from pathlib import Path

RAW = Path("sources/world2000/raw/worldbank")
SOURCE = (
    "Real GDP 2000, World Bank NY.GDP.MKTP.CD (CC BY 4.0) via sources/world2000. "
    "TWN: IMF WEO. PRK and VAT: estimates, no official figure."
)
FALLBACK = {"TWN": 330.68, "PRK": 5.20, "VAT": 0.0178}


def gdp_billions(raw):
    entry = (raw.get("ekonomi") or {}).get("gdp_usd_current") or {}
    if raw["iso3"] in FALLBACK or not entry.get("value"):
        return FALLBACK[raw["iso3"]]
    return round(entry["value"] / 1e9, 4)


def write_dollars(raws, out_dir):
    table = {"note": SOURCE, "gdpBillionUsd2000": {raw["iso3"].lower(): gdp_billions(raw) for raw in raws}}
    (out_dir / "dollars.json").write_text(json.dumps(table, indent=2) + "\n", encoding="utf-8")


def series(name):
    rows = json.loads((RAW / (name + ".json")).read_text(encoding="utf-8"))
    rows = rows[1] if isinstance(rows, list) and len(rows) == 2 else rows
    found = {}
    for row in rows:
        if row.get("value") is not None:
            found.setdefault(row["countryiso3code"], {})[int(row["date"])] = row["value"]
    return found


def pace(incomes, usual, first, last):
    if first not in incomes or last not in incomes:
        return None
    own = math.log(incomes[last] / incomes[first]) / (last - first)
    return own - math.log(usual[last] / usual[first]) / (last - first)


def trends(tuning):
    ppp, people = series("NY.GDP.MKTP.PP.CD"), series("SP.POP.TOTL")
    incomes = {
        iso: {year: value / people[iso][year] for year, value in years.items() if year in people.get(iso, {})}
        for iso, years in ppp.items()
    }
    usual = incomes["USA"]
    found = {}
    for iso, own in incomes.items():
        parts = [(pace(own, usual, *span[:2]), span[2]) for span in tuning["spans"]]
        known = [(value, weight) for value, weight in parts if value is not None]
        if known:
            found[iso] = sum(v * w for v, w in known) / sum(w for _, w in known) + tuning["leaderGrowth"]
    return found


def write_growth(raws, tuning, out_dir):
    frontier, catch_up = tuning["frontier"], tuning["catchUp"]
    found = trends(tuning["trend"])
    income, momentum = {}, {}
    for raw in raws:
        iso = raw["iso3"]
        people = raw["demografi"]["population"]["value"]
        income[iso.lower()] = round(gdp_billions(raw) * 1e9 / people, 1)
        gap = math.log(frontier["incomePerCapita"] / income[iso.lower()])
        usual = frontier["yearlyGrowth"] + catch_up["rate"] * gap
        extra = found.get(iso, usual) - usual
        extra *= tuning["trend"]["keepUp"] if extra > 0.0 else tuning["trend"]["keepDown"]
        limit = tuning["trend"]["limit"]
        momentum[iso.lower()] = round(max(-limit, min(limit, extra)), 4)
    table = {key: tuning[key] for key in ("frontier", "catchUp", "policy", "shocks", "spills")}
    table["start"] = {"income": income, "momentum": momentum}
    (out_dir / "growth.json").write_text(json.dumps(table, indent=2) + "\n", encoding="utf-8")
