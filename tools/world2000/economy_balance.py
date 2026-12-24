import math

REFERENCE_WORKING = 0.62
YIELD = {"pertanian": 0.4, "tambang": 1.0, "pembangkit": 1.5, "pabrik": 1.0}
PRICE = {"pangan": 1.0, "energi": 0.5, "mineral": 0.5, "barang_industri": 2.0, "cip": 4.0}
RECIPE = {"pangan": "pertanian", "energi": "pembangkit", "mineral": "tambang", "barang_industri": "pabrik"}
NEED = {"pangan": 0.1, "energi": 0.02, "barang_industri": 0.02}
WEAR = {"pangan": 0.1, "energi": 0.15, "mineral": 0.075, "barang_industri": 0.125}
METALS = ("iron", "copper", "bauxite", "nickel", "zinc", "gold", "manganese", "tin", "lead", "phosphate", "uranium", "diamond")
SMALL_SHARE = 0.02
LEVELS = ["sangat_rendah", "rendah", "normal", "tinggi", "sangat_tinggi"]


def clamp(value, low, high):
    return max(low, min(high, value))


def read(raw, section, key, default):
    entry = (raw.get(section) or {}).get(key)
    value = entry.get("value") if isinstance(entry, dict) else entry
    return default if value is None else value


def number(raw, section, key, default):
    return float(read(raw, section, key, default))


def resources(raw):
    found = read(raw, "sumber_daya", "natural_resources_cia", []) or []
    return " ".join(found).lower() if isinstance(found, list) else str(found).lower()


def income_of(raw):
    people = number(raw, "demografi", "population", 5_000_000)
    return number(raw, "ekonomi", "gdp_usd_current", people * 1500.0) / people


class Balance:
    def __init__(self, raws, countries, fins, recipes, tuning):
        self.raws = {raw["iso3"].lower(): raw for raw in raws}
        self.countries = countries
        self.fins = fins
        self.recipes = {item["id"]: item for item in recipes}
        self.tuning = tuning
        self.demand = {}
        self.output = {}

    def run(self):
        for country in self.countries:
            pool = country["stocks"]["pekerja"]
            self.output[country["id"]] = 0.75 * pool
        for _ in range(40):
            nets = self.net_trade()
            for country in self.countries:
                self.settle(country, nets[country["id"]])
        for country in self.countries:
            self.stock(country)
            self.borrow(country)
            self.fiscal(country)
        for _ in range(10):
            nets = self.net_trade()
            for country in self.countries:
                self.settle(country, nets[country["id"]])
        for country in self.countries:
            self.finish(country)

    def pool(self, country):
        return country["stocks"]["pekerja"] * country["ageStructure"]["working"] / REFERENCE_WORKING

    def rest(self, country, key):
        total = 0.0
        for recipe_id, size in country["capacity"].items():
            recipe = self.recipes[recipe_id]
            if recipe_id not in YIELD and recipe["tier"] == "monthly":
                total += size * recipe[key[0]].get(key[1], 0.0)
        return total

    def needs(self, country):
        people = country["stocks"]["pekerja"]
        size = country["capacity"]
        tune = self.tuning
        output = self.output[country["id"]]
        budget = self.budget(country) * output
        basket = sum(NEED[key] * PRICE[key] for key in NEED) * people
        comfort = max(0.0, tune["spend"] * output - basket) * (1.0 - tune["services"])
        mix = tune["comfort"]
        want = {key: NEED[key] * people + comfort * mix[key] / PRICE[key] for key in NEED}
        want["barang_industri"] += budget * tune["purchases"] / PRICE["barang_industri"]
        want["barang_industri"] += size["investasi_modal"] / 12.0
        want["mineral"] = 0.1 * size["pembangkit"] + 0.5 * size["pabrik"]
        want["energi"] += 0.2 * size["tambang"] + 0.3 * size["pabrik"]
        for key in want:
            want[key] += self.rest(country, ("inputs", key))
            want[key] *= 1.0 + WEAR[key]
        return want

    def budget(self, country):
        levels = self.tuning["levels"]
        chosen = self.fins[country["id"]]["budget"]
        return sum(levels[key][name] for key, name in chosen.items() if key != "kesejahteraan")

    def net_trade(self):
        wants = {item["id"]: self.needs(item) for item in self.countries}
        nets = {iso: {} for iso in wants}
        for key, ratio in (("pangan", self.food_ratio), ("mineral", self.mineral_ratio)):
            for iso, value in self.centered(wants, key, ratio).items():
                nets[iso][key] = value
        for iso, value in self.fuel(wants).items():
            nets[iso]["energi"] = value
        self.temper(nets)
        for iso, net in nets.items():
            net["barang_industri"] = -sum(net[key] * PRICE[key] for key in net) / PRICE["barang_industri"]
        self.demand = wants
        return nets

    def temper(self, nets):
        keys = ("pangan", "mineral")
        for iso, net in nets.items():
            bill = -sum(min(0.0, net[key]) * PRICE[key] for key in keys)
            room = self.tuning["importCap"] * self.output[iso]
            for key in keys:
                net[key] = net[key] * min(1.0, room / bill) if bill > 0.0 and net[key] < 0.0 else net[key]
        for key in keys:
            sold = sum(max(0.0, net[key]) for net in nets.values())
            bought = -sum(min(0.0, net[key]) for net in nets.values())
            for net in nets.values():
                net[key] = net[key] * bought / sold if net[key] > 0.0 and sold > 0.0 else net[key]

    def centered(self, wants, key, ratio):
        raw = {iso: wants[iso][key] * (ratio(self.raws[iso]) - 1.0) for iso in wants}
        supply = sum(value for value in raw.values() if value > 0.0)
        need = -sum(value for value in raw.values() if value < 0.0)
        level = math.sqrt(supply * need)
        return {iso: v * (level / supply if v > 0.0 else level / need) for iso, v in raw.items()}

    def food_ratio(self, raw):
        people = number(raw, "demografi", "population", 1e6)
        land = number(raw, "sumber_daya", "land_area_km2", 1e5) * 100.0
        arable = land * number(raw, "sumber_daya", "arable_land_pct", 8.0) / 100.0
        return clamp((max(arable / people, 0.001) / 0.2) ** 0.06 / self.craft(raw), 0.4, 1.6)

    def mineral_ratio(self, raw):
        people = number(raw, "demografi", "population", 1e6)
        land = number(raw, "sumber_daya", "land_area_km2", 1e5) * 100.0
        variety = sum(1 for name in METALS if name in resources(raw))
        base = (max(land / people, 0.01) / 2.0) ** 0.12 * (0.8 + 0.06 * variety)
        return clamp(base / self.craft(raw), 0.3, 4.0)

    def craft(self, raw):
        industry = number(raw, "ekonomi", "industry_pct_gdp", 28.0)
        fuel = number(raw, "ekonomi", "fuel_exports_pct_merchandise", 5.0) / 100.0
        works = max(6.0, industry * (1.0 - 0.8 * fuel))
        return (max(income_of(raw), 150.0) / 4000.0) ** 0.08 * (works / 28.0) ** 0.3

    def fuel(self, wants):
        sold, bought = {}, {}
        for country in self.countries:
            iso = country["id"]
            volume = self.openness(country) * self.output[iso] / PRICE["energi"]
            sold[iso] = volume if self.is_fuel_seller(iso) else 0.0
            bought[iso] = 0.0 if self.is_fuel_seller(iso) else min(volume, 0.5 * wants[iso]["energi"])
        scale = sum(sold.values()) / sum(bought.values()) if sum(bought.values()) > 0.0 else 0.0
        return {iso: sold[iso] - bought[iso] * min(1.0, scale) for iso in wants}

    def is_fuel_seller(self, iso):
        share = number(self.raws[iso], "ekonomi", "fuel_exports_pct_merchandise", 0.0)
        return share >= self.tuning["fuelSeller"]

    def offers(self):
        return {iso: "energi" for iso in sorted(self.raws) if self.is_fuel_seller(iso)}

    def settle(self, country, net):
        iso = country["id"]
        size = country["capacity"]
        want = self.demand[iso]
        rates = {}
        for key, recipe_id in RECIPE.items():
            rates[recipe_id] = max(SMALL_SHARE * self.pool(country), (want[key] + net[key]) / YIELD[recipe_id])
        free = self.tuning["employment"] * self.pool(country) - self.rest(country, ("requires", "pekerja"))
        others = sum(rate for recipe_id, rate in rates.items() if recipe_id != "pabrik")
        fit = min(1.0, 0.9 * free / others)
        rates = {recipe_id: rate * fit for recipe_id, rate in rates.items()}
        rates["pabrik"] = max(free - others * fit, SMALL_SHARE * self.pool(country))
        for recipe_id, rate in rates.items():
            size[recipe_id] = 0.5 * size[recipe_id] + 0.5 * rate
        self.output[iso] = 0.5 * self.output[iso] + 0.5 * self.value(country)

    def value(self, country):
        total = 0.0
        for recipe_id, size in country["capacity"].items():
            recipe = self.recipes[recipe_id]
            if recipe["tier"] != "monthly":
                continue
            made = sum(PRICE.get(key, 0.0) * value for key, value in recipe["outputs"].items())
            used = sum(PRICE.get(key, 0.0) * value for key, value in recipe["inputs"].items())
            total += size * max(0.0, made - used)
        return total

    def stock(self, country):
        raw = self.raws[country["id"]]
        annual = 12.0 * self.output[country["id"]]
        works = clamp((income_of(raw) / 10_000.0) ** 0.3, 0.3, 1.2)
        ratios = {"infrastruktur": 0.6 * works, "kesehatan": 0.4 * works}
        for key, ratio in ratios.items():
            country["stocks"][key] = round(ratio * annual, 2)

    def borrow(self, country):
        raw = self.raws[country["id"]]
        ratio = clamp(number(raw, "keuangan_negara", "gov_debt_pct_gdp", 50.0) / 100.0, 0.05, 1.5)
        self.fins[country["id"]]["debt"] = round(ratio * 12.0 * self.output[country["id"]], 1)

    def finish(self, country):
        want = self.demand[country["id"]]
        for key in RECIPE:
            country["stocks"][key] = round(self.tuning["startMonths"] * want[key], 2)
        lift = self.lift(country)
        for recipe_id in YIELD:
            room = self.tuning["room"][recipe_id]
            country["capacity"][recipe_id] = round(country["capacity"][recipe_id] * room / lift, 2)
        country["stocks"]["modal"] = round(self.tuning["capital"] * 12.0 * self.output[country["id"]], 2)
        self.borrow(country)
        self.stock(country)

    def lift(self, country):
        ratio = country["stocks"]["infrastruktur"] / (12.0 * self.output[country["id"]])
        return 1.0 + 0.2 * ratio / (ratio + 1.0)

    def fiscal(self, country):
        fin = self.fins[country["id"]]
        goal, size = self.real_budget(country)
        best = None
        for income, income_rate in list(self.tuning["levels"]["income"].items())[:3]:
            for sales, sales_rate in self.tuning["levels"]["consumption"].items():
                revenue = self.revenue(country, income_rate, sales_rate)
                for shift in (-2, -1, 0, 1):
                    budget = self.shifted(fin["budget"], shift)
                    spent = sum(self.tuning["levels"][key][name] for key, name in budget.items())
                    balance = revenue - spent - self.overhead(country)
                    score = 3.0 * abs(balance - goal) + 0.5 * abs(revenue - size) + 0.02 * abs(shift)
                    if best is None or score < best[0] - 1e-12:
                        best = (score, income, sales, budget)
        fin["taxes"]["income"], fin["taxes"]["consumption"], fin["budget"] = best[1], best[2], best[3]

    def shifted(self, budget, shift):
        moved = {}
        for key, name in budget.items():
            index = LEVELS.index(name) + (0 if key == "militer" else shift)
            moved[key] = LEVELS[int(clamp(index, 0, len(LEVELS) - 1))]
        return moved

    def real_budget(self, country):
        raw = self.raws[country["id"]]
        gdp = number(raw, "ekonomi", "gdp_usd_current", 1e9)
        revenue = read(raw, "keuangan_negara", "gov_revenue_pct_gdp", None)
        spending = read(raw, "keuangan_negara", "gov_expenditure_pct_gdp", None)
        if revenue is None or spending is None:
            revenue = number(raw, "keuangan_negara", "gov_revenue_usd_cia", 0.18 * gdp) / gdp * 100.0
            spending = number(raw, "keuangan_negara", "gov_expenditure_usd_cia", 0.2 * gdp) / gdp * 100.0
        return clamp((revenue - spending) / 100.0, -0.05, 0.02), clamp(revenue / 100.0, 0.08, 0.3)

    def revenue(self, country, income_rate, sales_rate):
        fin = self.fins[country["id"]]
        step = self.tuning["bureaucracy"][LEVELS.index(fin["bureaucracy"])]
        informal = fin["informal"] / (1.0 + self.tuning["pupils"]) * (1.0 - step["taxEfficiency"])
        parts = self.parts(country)
        due = 0.3 * parts["tambang"] + 0.12 * parts["pabrik"]
        corporate = min(0.4, due) * (1.0 - informal)
        earned = 0.6 + 0.9 * (0.4 - corporate)
        income = earned * income_rate * max(0.0, 1.0 - 3.0 * income_rate) * (1.0 - informal)
        spent = 0.7 * (earned - income) / (1.0 + sales_rate)
        customs = self.tuning["customs"] * self.openness(country)
        return corporate + income + spent * sales_rate * (1.0 - 0.1 * informal) + customs

    def parts(self, country):
        total = self.output[country["id"]]
        gains = {"tambang": 0.4, "pabrik": 1.6}
        return {key: country["capacity"][key] * gain / total for key, gain in gains.items()}

    def overhead(self, country):
        fin = self.fins[country["id"]]
        step = self.tuning["bureaucracy"][LEVELS.index(fin["bureaucracy"])]
        program = self.tuning["program"][LEVELS.index(fin["aiProgram"])]["gdpShare"]
        ratio = fin["debt"] / (12.0 * self.output[country["id"]])
        return step["maintenanceShare"] + program + ratio * (0.03 + 0.08 * 0.5 * ratio)

    def openness(self, country):
        raw = self.raws[country["id"]]
        gdp = number(raw, "ekonomi", "gdp_usd_current", 1e9)
        sales = number(raw, "ekonomi", "exports_usd", 0.3 * gdp) / gdp
        fuel = number(raw, "ekonomi", "fuel_exports_pct_merchandise", 5.0) / 100.0
        fuel = 0.0 if self.is_fuel_seller(country["id"]) else fuel
        return round(clamp(sales * (1.0 - fuel) * self.tuning["exchangeShare"], 0.02, 0.6), 4)


def level_table(actors, ai):
    table = {}
    for lever in actors["policy"]["levers"]:
        kind, _, name = lever["target"].partition(":")
        if kind in ("budget", "tax"):
            table[name] = dict(zip(LEVELS, lever["levels"]))
    return {"levels": table, "bureaucracy": actors["bureaucracy"]["levels"], "program": ai["program"]}
