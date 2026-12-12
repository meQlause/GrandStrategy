import datetime
import html
import json
import re
import time
import urllib.request
from pathlib import Path

ROOT = Path(__file__).parent
RAW = ROOT / "raw"
OUT = ROOT / "normalized"
TODAY = datetime.date.today().isoformat()
WB_URL = "https://api.worldbank.org/v2/country/all/indicator/{}?date=1995:2005&format=json&per_page=20000"
WB_META = "https://api.worldbank.org/v2/indicator/{}?format=json"
FB_URL = "https://archive.org/download/factbook2000/factbook/fields/{}.html"
WB_LICENCE = "CC BY 4.0 (World Bank Open Data; underlying provider may differ, see source field)"
FB_LICENCE = "Public domain (US government work; archive.org Public Domain Mark 1.0)"

COUNTRIES = """AFG|Afghanistan
ALB|Albania
DZA|Algeria|Algeria
AND|Andorra
AGO|Angola
ATG|Antigua and Barbuda
ARG|Argentina
ARM|Armenia
AUS|Australia
AUT|Austria
AZE|Azerbaijan
BHS|Bahamas|Bahamas, The
BHR|Bahrain
BGD|Bangladesh
BRB|Barbados
BLR|Belarus
BEL|Belgium
BLZ|Belize
BEN|Benin
BTN|Bhutan
BOL|Bolivia
BIH|Bosnia and Herzegovina
BWA|Botswana
BRA|Brazil
BRN|Brunei|Brunei
BGR|Bulgaria
BFA|Burkina Faso
BDI|Burundi
KHM|Cambodia
CMR|Cameroon
CAN|Canada
CPV|Cape Verde|Cape Verde
CAF|Central African Republic
TCD|Chad
CHL|Chile
CHN|China
COL|Colombia
COM|Comoros
COG|Congo (Republic)|Congo, Republic of the
COD|Congo (Democratic Republic)|Congo, Democratic Republic of the
CRI|Costa Rica
CIV|Cote d'Ivoire
HRV|Croatia
CUB|Cuba
CYP|Cyprus
CZE|Czech Republic|Czech Republic
DNK|Denmark
DJI|Djibouti
DMA|Dominica
DOM|Dominican Republic
ECU|Ecuador
EGY|Egypt
SLV|El Salvador
GNQ|Equatorial Guinea
ERI|Eritrea
EST|Estonia
ETH|Ethiopia
FJI|Fiji
FIN|Finland
FRA|France
GAB|Gabon
GMB|Gambia|Gambia, The
GEO|Georgia
DEU|Germany
GHA|Ghana
GRC|Greece
GRD|Grenada
GTM|Guatemala
GIN|Guinea
GNB|Guinea-Bissau
GUY|Guyana
HTI|Haiti
HND|Honduras
HUN|Hungary
ISL|Iceland
IND|India
IDN|Indonesia
IRN|Iran
IRQ|Iraq
IRL|Ireland
ISR|Israel
ITA|Italy
JAM|Jamaica
JPN|Japan
JOR|Jordan
KAZ|Kazakhstan
KEN|Kenya
KIR|Kiribati
PRK|North Korea|Korea, North
KOR|South Korea|Korea, South
KWT|Kuwait
KGZ|Kyrgyzstan
LAO|Laos
LVA|Latvia
LBN|Lebanon
LSO|Lesotho
LBR|Liberia
LBY|Libya
LIE|Liechtenstein
LTU|Lithuania
LUX|Luxembourg
MKD|Macedonia (FYROM)|Macedonia, The Former Yugoslav Republic of
MDG|Madagascar
MWI|Malawi
MYS|Malaysia
MDV|Maldives
MLI|Mali
MLT|Malta
MHL|Marshall Islands
MRT|Mauritania
MUS|Mauritius
MEX|Mexico
FSM|Micronesia|Micronesia, Federated States of
MDA|Moldova
MCO|Monaco
MNG|Mongolia
MAR|Morocco
MOZ|Mozambique
MMR|Myanmar (Burma)|Burma
NAM|Namibia
NRU|Nauru
NPL|Nepal
NLD|Netherlands
NZL|New Zealand
NIC|Nicaragua
NER|Niger
NGA|Nigeria
NOR|Norway
OMN|Oman
PAK|Pakistan
PLW|Palau
PAN|Panama
PNG|Papua New Guinea
PRY|Paraguay
PER|Peru
PHL|Philippines
POL|Poland
PRT|Portugal
QAT|Qatar
ROU|Romania
RUS|Russia|Russia
RWA|Rwanda
KNA|Saint Kitts and Nevis|Saint Kitts and Nevis
LCA|Saint Lucia|Saint Lucia
VCT|Saint Vincent and the Grenadines|Saint Vincent and the Grenadines
WSM|Samoa
SMR|San Marino
STP|Sao Tome and Principe
SAU|Saudi Arabia
SEN|Senegal
SYC|Seychelles
SLE|Sierra Leone
SGP|Singapore
SVK|Slovakia|Slovakia
SVN|Slovenia
SLB|Solomon Islands
SOM|Somalia
ZAF|South Africa
ESP|Spain
LKA|Sri Lanka
SDN|Sudan (undivided)|Sudan|SDN+SSD
SUR|Suriname
SWZ|Swaziland|Swaziland
SWE|Sweden
SYR|Syria|Syria
TJK|Tajikistan
THA|Thailand
TGO|Togo
TON|Tonga
TTO|Trinidad and Tobago
TUN|Tunisia
TUR|Turkey|Turkey
TKM|Turkmenistan
TUV|Tuvalu
UGA|Uganda
UKR|Ukraine
ARE|United Arab Emirates
GBR|United Kingdom
TZA|Tanzania
USA|United States
URY|Uruguay
UZB|Uzbekistan
VUT|Vanuatu
VEN|Venezuela
VNM|Vietnam|Vietnam
YEM|Yemen
YUG|FR Yugoslavia (Serbia and Montenegro)|Serbia and Montenegro|SRB+MNE+XKX
ZMB|Zambia
ZWE|Zimbabwe
CHE|Switzerland|Switzerland|CHE|non_member_state
VAT|Vatican City (Holy See)|Holy See (Vatican City)||non_member_state
TWN|Taiwan|Taiwan||de_facto_state"""

FIELDS = [
    ("demografi", "population", "SP.POP.TOTL", "sum", 2, "population"),
    ("demografi", "urban_share_pct", "SP.URB.TOTL.IN.ZS", "pop", 2, None),
    ("demografi", "age_0_14_pct", "SP.POP.0014.TO.ZS", "pop", 2, "age_0_14"),
    ("demografi", "age_15_64_pct", "SP.POP.1564.TO.ZS", "pop", 2, "age_15_64"),
    ("demografi", "age_65_plus_pct", "SP.POP.65UP.TO.ZS", "pop", 2, "age_65_plus"),
    ("demografi", "life_expectancy_years", "SP.DYN.LE00.IN", "pop", 2, "life_expectancy"),
    ("demografi", "fertility_rate", "SP.DYN.TFRT.IN", "pop", 2, "fertility"),
    ("demografi", "literacy_adult_pct", "SE.ADT.LITR.ZS", "pop", 6, "literacy"),
    ("demografi", "secondary_enrolment_gross_pct", "SE.SEC.ENRR", "pop", 3, None),
    ("ekonomi", "gdp_usd_current", "NY.GDP.MKTP.CD", "sum", 2, None),
    ("ekonomi", "gdp_ppp_intl_usd", "NY.GDP.MKTP.PP.CD", "sum", 2, "gdp_ppp"),
    ("ekonomi", "agriculture_pct_gdp", "NV.AGR.TOTL.ZS", "gdp", 2, "sector_agriculture"),
    ("ekonomi", "industry_pct_gdp", "NV.IND.TOTL.ZS", "gdp", 2, "sector_industry"),
    ("ekonomi", "services_pct_gdp", "NV.SRV.TOTL.ZS", "gdp", 2, "sector_services"),
    ("ekonomi", "unemployment_pct", "SL.UEM.TOTL.ZS", "pop", 2, "unemployment"),
    ("ekonomi", "inflation_cpi_pct", "FP.CPI.TOTL.ZG", "pop", 2, None),
    ("ekonomi", "trade_pct_gdp", "NE.TRD.GNFS.ZS", "gdp", 2, None),
    ("ekonomi", "exports_usd", "NE.EXP.GNFS.CD", "sum", 2, None),
    ("ekonomi", "imports_usd", "NE.IMP.GNFS.CD", "sum", 2, None),
    ("ekonomi", "fuel_exports_pct_merchandise", "TX.VAL.FUEL.ZS.UN", "gdp", 3, None),
    ("keuangan_negara", "gov_revenue_pct_gdp", "GC.REV.XGRT.GD.ZS", "gdp", 3, None),
    ("keuangan_negara", "gov_expenditure_pct_gdp", "GC.XPN.TOTL.GD.ZS", "gdp", 3, None),
    ("keuangan_negara", "gov_debt_pct_gdp", "GC.DOD.TOTL.GD.ZS", "gdp", 3, None),
    ("keuangan_negara", "gov_revenue_usd_cia", None, "sum", 2, "budget_revenue"),
    ("keuangan_negara", "gov_expenditure_usd_cia", None, "sum", 2, "budget_expenditure"),
    ("sumber_daya", "land_area_km2", "AG.LND.TOTL.K2", "sum", 3, None),
    ("sumber_daya", "arable_land_pct", "AG.LND.ARBL.ZS", "area", 3, "arable"),
    ("sumber_daya", "energy_use_kg_oe_per_capita", "EG.USE.PCAP.KG.OE", "pop", 3, None),
    ("sumber_daya", "renewable_water_internal_bcm", "ER.H2O.INTR.K3", "sum", 20, None),
    ("sumber_daya", "electricity_production_kwh_cia", None, "sum", 3, "electricity"),
    ("militer", "military_expenditure_pct_gdp", "MS.MIL.XPND.GD.ZS", "gdp", 2, "mil_pct"),
    ("militer", "military_expenditure_usd", "MS.MIL.XPND.CD", "sum", 2, "mil_usd"),
    ("militer", "armed_forces_personnel", "MS.MIL.TOTL.P1", "sum", 2, None),
]
WEIGHT_CODE = {"pop": "SP.POP.TOTL", "gdp": "NY.GDP.MKTP.CD", "area": "AG.LND.TOTL.K2"}
FB_FIELDS = [
    "government_type", "executive_branch", "ethnic_groups", "religions", "natural_resources",
    "international_organization_participation", "population", "age_structure", "literacy", "land_use",
    "military_expenditures_-_dollar_figure", "military_expenditures_-_percent_of_gdp", "gdp",
    "gdp_-_composition_by_sector", "unemployment_rate", "life_expectancy_at_birth",
    "total_fertility_rate", "budget", "electricity_-_production",
]

NUCLEAR = {
    "USA": "nws_npt", "RUS": "nws_npt", "GBR": "nws_npt", "FRA": "nws_npt", "CHN": "nws_npt",
    "IND": "tested_1998_outside_npt", "PAK": "tested_1998_outside_npt",
    "ISR": "undeclared_widely_assumed", "PRK": "suspected_program_frozen_agreed_framework",
    "UKR": "denuclearised_1996", "BLR": "denuclearised_1996", "KAZ": "denuclearised_1995",
    "ZAF": "dismantled_1991_npt",
}
UNSC = {"USA", "GBR", "FRA", "RUS", "CHN"}
NAFTA = {"USA", "CAN", "MEX"}
ORGS = {"un": "UN", "eu": "EU", "nato": "NATO", "asean": "ASEAN", "opec": "OPEC",
        "african_union_oau": "OAU", "arab_league": "AL", "commonwealth": "C", "cis": "CIS",
        "mercosur": "Mercosur"}

DEPENDENCIES = {
    "ABW": "NLD", "ASM": "USA", "BMU": "GBR", "CHI": "GBR", "CUW": "NLD", "CYM": "GBR",
    "FRO": "DNK", "GIB": "GBR", "GRL": "DNK", "GUM": "USA", "IMN": "GBR", "MNP": "USA",
    "NCL": "FRA", "PRI": "USA", "PYF": "FRA", "SXM": "NLD", "TCA": "GBR", "VGB": "GBR",
    "VIR": "USA", "MAF": "FRA", "HKG": "CHN", "MAC": "CHN", "PSE": None,
}

CATEGORY_RULES = [
    ("no functioning|anarchy|no central government", "failed_state"),
    ("communist", "communist_state"),
    ("military|junta", "military_regime"),
    ("theocra|islamic republic|islamic state", "theocratic_republic"),
    ("absolute monarch|sultanate|emirate", "absolute_monarchy"),
    ("constitutional monarchy|monarchy", "constitutional_monarchy"),
    ("federal republic|federation", "federal_republic"),
    ("parliamentary", "parliamentary_republic"),
    ("republic", "republic"),
    ("dictatorship|authoritarian|one-party|single-party", "authoritarian"),
]


def download(url, path, licence, citation, extra=None):
    path.parent.mkdir(parents=True, exist_ok=True)
    if path.exists() and path.with_name(path.name + ".source.json").exists():
        return
    req = urllib.request.Request(url, headers={"User-Agent": "dataset-fetch/1.0"})
    for attempt in range(0 if path.exists() else 4):
        try:
            with urllib.request.urlopen(req, timeout=180) as r:
                path.write_bytes(r.read())
            break
        except OSError:
            if attempt == 3:
                raise
            time.sleep(5)
    meta = {"url": url, "retrieved": TODAY, "licence": licence, "citation": citation}
    meta.update(extra or {})
    path.with_name(path.name + ".source.json").write_text(json.dumps(meta, indent=2), encoding="utf-8")


def wb_provider(code):
    req = urllib.request.Request(WB_META.format(code), headers={"User-Agent": "dataset-fetch/1.0"})
    with urllib.request.urlopen(req, timeout=60) as r:
        info = json.load(r)[1][0]
    return {"name": info["name"], "provider": info.get("sourceOrganization", "")}


def fetch_all():
    for _, _, code, _, _, _ in FIELDS:
        if code:
            path = RAW / "worldbank" / (code + ".json")
            fresh = not path.exists()
            download(WB_URL.format(code), path, WB_LICENCE,
                     "World Bank, World Development Indicators, indicator " + code)
            if fresh:
                add_provider(path, code)
    for name in FB_FIELDS:
        download(FB_URL.format(name), RAW / "factbook2000" / (name + ".html"), FB_LICENCE,
                 "CIA, The World Factbook 2000, field: " + name + " (archive.org item factbook2000)")


def add_provider(path, code):
    sp = path.with_name(path.name + ".source.json")
    meta = json.loads(sp.read_text(encoding="utf-8"))
    meta.update(wb_provider(code))
    sp.write_text(json.dumps(meta, indent=2), encoding="utf-8")


def load_wb(code):
    rows = json.loads((RAW / "worldbank" / (code + ".json")).read_text(encoding="utf-8"))[1] or []
    out = {}
    for r in rows:
        if r["value"] is not None and r["countryiso3code"]:
            out.setdefault(r["countryiso3code"], {})[int(r["date"])] = r["value"]
    return out


def load_fb(name):
    text = (RAW / "factbook2000" / (name + ".html")).read_text(encoding="latin-1")
    out = {}
    for m in re.finditer(r"<p><b>(.*?):</b>(.*?)(?=<p><b>|<hr|</body)", text, re.S | re.I):
        body = re.sub(r"<[^>]+>", "", m.group(2)).split("[Field Listing]")[0]
        out[html.unescape(m.group(1)).strip()] = html.unescape(body).strip()
    return out


def num(s):
    m = re.search(r"-?\d[\d,]*\.?\d*", s)
    return float(m.group().replace(",", "")) if m else None


def money(s):
    m = re.search(r"\$\s*([\d.,]+)\s*(trillion|billion|million|thousand)?", s)
    if not m or not re.match(r"\d", m.group(1)):
        return None
    scale = {"trillion": 1e12, "billion": 1e9, "million": 1e6, "thousand": 1e3, None: 1}[m.group(2)]
    return float(m.group(1).replace(",", "")) * scale


def pct_after(label):
    return lambda t: grab(rf"{label}:?\s*([\d.]+)%", t)


def grab(pattern, t):
    m = re.search(pattern, t, re.I)
    return float(m.group(1).replace(",", "")) if m else None


def kwh(t):
    m = re.search(r"([\d.,]+)\s*(billion|million)?\s*kWh", t)
    if not m:
        return None
    return float(m.group(1).replace(",", "")) * {"billion": 1e9, "million": 1e6, None: 1}[m.group(2)]


PARSERS = {
    "population": ("population", lambda t: num(t.split("\n")[0])),
    "age_0_14": ("age_structure", pct_after(r"0-14 years")),
    "age_15_64": ("age_structure", pct_after(r"15-64 years")),
    "age_65_plus": ("age_structure", pct_after(r"65 years and over")),
    "life_expectancy": ("life_expectancy_at_birth", lambda t: grab(r"total population:\s*([\d.]+)\s*years", t)),
    "fertility": ("total_fertility_rate", lambda t: grab(r"([\d.]+)\s*children", t)),
    "literacy": ("literacy", pct_after(r"total population")),
    "gdp_ppp": ("gdp", lambda t: money(t.split("purchasing power parity -")[-1])),
    "sector_agriculture": ("gdp_-_composition_by_sector", pct_after("agriculture")),
    "sector_industry": ("gdp_-_composition_by_sector", pct_after("industry")),
    "sector_services": ("gdp_-_composition_by_sector", pct_after("services")),
    "unemployment": ("unemployment_rate", lambda t: grab(r"^([\d.]+)%(?!\s*-)", t)),
    "budget_revenue": ("budget", lambda t: money(t.split("expenditures:")[0])),
    "budget_expenditure": ("budget", lambda t: money(t.split("expenditures:")[-1]) if "expenditures:" in t else None),
    "arable": ("land_use", pct_after("arable land")),
    "electricity": ("electricity_-_production", kwh),
    "mil_pct": ("military_expenditures_-_percent_of_gdp", lambda t: grab(r"^([\d.]+)%", t)),
    "mil_usd": ("military_expenditures_-_dollar_figure", money),
}


def cia_year(text):
    years = re.findall(r"(?:FY)?((?:19|20)\d\d)", text)
    return int(years[-1]) if years else 2000


def parse_countries():
    rows = []
    for line in COUNTRIES.splitlines():
        p = line.split("|") + [""] * 5
        iso, name = p[0], p[1]
        rows.append({"iso3": iso, "name": name, "fb": p[2] or name, "wb": (p[3] or iso).split("+") if p[3] != "" or iso not in ("VAT", "TWN") else [], "status": p[4] or "un_member"})
    return rows


def pick(cands, window):
    ok = [c for c in cands if abs(c[0] - 2000) <= window]
    return min(ok, key=lambda c: (abs(c[0] - 2000), c[0] > 2000, c[1])) if ok else None


def wb_cands(wb, code, iso):
    return [(y, 0, v, "wb:" + code) for y, v in wb.get(code, {}).get(iso, {}).items()]


def cia_cands(fb, key, name):
    if key is None or name not in fb.get(PARSERS[key][0], {}):
        return []
    text = fb[PARSERS[key][0]][name]
    if re.search(r"Serbia -|Sudan -", text):
        return []
    v = PARSERS[key][1](text)
    return [] if v is None else [(cia_year(text), 1, v, "cia2000:" + PARSERS[key][0])]


def weight(wb, kind, iso):
    best = pick(wb_cands(wb, WEIGHT_CODE[kind], iso), 5)
    return best[2] if best else None


def single(spec, c, wb, fb):
    _, _, code, _, window, key = spec
    cands = []
    if code:
        cands += wb_cands(wb, code, c["wb"][0]) if c["wb"] else []
    cands += cia_cands(fb, key, c["fb"])
    best = pick(cands, window)
    if not best:
        return None
    flags = ["nearest_year"] if best[0] != 2000 else []
    return {"value": clean(best[2]), "year": best[0], "source": best[3], "flags": flags}


def aggregate(spec, c, wb):
    _, _, code, agg, window, _ = spec
    parts = []
    for iso in c["wb"]:
        best = pick(wb_cands(wb, code, iso), window) if code else None
        w = weight(wb, agg, iso) if agg != "sum" else 1
        parts.append((iso, best, w))
    got = [p for p in parts if p[1] and p[2]]
    if not got:
        return None
    missing = [p[0] for p in parts if p not in got]
    if agg == "sum":
        value = sum(p[1][2] for p in got)
    else:
        value = sum(p[1][2] * p[2] for p in got) / sum(p[2] for p in got)
    flags = ["aggregate:" + "+".join(c["wb"])]
    if missing:
        flags.append("partial_components:" + "+".join(missing))
    year = got[0][1][0]
    if year != 2000:
        flags.append("nearest_year")
    return {"value": clean(value), "year": year, "source": got[0][1][3], "flags": flags}


def clean(v):
    return int(v) if float(v).is_integer() else round(v, 4)


def field_value(spec, c, wb, fb):
    if len(c["wb"]) > 1 and spec[2]:
        return aggregate(spec, c, wb)
    return single(spec, c, wb, fb)


def derive_gdp_pc(rec):
    gdp, pop = rec["ekonomi"].get("gdp_usd_current"), rec["demografi"].get("population")
    if gdp and pop:
        return {"value": clean(gdp["value"] / pop["value"]), "year": gdp["year"], "source": "derived:gdp_usd_current/population", "flags": []}
    return None


def category(text):
    low = (text or "").lower()
    for pattern, name in CATEGORY_RULES:
        if re.search(pattern, low):
            return name
    return "other" if low and low != "na" else None


def lead_names(text, label):
    m = re.search(label + r":\s*\n?(.*)", text or "")
    if not m:
        return None
    line = re.split(r"\s*\(|;|\bnote\b", m.group(1))[0].strip(" -")
    return line or None


def shares(text):
    if not text or text.strip().upper().startswith("NA"):
        return []
    body = re.sub(r"\((?:19|20)\d\d[^)]*\)|\([^)]*est\.[^)]*\)", "", text)
    found = re.findall(r"([A-Za-z][^,;%\d()]*?)\s*(\d+(?:\.\d+)?)\s*%", body)
    return [{"group": g.strip(" :-"), "share_pct": float(s)} for g, s in found if g.strip(" :-")]


def tags(text):
    if not text or text.strip().upper() == "NA":
        return []
    return [t.strip(" .") for t in re.split(r"[,;]", re.sub(r"\([^)]*\)", "", text)) if t.strip(" .")]


def membership(fb, c):
    tokens = {}
    for tok in fb["international_organization_participation"].get(c["fb"], "").replace("\n", " ").split(","):
        m = re.match(r"\s*([^()]+?)\s*(\(.*\))?\s*$", tok)
        if m:
            tokens[m.group(1)] = "limited" if m.group(2) else True
    out = {k: tokens.get(v, False) for k, v in ORGS.items()}
    if c["iso3"] in ("YUG", "TUV"):
        out["un"] = True
    out["unsc_permanent"] = c["iso3"] in UNSC
    out["nafta"] = c["iso3"] in NAFTA
    return out


def build_record(c, wb, fb):
    rec = {"iso3": c["iso3"], "name": c["name"], "sovereign_status_2000": c["status"], "demografi": {}, "ekonomi": {}, "keuangan_negara": {}, "sumber_daya": {}, "militer": {}}
    for spec in FIELDS:
        rec[spec[0]][spec[1]] = field_value(spec, c, wb, fb)
    rec["ekonomi"]["gdp_per_capita_usd"] = derive_gdp_pc(rec)
    rec["sumber_daya"]["natural_resources_cia"] = tags(fb["natural_resources"].get(c["fb"]))
    rec["militer"]["nuclear_status_2000"] = NUCLEAR.get(c["iso3"], "none")
    gov = fb["government_type"].get(c["fb"])
    exe = fb["executive_branch"].get(c["fb"])
    rec["politik"] = {"reference_only_d18_usulan": True, "government_type_text": gov, "government_category": category(gov), "chief_of_state": lead_names(exe, "chief of state"), "head_of_government": lead_names(exe, "head of government"), "source": "cia2000"}
    rec["keanggotaan"] = membership(fb, c)
    rec["etnis_agama"] = {"ethnic_groups": shares(fb["ethnic_groups"].get(c["fb"])), "ethnic_groups_text": fb["ethnic_groups"].get(c["fb"]), "religions": shares(fb["religions"].get(c["fb"])), "religions_text": fb["religions"].get(c["fb"]), "source": "cia2000"}
    return rec


def regions():
    wbn = {r["iso3"] for r in parse_countries()}
    return {
        "note": "Mapping from modern codes to the entities of 2000; the map agent must use the same ids.",
        "merged_into_2000_entity": {
            "SRB": "YUG", "MNE": "YUG", "XKX": "YUG (Kosovo under UNMIK administration, formally Serbia)", "SSD": "SDN",
        },
        "not_sovereign_2000": {
            "TLS": "East Timor: UN Transitional Administration (UNTAET) from Oct 1999, independent 2002; no country record, not part of IDN data.",
            "PSE": "West Bank and Gaza: Palestinian Authority autonomy under Oslo, not a sovereign state.",
            "HKG": "Special Administrative Region of CHN since 1997.",
            "MAC": "Special Administrative Region of CHN since 1999.",
        },
        "renamed_since_2000": {"MKD": "FYROM then", "SWZ": "Swaziland", "CZE": "Czech Republic", "MMR": "Burma/Myanmar", "CPV": "Cape Verde", "TUR": "Turkey"},
        "dependencies_map_to_sovereign": {k: v for k, v in DEPENDENCIES.items() if v},
        "yugoslavia_note": "ISO 3166 code in 2000 was YUG (FR Yugoslavia); SCG only from 2003. Serbia + Montenegro + Kosovo summed in additive fields, weighted means for ratios.",
        "sudan_note": "WB SDN is post-2011 Sudan only; SSD added back to form undivided Sudan.",
        "included_non_un_entities": ["CHE", "VAT", "TWN"],
        "un_admission_2000": {"TUV": "2000-09-05", "YUG": "2000-11-01"},
        "entities_in_dataset": sorted(wbn),
    }


def coverage(records):
    fields = {}
    for group in ("demografi", "ekonomi", "keuangan_negara", "sumber_daya", "militer"):
        for f in records[0][group]:
            vals = [r[group][f] for r in records]
            filled = [v for v in vals if v]
            srcs = {}
            for v in filled:
                key = v["source"].split(":")[0] if isinstance(v, dict) else "static_fact_list"
                srcs[key] = srcs.get(key, 0) + 1
            fields[group + "." + f] = {
                "filled": len(filled), "of": len(records),
                "by_source": srcs,
                "nearest_year": sum(1 for v in filled if isinstance(v, dict) and "nearest_year" in v["flags"]),
                "gap_iso3": [r["iso3"] for r, v in zip(records, vals) if not v] if f != "natural_resources_cia" else [],
            }
    fields.pop("sumber_daya.natural_resources_cia", None)
    return fields


def sums(records):
    def total(group, f):
        return sum(r[group][f]["value"] for r in records if r[group][f])
    return {"world_population_sum": total("demografi", "population"), "world_gdp_usd_sum": total("ekonomi", "gdp_usd_current")}


def sanity(records, wb):
    by = {r["iso3"]: r for r in records}
    top = sorted((r for r in records if r["ekonomi"]["gdp_usd_current"]), key=lambda r: -r["ekonomi"]["gdp_usd_current"]["value"])[:10]
    out = sums(records)
    out["wb_world_population_2000"] = wb["SP.POP.TOTL"]["WLD"][2000]
    out["wb_world_gdp_usd_2000"] = wb["NY.GDP.MKTP.CD"]["WLD"][2000]
    out["top10_gdp"] = [(r["iso3"], round(r["ekonomi"]["gdp_usd_current"]["value"] / 1e12, 3)) for r in top]
    out["populations"] = {k: by[k]["demografi"]["population"]["value"] for k in ("USA", "CHN", "IND", "IDN")}
    out["membership_counts"] = {k: sum(1 for r in records if r["keanggotaan"][k] is True) for k in list(ORGS) + ["unsc_permanent", "nafta"]}
    out["records"] = len(records)
    out["un_members_2000"] = sum(1 for r in records if r["sovereign_status_2000"] == "un_member")
    return out


def source_list():
    items = []
    for sp in sorted(RAW.rglob("*.source.json")):
        items.append(json.loads(sp.read_text(encoding="utf-8")) | {"file": str(sp.relative_to(ROOT))[:-12]})
    return items


def main():
    fetch_all()
    wb = {code: load_wb(code) for _, _, code, _, _, _ in FIELDS if code}
    fb = {name: load_fb(name) for name in FB_FIELDS}
    records = [build_record(c, wb, fb) for c in parse_countries()]
    OUT.mkdir(parents=True, exist_ok=True)
    write(OUT / "countries_2000.json", {"as_of": "2000", "generated": TODAY, "countries": records})
    write(OUT / "regions_2000.json", regions())
    write(OUT / "coverage.json", {"generated": TODAY, "fields": coverage(records), "sanity": sanity(records, wb), "sources": source_list(), "known_gaps": GAPS})
    print(json.dumps(sanity(records, wb), indent=1))


def write(path, data):
    path.write_text(json.dumps(data, indent=1, ensure_ascii=False), encoding="utf-8")


GAPS = [
    "oil, gas, coal production volumes: no permissive 2000 source found; only CIA natural_resources tags and WB fuel export share",
    "government debt: WB central-government debt sparse for 2000; CIA 2000 has external debt only (not used)",
    "ethnic/religious shares: CIA 2000 text, parsed heuristically, raw text kept",
    "heads of state/government: CIA 2000 chief of state text, reference only (D-18 is USULAN)",
    "Kosovo (XKX) and South Sudan (SSD) have little 2000 data in WB: FR Yugoslavia and Sudan sums flag partial_components",
    "Taiwan and Vatican are not in WB: only CIA 2000 values; GDP, trade, military mostly null",
    "armed forces (IISS) and military spending (SIPRI) are redistributed by World Bank under CC BY 4.0; provider terms noted in source.json",
]

if __name__ == "__main__":
    main()
