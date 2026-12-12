import csv
from collections import Counter
from pathlib import Path

out_dir = Path("out/world2000_2100")
csv_path = out_dir / "yearly.csv"
kronik_path = out_dir / "kronik.txt"

y0, y50, y100 = {}, {}, {}
war_years = Counter()
superpower_years = Counter()
max_temp = 0.0
max_sea = 0.0
max_ai = 0
agi_first = None
super_first = None
total_rows = 0

with csv_path.open(encoding="utf-8") as f:
    reader = csv.DictReader(f)
    for r in reader:
        total_rows += 1
        yr = r["year"]
        c = r["country"]
        if yr == "2000":
            y0[c] = r
        elif yr == "2050":
            y50[c] = r
        elif yr == "2100":
            y100[c] = r
        if r.get("at_war") == "1":
            war_years[c] += 1
        if r.get("status_kekuatan") == "adidaya":
            superpower_years[c] += 1
        t = float(r.get("suhu_global") or 0)
        s = float(r.get("muka_laut") or 0)
        ai = int(float(r.get("ai_level") or 0))
        if t > max_temp:
            max_temp = t
        if s > max_sea:
            max_sea = s
        if ai > max_ai:
            max_ai = ai
        if ai >= 4 and agi_first is None:
            agi_first = (yr, c)
        if ai >= 5 and super_first is None:
            super_first = (yr, c)

print(f"Total rows: {total_rows} | Alive 2000={len(y0)}, 2050={len(y50)}, 2100={len(y100)}")
print(f"Climate peak: +{max_temp:.2f}C, sea level +{max_sea:.2f}m | Max AI tier={max_ai} (AGI={agi_first}, Super={super_first})")
print("Top superpower years:", superpower_years.most_common(10))
print("\n=== TOP 15 POWERS IN 2050 ===")
for c in sorted(y50, key=lambda x: -float(y50[x]["skor_kekuatan"]))[:15]:
    r = y50[c]
    print(f"  {c:4} | score={float(r['skor_kekuatan']):.3f} ({r['status_kekuatan']:17}) | out={float(r['output']):9.0f} | stab={float(r['stabilitas']):.2f} | eld={float(r['rasio_lansia']):.2f} | prov={r['provinces_held']} | ai={r['ai_level']}")

print("\n=== TOP 15 POWERS IN 2100 ===")
for c in sorted(y100, key=lambda x: -float(y100[x]["skor_kekuatan"]))[:15]:
    r = y100[c]
    print(f"  {c:4} | score={float(r['skor_kekuatan']):.3f} ({r['status_kekuatan']:17}) | out={float(r['output']):9.0f} | stab={float(r['stabilitas']):.2f} | eld={float(r['rasio_lansia']):.2f} | prov={r['provinces_held']} | ai={r['ai_level']}")

print("\n=== KEY COUNTRIES TRACK (2000 -> 2050 -> 2100) ===")
for c in ["idn", "usa", "chn", "ind", "rus", "deu", "jpn", "bra", "nga", "gbr", "fra", "sau"]:
    s50 = f"out={float(y50[c]['output']):.0f} rank=#{y50[c]['peringkat']} ({y50[c]['status_kekuatan']})" if c in y50 else "ABSORBED"
    s100 = f"out={float(y100[c]['output']):.0f} rank=#{y100[c]['peringkat']} ({y100[c]['status_kekuatan']})" if c in y100 else "ABSORBED"
    print(f"  {c.upper():3} | 2050: {s50:42} | 2100: {s100}")

if kronik_path.exists():
    lines = kronik_path.read_text(encoding="utf-8").splitlines()
    print(f"\nKronik lines: {len(lines)}")
    for kw in ["perang saudara", "nuklir", "merdeka", "aliansi", "proksi", "krisis"]:
        cnt = sum(1 for ln in lines if kw in ln.lower())
        print(f"  '{kw}': {cnt}")
