import argparse
import json
import math
import re
import shutil
from pathlib import Path

from dollar_table import write_dollars, write_growth
from economy_balance import Balance, level_table

SUBSET_ISO3 = [
    "USA", "CHN", "IND", "IDN", "RUS", "DEU", "JPN", "BRA",
    "NGA", "SAU", "ZAF", "GBR", "FRA", "KOR", "AUS", "TUR",
]

SEA_ZONES = ["atlantik", "pasifik", "hindia", "mediterania"]

SHARED_FILES = [
    "ai.json", "diplomacy.json", "events.json",
    "identity.json", "migration.json", "province-focus.json",
    "rankings.json", "recipes.json", "research.json", "stocks.json", "world.json",
]

REGION_MAP = {
    "USA": ("atlantik", "sedang", "dataran"),
    "CAN": ("atlantik", "tinggi", "hutan"),
    "MEX": ("pasifik", "sedang", "gunung"),
    "BRA": ("atlantik", "tropis", "hutan"),
    "ARG": ("atlantik", "sedang", "dataran"),
    "GBR": ("atlantik", "sedang", "dataran"),
    "FRA": ("atlantik", "sedang", "dataran"),
    "DEU": ("atlantik", "sedang", "dataran"),
    "ITA": ("mediterania", "sedang", "gunung"),
    "ESP": ("mediterania", "sedang", "gunung"),
    "RUS": ("pasifik", "tinggi", "hutan"),
    "TUR": ("mediterania", "sedang", "gunung"),
    "EGY": ("mediterania", "tropis", "dataran"),
    "SAU": ("hindia", "tropis", "dataran"),
    "IRN": ("hindia", "sedang", "gunung"),
    "NGA": ("atlantik", "tropis", "hutan"),
    "ZAF": ("hindia", "sedang", "dataran"),
    "IND": ("hindia", "tropis", "dataran"),
    "PAK": ("hindia", "sedang", "gunung"),
    "IDN": ("hindia", "tropis", "hutan"),
    "CHN": ("pasifik", "sedang", "dataran"),
    "JPN": ("pasifik", "sedang", "gunung"),
    "KOR": ("pasifik", "sedang", "gunung"),
    "AUS": ("pasifik", "sedang", "dataran"),
}


TUNING = Path(__file__).with_name("economy_tuning.json")
GROWTH = Path(__file__).with_name("growth_tuning.json")


def val(section, key, default):
    if not isinstance(section, dict):
        return default
    entry = section.get(key)
    if isinstance(entry, dict):
        v = entry.get("value")
        return default if v is None else float(v)
    return default if entry is None else float(entry)


def clamp(x, lo, hi):
    return max(lo, min(hi, x))


def slug(text):
    clean = re.sub(r"[^a-z0-9]+", "_", text.lower()).strip("_")
    return clean[:24] if len(clean) >= 3 else (clean + "_grp")


def region_traits(iso, mem):
    if iso in REGION_MAP:
        return REGION_MAP[iso]
    if mem.get("eu") or mem.get("nato") or mem.get("nafta") or mem.get("mercosur"):
        return ("atlantik", "sedang", "dataran")
    if mem.get("asean"):
        return ("hindia", "tropis", "hutan")
    if mem.get("arab_league") or mem.get("opec"):
        return ("mediterania", "tropis", "dataran")
    if mem.get("african_union_oau"):
        return ("hindia", "tropis", "hutan")
    if mem.get("cis"):
        return ("pasifik", "tinggi", "dataran")
    return ("pasifik", "sedang", "dataran")


def build_identity(raw_etnis, iso):
    eth = {}
    for item in (raw_etnis.get("ethnic_groups") or [])[:4]:
        name = item.get("name") or item.get("group") or ""
        pct = item.get("pct") or item.get("share") or 0
        if name and pct > 0:
            eth[slug(name)] = float(pct)
    if not eth:
        eth[iso.lower() + "_lokal"] = 1.0
    eth_sum = sum(eth.values())
    eth = {k: round(v / eth_sum, 4) for k, v in eth.items()}

    rel = {}
    for item in (raw_etnis.get("religions") or [])[:4]:
        name = (item.get("name") or item.get("group") or "").lower()
        pct = item.get("pct") or item.get("share") or 0
        if name and pct > 0:
            key = "sekuler" if any(w in name for w in ("none", "unaffil", "atheist", "agnostic", "secular")) else slug(name)
            rel[key] = rel.get(key, 0.0) + float(pct)
    if not rel:
        rel["sekuler"] = 0.25
        rel[iso.lower() + "_rel"] = 0.75
    rel_sum = sum(rel.values())
    rel = {k: round(v / rel_sum, 4) for k, v in rel.items()}
    return {"ethnicity": eth, "religion": rel}


def arah_from_gov(gov_cat):
    cat = (gov_cat or "").lower()
    if "parliamentary" in cat or "constitutional" in cat:
        return 0.20, "bebas"
    if "presidential" in cat or "republic" in cat:
        return 0.35, "sedang"
    if "monarchy" in cat or "authorit" in cat or "communist" in cat or "military" in cat:
        return 0.75, "ketat"
    return 0.45, "sedang"


def level_from_ratio(ratio, cuts, names):
    for cut, name in zip(cuts, names):
        if ratio < cut:
            return name
    return names[-1]


def convert_country(raw):
    iso = raw["iso3"].lower()
    dem = raw.get("demografi") or {}
    eko = raw.get("ekonomi") or {}
    keu = raw.get("keuangan_negara") or {}
    sda = raw.get("sumber_daya") or {}
    mil = raw.get("militer") or {}
    pol = raw.get("politik") or {}
    mem = raw.get("keanggotaan") or {}
    etn = raw.get("etnis_agama") or {}

    pop = val(dem, "population", 5_000_000)
    pekerja = round(clamp(pop / 30_000.0, 25.0, 50_000.0), 2)
    gdp_pc = val(eko, "gdp_per_capita_usd", 3500.0)
    prod = clamp(math.pow(max(gdp_pc, 250.0) / 5000.0, 0.42), 0.32, 2.8)

    agri_pct = clamp(val(eko, "agriculture_pct_gdp", 18.0) / 100.0, 0.02, 0.65)
    ind_pct = clamp(val(eko, "industry_pct_gdp", 28.0) / 100.0, 0.08, 0.65)
    fuel_pct = clamp(val(eko, "fuel_exports_pct_merchandise", 5.0) / 100.0, 0.0, 0.95)
    energy_pc = val(sda, "energy_use_kg_oe_per_capita", 1200.0)
    energy_factor = clamp(math.pow(max(energy_pc, 150.0) / 1800.0, 0.35) + fuel_pct * 1.4, 0.4, 3.0)

    mil_pct = clamp(val(mil, "military_expenditure_pct_gdp", 2.0), 0.2, 12.0)
    armed = val(mil, "armed_forces_personnel", pop * 0.004)
    troops = round(clamp(armed / 15_000.0, 1.0, 180.0), 2)
    nuke_raw = mil.get("nuclear_status_2000")
    nuke_val = nuke_raw.get("value", "") if isinstance(nuke_raw, dict) else (nuke_raw or "")
    is_nuke = str(nuke_val).lower() in (
        "declared", "undeclared", "weapon_state", "yes", "true"
    ) or iso in ("usa", "rus", "gbr", "fra", "chn", "ind", "pak", "isr")

    scale = pekerja / 3000.0
    econ_scale = scale * prod
    pabrik = round(max(12.0, 900.0 * econ_scale * (0.65 + ind_pct)), 2)
    pertanian = round(max(10.0, 850.0 * scale * (0.75 + agri_pct * 1.5)), 2)
    tambang = round(max(8.0, 420.0 * scale * energy_factor), 2)
    pembangkit = round(max(8.0, 340.0 * econ_scale * (0.7 + fuel_pct * 0.8)), 2)
    inv_modal = round(max(4.0, 75.0 * econ_scale), 2)

    mil_scale = clamp(econ_scale * (mil_pct / 2.2), 0.05, 8.0)
    tech_scale = clamp(econ_scale * (1.2 if gdp_pc > 12000 else 0.4), 0.05, 8.0)

    stocks = {
        "pekerja": pekerja,
        "pangan": round(max(30.0, pertanian * 2.2), 2),
        "mineral": round(max(120.0, tambang * 32.0), 2),
        "energi": round(max(120.0, pembangkit * 45.0 * (1.0 + fuel_pct)), 2),
        "modal": round(max(15.0, 280.0 * econ_scale), 2),
        "barang_industri": round(max(10.0, pabrik * 0.12), 2),
        "uang": round(max(40.0, 950.0 * econ_scale), 2),
        "pasukan": troops,
        "peralatan": round(max(2.0, troops * (2.6 if gdp_pc > 10000 else 1.5)), 2),
        "amunisi": round(max(10.0, troops * 10.0), 2),
        "bahan_bakar": round(max(10.0, troops * 10.0), 2),
        "armada": round(max(0.5, 16.0 * mil_scale), 2),
        "pesawat": round(max(0.5, 20.0 * mil_scale), 2),
        "pertahanan_udara": round(max(1.0, 26.0 * mil_scale), 2),
        "rudal": round(max(0.5, 14.0 * mil_scale), 2),
        "cip": round(max(0.2, 6.0 * tech_scale), 2),
        "komputasi": round(max(0.2, 4.0 * tech_scale), 2),
    }
    if is_nuke:
        stocks["hulu_ledak"] = round(clamp(8.0 * mil_scale, 2.0, 40.0), 2)

    capacity = {
        "pertanian": pertanian,
        "tambang": tambang,
        "pembangkit": pembangkit,
        "pabrik": pabrik,
        "investasi_modal": inv_modal,
        "amunisi": round(max(0.4, 7.0 * mil_scale), 2),
        "bahan_bakar": round(max(0.4, 7.0 * mil_scale), 2),
        "armada": round(max(0.2, 2.5 * mil_scale), 2),
        "pesawat": round(max(0.2, 2.5 * mil_scale), 2),
        "pertahanan_udara": round(max(0.3, 4.5 * mil_scale), 2),
        "rudal": round(max(0.2, 2.5 * mil_scale), 2),
        "pabrik_cip": round(max(0.2, 7.0 * tech_scale), 2),
        "pusat_data": round(max(0.2, 7.0 * tech_scale), 2),
    }
    if is_nuke:
        capacity["hulu_ledak"] = round(max(0.1, 0.4 * mil_scale), 2)

    y = val(dem, "age_0_14_pct", 28.0)
    w = val(dem, "age_15_64_pct", 63.0)
    e = val(dem, "age_65_plus_pct", 9.0)
    age_tot = max(1.0, y + w + e)
    age = {
        "young": round(y / age_tot, 4),
        "working": round(w / age_tot, 4),
        "elderly": round(e / age_tot, 4),
    }

    arah, liberty = arah_from_gov(pol.get("government_category"))
    stab = round(clamp(0.48 + (0.16 if gdp_pc > 10000 else 0.04) - (0.08 if arah > 0.65 else 0.0), 0.35, 0.78), 3)
    mid = round(clamp(0.14 + (0.18 if gdp_pc > 10000 else 0.06), 0.12, 0.34), 3)
    mil_g = round(clamp(0.08 + mil_pct * 0.015, 0.06, 0.22), 3)
    elite = 0.08
    worker = round(1.0 - mid - mil_g - elite, 3)

    sea, lat, terrain = region_traits(raw["iso3"], mem)
    ident = build_identity(etn, iso)
    prov_count = 3 if pop > 90_000_000 else (2 if pop > 18_000_000 else 1)
    provinces = []
    for idx in range(prov_count):
        pid = f"{iso}_p{idx + 1}"
        neigh = []
        if idx > 0:
            neigh.append(f"{iso}_p{idx}")
        if idx + 1 < prov_count:
            neigh.append(f"{iso}_p{idx + 2}")
        p = {
            "id": pid,
            "latitude": lat,
            "terrain": terrain,
            "populationShare": round(1.0 / prov_count, 4),
            "resourceShare": round(1.0 / prov_count, 4),
            "identity": ident,
            "neighbours": neigh,
        }
        if idx == 0:
            p["seaZone"] = sea
        provinces.append(p)

    debt_pct = clamp(val(keu, "gov_debt_pct_gdp", 50.0) / 100.0, 0.05, 1.8)
    debt = round(max(200.0, 9500.0 * econ_scale * (debt_pct / 0.55)), 1)
    mil_lvl = level_from_ratio(mil_pct, [1.5, 2.8, 4.5], ["rendah", "normal", "tinggi", "sangat_tinggi"])
    res_lvl = level_from_ratio(gdp_pc, [2500, 10000, 22000], ["rendah", "normal", "tinggi", "sangat_tinggi"])
    qual_std = level_from_ratio(gdp_pc, [4000, 15000], ["rendah", "sedang", "tinggi"])
    informal = round(clamp(0.48 - math.log10(max(gdp_pc, 300.0) / 300.0) * 0.18, 0.08, 0.55), 3)

    fin = {
        "debt": debt,
        "taxes": {
            "income": "normal" if gdp_pc > 8000 else "rendah",
            "consumption": "normal" if gdp_pc > 8000 else "rendah",
            "corporate": {"tambang": 0.30, "pabrik": 0.12},
        },
        "budget": {
            "kesejahteraan": "normal" if gdp_pc > 12000 else "rendah",
            "kesehatan": "normal" if gdp_pc > 10000 else "rendah",
            "pendidikan": "normal" if gdp_pc > 8000 else "rendah",
            "infrastruktur": "normal",
            "investasi": "normal",
            "militer": mil_lvl,
        },
        "military": {
            "mobilization": "normal" if mil_pct > 3.5 else "rendah",
            "quality": "unggul" if gdp_pc > 10000 else "massal",
        },
        "trade": {
            "tariff": {"pangan": "rendah", "barang_industri": "rendah" if gdp_pc > 8000 else "normal", "cip": "rendah"},
            "reserve": {"pangan": "sedang", "energi": "sedang", "mineral": "sedang", "cip": "sedang"},
        },
        "informal": informal,
        "immigration": "selektif" if gdp_pc > 10000 else "tertutup",
        "research": res_lvl,
        "bureaucracy": "tinggi" if gdp_pc > 15000 else ("normal" if gdp_pc > 3000 else "rendah"),
        "civilLiberty": liberty,
        "carbonTax": "tidak",
        "aiProgram": "rendah" if gdp_pc > 10000 else "sangat_rendah",
        "ubi": "tidak",
        "qualityStandard": qual_std,
    }

    country_obj = {
        "id": iso,
        "stocks": stocks,
        "capacity": capacity,
        "arahNegara": arah,
        "stability": stab,
        "ageStructure": age,
        "groups": {"pekerja": worker, "kelas_menengah": round(mid, 3), "elite_bisnis": elite, "militer": round(mil_g, 3)},
        "provinces": provinces,
    }
    return iso, country_obj, fin, sea, mem


ISLAND_ISO3 = {
    "AUS", "JPN", "GBR", "IDN", "NZL", "PHL", "MDG", "CUB", "ISL", "TWN", "LKA",
    "SGP", "IRL", "JAM", "BHS", "CYP", "MLT", "FJI", "MUS", "CPV", "COM", "MDV",
}

REAL_BORDERS = [
    ("chn", "rus"), ("chn", "ind"), ("deu", "fra"), ("usa", "can"), ("usa", "mex"),
    ("bra", "arg"), ("bra", "col"), ("bra", "per"), ("ind", "pak"), ("ind", "bgd"),
    ("rus", "ukr"), ("rus", "kaz"), ("rus", "pol"), ("tur", "irn"), ("tur", "irq"),
    ("tur", "syr"), ("sau", "irq"), ("sau", "yem"), ("sau", "jor"), ("nga", "cmr"),
    ("nga", "ner"), ("zaf", "bwa"), ("zaf", "nam"), ("zaf", "zwe"), ("fra", "esp"),
    ("fra", "ita"), ("fra", "bel"), ("deu", "pol"), ("deu", "aut"), ("deu", "nld"),
    ("kor", "prk"), ("egy", "sdn"), ("egy", "lby"), ("irn", "pak"), ("irn", "irq"),
]


def link_regional_neighbours(countries_list, sea_by_iso):
    by_id = {c["id"]: c for c in countries_list}
    linked = set()
    for a, b in REAL_BORDERS:
        if a in by_id and b in by_id:
            pa, pb = by_id[a]["provinces"][0], by_id[b]["provinces"][0]
            if pb["id"] not in pa["neighbours"]:
                pa["neighbours"].append(pb["id"])
            if pa["id"] not in pb["neighbours"]:
                pb["neighbours"].append(pa["id"])
            linked.add(a)
            linked.add(b)
    if len(countries_list) <= 30:
        return
    by_sea = {}
    for c in countries_list:
        if c["id"].upper() not in ISLAND_ISO3 and c["id"] not in linked:
            by_sea.setdefault(sea_by_iso[c["id"]], []).append(c)
    for group in by_sea.values():
        for i in range(0, len(group) - 1, 2):
            pa, pb = group[i]["provinces"][0], group[i + 1]["provinces"][0]
            pa["neighbours"].append(pb["id"])
            pb["neighbours"].append(pa["id"])


def build_scenario(raw_countries, base_data_dir, out_dir):
    out_dir.mkdir(parents=True, exist_ok=True)
    tuning = json.loads(TUNING.read_text(encoding="utf-8"))
    for name in SHARED_FILES:
        shutil.copy2(base_data_dir / name, out_dir / name)
    recipes = json.loads((base_data_dir / "recipes.json").read_text(encoding="utf-8"))
    for recipe in recipes:
        recipe["priority"] = tuning["priority"].get(recipe["id"], recipe.get("priority", 0))
    (out_dir / "recipes.json").write_text(json.dumps(recipes, indent=2), encoding="utf-8")
    research = json.loads((base_data_dir / "research.json").read_text(encoding="utf-8"))
    for branch in research["branches"]:
        for tier in branch["tiers"]:
            tier["threshold"] = tuning["thresholds"].get(tier.get("name"), tier["threshold"])
    (out_dir / "research.json").write_text(json.dumps(research, indent=2, ensure_ascii=False), encoding="utf-8")
    world = json.loads((base_data_dir / "world.json").read_text(encoding="utf-8"))
    world["capitalScaling"]["natural"] = ["pertanian", "tambang", "pembangkit"]
    world["capitalScaling"]["elasticity"] = tuning["capitalElasticity"]
    (out_dir / "world.json").write_text(json.dumps(world, indent=2), encoding="utf-8")

    countries = []
    fin_countries = {}
    sea_by_iso = {}
    for raw in raw_countries:
        iso, c_obj, f_obj, sea, _ = convert_country(raw)
        countries.append(c_obj)
        fin_countries[iso] = f_obj
        sea_by_iso[iso] = sea

    link_regional_neighbours(countries, sea_by_iso)
    shared = [json.loads((base_data_dir / name).read_text(encoding="utf-8")) for name in ("actors.json", "ai.json")]
    tuning.update(level_table(*shared))
    recipes = json.loads((base_data_dir / "recipes.json").read_text(encoding="utf-8"))
    balance = Balance(raw_countries, countries, fin_countries, recipes, tuning)
    balance.run()
    write_dollars(raw_countries, out_dir)
    write_growth(raw_countries, json.loads(GROWTH.read_text(encoding="utf-8")), out_dir)

    (out_dir / "countries.json").write_text(json.dumps(countries, indent=2), encoding="utf-8")

    fin_base = json.loads((base_data_dir / "finance.json").read_text(encoding="utf-8"))
    fin_base["countries"] = fin_countries
    fin_base["income"]["retainShare"] = tuning["retain"]
    fin_base["income"]["household"]["servicesShare"] = tuning["services"]
    fin_base["income"]["household"]["comfort"] = tuning["comfort"]
    fin_base["lender"]["trust"]["debtWeight"] = tuning["debtWeight"]
    fin_base["spending"]["purchases"] = {"stock": "barang_industri", "share": tuning["purchases"]}
    (out_dir / "finance.json").write_text(json.dumps(fin_base, indent=2), encoding="utf-8")

    act_base = json.loads((base_data_dir / "actors.json").read_text(encoding="utf-8"))
    levers = [lv for lv in act_base["policy"]["levers"] if not lv["id"].startswith("sanksi_")]
    for c in countries:
        iso = c["id"]
        levers.append({
            "id": f"sanksi_{iso}",
            "target": f"sanction:{iso}",
            "cost": 0.8,
            "delayed": False,
            "levels": [0, 1],
        })
    act_base["policy"]["levers"] = levers
    if len(countries) > 30:
        spot = next(i for i, lv in enumerate(levers) if lv["id"] == "pajak_konsumsi") + 1
        levers[spot:spot] = tuning["levers"]
        act_base["forecast"]["horizonYears"] = 3
        scale = act_base["forecast"]["scale"]
        scale["activeTrade"] = 2
        scale["activeCoastal"] = 2
        scale["maxCandidates"] = 18
        scale["turnBudget"] = 8
        scale["coarseShare"] = 0.5
        scale["coarseHorizonYears"] = 2
    (out_dir / "actors.json").write_text(json.dumps(act_base, indent=2), encoding="utf-8")

    trade_base = json.loads((base_data_dir / "trade.json").read_text(encoding="utf-8"))
    ids = {c["id"] for c in countries}
    write_relations(ids, out_dir)
    trade_base["relations"]["pairs"] = {}
    trade_base["response"] = tuning["response"]
    trade_base["reserve"]["cheapBelow"] = tuning["cheapBelow"]
    openness = {country["id"]: balance.openness(country) for country in countries}
    trade_base["exchange"] = dict(tuning["exchange"], offers=balance.offers(), openness=openness)
    (out_dir / "trade.json").write_text(json.dumps(trade_base, indent=2), encoding="utf-8")

    war_base = json.loads((base_data_dir / "war.json").read_text(encoding="utf-8"))
    war_base["naval"]["zones"] = SEA_ZONES
    for item in war_base["upkeep"]["items"]:
        item["moneyPerUnit"] = round(item["moneyPerUnit"] * tuning["upkeep"], 4)
        item["energyPerUnit"] = round(item["energyPerUnit"] * tuning["upkeep"], 4)
    (out_dir / "war.json").write_text(json.dumps(war_base, indent=2), encoding="utf-8")

    climate_base = json.loads((base_data_dir / "climate.json").read_text(encoding="utf-8"))
    total_power = sum(c["capacity"].get("pembangkit", 0.0) for c in countries)
    scale_factor = 1250.0 / max(1250.0, total_power)
    for k, v in list(climate_base.get("emissions", {}).items()):
        climate_base["emissions"][k] = round(v * scale_factor, 7)
    (out_dir / "climate.json").write_text(json.dumps(climate_base, indent=2), encoding="utf-8")


def write_relations(ids, out_dir):
    source = json.loads(Path("sources/world2000/normalized/relations_2000.json").read_text(encoding="utf-8"))
    pairs = {}
    for holder, row in source["pairs"].items():
        kept = {target: value for target, value in row.items() if holder in ids and target in ids}
        if kept:
            pairs[holder] = kept
    note = "D-158 start relations: UN vote agreement + alliances/memberships - hostilities; built by sources/world2000/build_relations.py"
    lines = [json.dumps(h) + ": " + json.dumps(r) for h, r in pairs.items()]
    text = '{\n  "note": ' + json.dumps(note) + ',\n  "pairs": {\n    ' + ",\n    ".join(lines) + "\n  }\n}\n"
    (out_dir / "relations.json").write_text(text, encoding="utf-8")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", default="sources/world2000/normalized/countries_2000.json")
    parser.add_argument("--base", default="data/proto3")
    parser.add_argument("--subset-out", default="data/world2000_subset")
    parser.add_argument("--full-out", default="data/world2000")
    args = parser.parse_args()

    raw_all = json.loads(Path(args.source).read_text(encoding="utf-8"))["countries"]
    base = Path(args.base)
    subset = [c for c in raw_all if c["iso3"] in SUBSET_ISO3]
    build_scenario(subset, base, Path(args.subset_out))
    build_scenario(raw_all, base, Path(args.full_out))
    print(f"Generated {len(subset)} countries -> {args.subset_out}")
    print(f"Generated {len(raw_all)} countries -> {args.full_out}")


if __name__ == "__main__":
    main()
