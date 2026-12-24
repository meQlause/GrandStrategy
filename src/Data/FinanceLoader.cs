using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using Prices = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Data
{
    internal static class FinanceLoader
    {
        public static FinanceRules Load(JToken root, FinanceReferences references)
        {
            string funds = ContentCheck.Text(root, "fundsStock", "finance");
            ContentCheck.Known(references.StockIds, funds, "finance");
            var prices = ContentCheck.Amounts(root, "prices", references.StockIds, false);
            SpendingPlan spending = SpendingLoader.Load(root, references);
            CheckTradable(references, prices);
            var money = new MoneyBook(funds, prices, LoadInflation(root));
            IncomeRules income = LoadIncome(root, references, prices);
            var rules = new FinanceRules(money, income, spending, LenderLoader.Load(root));
            return rules
                .WithCapitalDiminishing(LoadDiminishing(root, references))
                .WithDepletion(DepletionLoader.Load(root, references))
                .WithCivilQuality(CivilQualityLoader.Load(root, references))
                .WithPrograms(ProgramLoader.Load(root, references));
        }

        private static CapitalDiminishingRules LoadDiminishing(JToken root, FinanceReferences references)
        {
            JToken? section = root["capitalDiminishing"];
            if (section == null)
            {
                return CapitalDiminishingRules.None;
            }

            string stock = ContentCheck.Text(section, "stock", "capitalDiminishing");
            ContentCheck.Known(references.StockIds, stock, "capitalDiminishing");
            double halfRatio = ContentCheck.Positive(section, "halfRatio", "capitalDiminishing");
            double upkeep = OptionalNonNegative(section, "upkeepRate", 0.0, "capitalDiminishing");
            double freeRatio = OptionalNonNegative(section, "freeRatio", 0.0, "capitalDiminishing");
            return new CapitalDiminishingRules(stock, halfRatio, upkeep, freeRatio);
        }

        private static void CheckTradable(FinanceReferences references, Dictionary<string, double> prices)
        {
            string? missing = references.Tradable.FirstOrDefault(id => !prices.ContainsKey(id));
            if (missing != null)
            {
                throw new InvalidDataException("tradable stock '" + missing + "' needs a price in finance.json");
            }
        }

        private static InflationRules LoadInflation(JToken root)
        {
            JToken? section = root["inflation"];
            if (section == null)
            {
                return InflationRules.Neutral;
            }

            double pass = ContentCheck.Number(section, "passThrough", "inflation");
            var rules = new InflationRules(pass, ContentCheck.Fraction(section, "catchUp", "inflation"));
            double deficit = OptionalNonNegative(section, "deficitWeight", 0.0, "inflation");
            double demand = OptionalNonNegative(section, "demandWeight", 0.0, "inflation");
            double food = OptionalNonNegative(section, "foodWeight", 0.0, "inflation");
            double energy = OptionalNonNegative(section, "energyWeight", 0.0, "inflation");
            double anchoring = OptionalNonNegative(section, "anchoring", 0.0, "inflation");
            double trust = OptionalNonNegative(section, "trustWeight", 0.0, "inflation");
            double minLevel = OptionalNonNegative(section, "minLevel", 0.0, "inflation");
            double maxLevel = OptionalNonNegative(section, "maxLevel", double.PositiveInfinity, "inflation");
            if (maxLevel < minLevel)
            {
                throw new InvalidDataException("inflation needs maxLevel >= minLevel");
            }

            InflationRules driven = rules.WithDrivers(deficit, demand, food, energy);
            return driven.WithBounds(anchoring, trust, minLevel, maxLevel);
        }

        private static double OptionalNonNegative(JToken section, string key, double fallback, string owner)
        {
            double value = section.Value<double?>(key) ?? fallback;
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }

        private static IncomeRules LoadIncome(JToken root, FinanceReferences references, Prices prices)
        {
            JToken section = root["income"] ?? throw new InvalidDataException("finance.json needs 'income'");
            double wage = ContentCheck.Fraction(section, "wageShare", "income");
            double retain = ContentCheck.Fraction(section, "retainShare", "income");
            double idle = ContentCheck.Fraction(section, "idlePayout", "income");
            var shares = new IncomeShares(wage, retain, idle);
            var household = LoadHousehold(section, references, prices);
            return new IncomeRules(shares, household, LoadCollection(section, references));
        }

        private static HouseholdRules LoadHousehold(JToken income, FinanceReferences references, Prices prices)
        {
            JToken section = income["household"] ?? throw new InvalidDataException("income needs 'household'");
            double propensity = ContentCheck.Fraction(section, "propensity", "household");
            string savings = ContentCheck.Text(section, "savingsStock", "household");
            ContentCheck.Known(references.StockIds, savings, "household");
            var comfort = ContentCheck.Amounts(section, "comfort", new HashSet<string>(prices.Keys), true);
            double services = ContentCheck.Fraction(section, "servicesShare", "household");
            double funding = ContentCheck.Fraction(section, "fundingShare", "household");
            var rules = new SavingsRules(savings, funding, ContentCheck.Fraction(section, "drawShare", "household"));
            return new HouseholdRules(propensity, rules, services, comfort);
        }

        private static CollectionRules LoadCollection(JToken income, FinanceReferences references)
        {
            JToken section = income["collection"] ?? throw new InvalidDataException("income needs 'collection'");
            string schooling = ContentCheck.Text(section, "schoolingStock", "collection");
            ContentCheck.Known(references.StockIds, schooling, "collection");
            double half = ContentCheck.Positive(section, "half", "collection");
            double exposure = ContentCheck.Fraction(section, "exposure", "collection");
            double avoidance = section.Value<double?>("avoidance") ?? 0.0;
            return new CollectionRules(schooling, half, exposure, Math.Max(0.0, avoidance));
        }
    }
}
