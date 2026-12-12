import copy
import json
import pathlib
import sys


def main():
    if len(sys.argv) != 3:
        raise SystemExit("usage: generate_fixture.py <country-count> <output-dir>")
    count = int(sys.argv[1])
    if count < 3 or count > 190:
        raise SystemExit("country count must be between 3 and 190")
    root = pathlib.Path(__file__).resolve().parents[2]
    output = pathlib.Path(sys.argv[2]).resolve()
    output.mkdir(parents=True, exist_ok=True)
    countries = json.loads((root / "data" / "proto3" / "countries.json").read_text(encoding="utf-8"))
    templates = [copy.deepcopy(item) for item in countries]
    generated = []
    for index in range(count):
        source_index = index % len(templates)
        country = copy.deepcopy(templates[source_index])
        country["id"] = f"fixture_{index + 1:03d}"
        for province_index, province in enumerate(country["provinces"]):
            province["id"] = f"{country['id']}_p{province_index + 1:02d}"
            province["neighbours"] = []
        if index % 5 != 0:
            previous_index = index - 1
            next_index = index + 1
            if previous_index >= 0 and previous_index % 5 != 0:
                country["provinces"][0]["neighbours"].append(f"fixture_{previous_index + 1:03d}_p01")
            if next_index < count and next_index % 5 != 0:
                country["provinces"][0]["neighbours"].append(f"fixture_{next_index + 1:03d}_p01")
        country["stocks"]["pekerja"] *= 0.04 if index % 5 == 0 else 0.30
        country["stocks"]["pangan"] *= 0.05 if index % 5 == 0 else 0.35
        country["stocks"]["uang"] *= 0.10 if index % 5 == 0 else 0.4
        for key in country["capacity"]:
            country["capacity"][key] *= 0.08 if index % 5 == 0 else 0.35
        generated.append(country)
    (output / "countries.json").write_text(json.dumps(generated, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    (output / "fixture.json").write_text(json.dumps({"seed": 135, "countries": count, "profile_cycle": ["resource_rich", "dense_population", "high_technology"], "small_distant_every": 5, "local_chain_neighbors": True, "trade_links": "preserve existing static links only"}, indent=2) + "\n", encoding="utf-8")
    for path in (root / "data" / "proto3").glob("*.json"):
        if path.name not in ("countries.json",):
            if path.name == "trade.json":
                trade = json.loads(path.read_text(encoding="utf-8"))
                trade["relations"]["pairs"] = {}
                (output / path.name).write_text(json.dumps(trade, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            elif path.name == "actors.json":
                actors = json.loads(path.read_text(encoding="utf-8"))
                levers = actors["policy"]["levers"]
                levers[:] = [item for item in levers if not item["target"].startswith("sanction:")]
                template = next(item for item in levers if item["target"] == "tax:income")
                for country in generated:
                    levers.append({"id": "sanksi_" + country["id"], "target": "sanction:" + country["id"], "cost": 3.0, "levels": [0.0, 1.0]})
                (output / path.name).write_text(json.dumps(actors, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            elif path.name == "finance.json":
                finance = json.loads(path.read_text(encoding="utf-8"))
                templates_by_id = finance["countries"]
                template_ids = list(templates_by_id)
                finance["countries"] = {
                    country["id"]: copy.deepcopy(templates_by_id[template_ids[index % len(template_ids)]])
                    for index, country in enumerate(generated)
                }
                (output / path.name).write_text(json.dumps(finance, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            elif path.name == "climate.json":
                climate = json.loads(path.read_text(encoding="utf-8"))
                base_cap = sum(sum(c["capacity"].values()) for c in templates)
                gen_cap = sum(sum(c["capacity"].values()) for c in generated)
                scale = base_cap / gen_cap if gen_cap > 0 else 1.0
                for key in climate["emissions"]:
                    climate["emissions"][key] *= scale
                (output / path.name).write_text(json.dumps(climate, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            else:
                (output / path.name).write_bytes(path.read_bytes())


if __name__ == "__main__":
    main()
