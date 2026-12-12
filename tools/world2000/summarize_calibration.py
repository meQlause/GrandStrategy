import csv
import sys
from pathlib import Path

path = Path(sys.argv[1] if len(sys.argv) > 1 else "out/world2000_calibration/yearly.csv")
rows = list(csv.DictReader(path.open(encoding="utf-8")))
y0 = {r["country"]: r for r in rows if r["year"] == "2000"}
y25 = {r["country"]: r for r in rows if r["year"] == "2025"}

print("ISO | Pop 2000->2025   | Out 2025 | Stab 00->25 | Eld 00->25 | Score | Tier              | War | Prov")
for k in sorted(y25, key=lambda x: -float(y25[x]["skor_kekuatan"])):
    r0, r25 = y0[k], y25[k]
    war_y = sum(1 for r in rows if r["country"] == k and r["at_war"] == "1")
    print(
        f"{k:3} | {float(r0['pekerja']):7.0f}->{float(r25['pekerja']):7.0f} "
        f"| {float(r25['output']):8.0f} "
        f"| {float(r0['stabilitas']):.2f}->{float(r25['stabilitas']):.2f} "
        f"| {float(r0['rasio_lansia']):.2f}->{float(r25['rasio_lansia']):.2f} "
        f"| {float(r25['skor_kekuatan']):.3f} | {r25['status_kekuatan']:17} | {war_y:2d}y | {r25['provinces_held']}"
    )
missing = sorted(set(y0) - set(y25))
if missing:
    print("Conquered/absorbed before 2025:", ", ".join(missing))
