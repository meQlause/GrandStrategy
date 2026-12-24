using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class PopulationLoader
    {
        public static PopulationRules Load(JToken root, ISet<string> stockIds)
        {
            JToken section = root["population"] ?? throw new InvalidDataException("world.json needs 'population'");
            string populationId = ContentCheck.Text(section, "populationStock", "population");
            string foodId = ContentCheck.Text(section, "foodStock", "population");
            ContentCheck.Known(stockIds, populationId, "population");
            ContentCheck.Known(stockIds, foodId, "population");
            DemographyRates rates = LoadRates(section, stockIds);
            List<Need> needs = LoadNeeds(section, stockIds);
            if (needs.All(need => need.StockId != foodId))
            {
                throw new InvalidDataException("population needs must include the food stock '" + foodId + "'");
            }

            return new PopulationRules(populationId, foodId, rates, needs).WithAge(LoadAge(section));
        }

        private static AgeRules LoadAge(JToken section)
        {
            JToken? age = section["ageStructure"];
            if (age == null)
            {
                return AgeRules.None;
            }

            const string owner = "population ageStructure";
            double youth = ContentCheck.Positive(age, "youthYears", owner);
            double working = ContentCheck.Positive(age, "workingYears", owner);
            double elderlyDeath = ContentCheck.Positive(age, "elderlyDeathMultiplier", owner);
            AgeStructure defaults = LoadDefaultShares(age["defaultShares"]);
            double reference = ContentCheck.Fraction(age, "referenceWorking", owner);
            double elasticity = NonNegative(age, "laborElasticity", owner, 1.0);
            double minFertility = ContentCheck.Fraction(age, "minFertilityScale", owner);
            double pension = NonNegative(age, "pensionPerElderlyOutput", owner, 0.0);
            double health = NonNegative(age, "healthAgingScale", owner, 0.0);
            var rules = new AgeRules(youth, working, elderlyDeath, defaults);
            double younger = NonNegative(age, "youngerDeathMultiplier", owner, 0.0);
            rules = rules.WithLabor(reference, elasticity, minFertility).WithBurden(pension, health);
            SeniorRules seniors = LoadSeniors(age["seniors"], working);
            return rules.WithDeathsByAge(younger, seniors).WithHomes(LoadHomes(age["homes"]));
        }

        private static SeniorRules LoadSeniors(JToken? seniors, double workingYears)
        {
            if (seniors == null)
            {
                return SeniorRules.None;
            }

            const string owner = "population ageStructure seniors";
            double years = ContentCheck.Positive(seniors, "years", owner);
            if (years >= workingYears)
            {
                throw new InvalidDataException(owner + " needs 'years' below workingYears");
            }

            double start = ContentCheck.Fraction(seniors, "startShare", owner);
            return new SeniorRules(years, start, seniors.Value<double>("startPerYoung"));
        }

        private static HomeRules LoadHomes(JToken? homes)
        {
            if (homes == null)
            {
                return HomeRules.None;
            }

            const string owner = "population ageStructure homes";
            double loss = ContentCheck.Rate(homes, "yearlyLoss", owner);
            double elasticity = ContentCheck.Positive(homes, "elasticity", owner);
            return new HomeRules(loss, elasticity, ContentCheck.Positive(homes, "maxFactor", owner));
        }

        private static AgeStructure LoadDefaultShares(JToken? shares)
        {
            if (shares == null)
            {
                return AgeStructure.Default;
            }

            const string owner = "population ageStructure defaultShares";
            double young = ContentCheck.Fraction(shares, "young", owner);
            double working = ContentCheck.Fraction(shares, "working", owner);
            double elderly = ContentCheck.Fraction(shares, "elderly", owner);
            if (young + working + elderly <= 0.0)
            {
                throw new InvalidDataException(owner + " must have positive total share");
            }

            return new AgeStructure(young, working, elderly);
        }

        private static double NonNegative(JToken section, string key, string owner, double fallback)
        {
            double value = section.Value<double?>(key) ?? fallback;
            if (value < 0.0)
            {
                throw new InvalidDataException(owner + " needs non-negative '" + key + "'");
            }

            return value;
        }

        private static DemographyRates LoadRates(JToken section, ISet<string> stockIds)
        {
            double birth = ContentCheck.Rate(section, "birthRate", "population");
            double death = ContentCheck.Rate(section, "deathRate", "population");
            double starvation = ContentCheck.Rate(section, "starvationRate", "population");
            return new DemographyRates(birth, death, starvation, LoadTransition(section, stockIds));
        }

        private static TransitionCurve LoadTransition(JToken section, ISet<string> stockIds)
        {
            JToken transition =
                section["transition"] ?? throw new InvalidDataException("population needs 'transition'");
            string stockId = ContentCheck.Text(transition, "schoolingStock", "population transition");
            ContentCheck.Known(stockIds, stockId, "population transition");
            double floor = ContentCheck.Fraction(transition, "floor", "population transition");
            DeclineCurve cost = LoadCurve(transition, "costOfLiving");
            DeclineCurve schooling = LoadCurve(transition, "schooling");
            var curves = new TransitionCurves(cost, schooling, LoadCurve(transition, "prosperity"));
            return new TransitionCurve(curves, floor, stockId);
        }

        private static DeclineCurve LoadCurve(JToken transition, string key)
        {
            JToken curve =
                transition[key] ?? throw new InvalidDataException("population transition needs '" + key + "'");
            string owner = "population transition '" + key + "'";
            double half = ContentCheck.Positive(curve, "half", owner);
            return new DeclineCurve(half, ContentCheck.Positive(curve, "steepness", owner));
        }

        private static List<Need> LoadNeeds(JToken section, ISet<string> stockIds)
        {
            var needs = new List<Need>();
            foreach (JToken item in ContentCheck.Items(section, "needs"))
            {
                string stockId = ContentCheck.Text(item, "stock", "population need");
                ContentCheck.Known(stockIds, stockId, "population need");
                double perCapita = item.Value<double>("perCapita");
                if (perCapita <= 0.0)
                {
                    throw new InvalidDataException("population need '" + stockId + "' needs a positive perCapita");
                }

                needs.Add(new Need(stockId, perCapita, item.Value<bool?>("primary") ?? false));
            }

            return needs;
        }
    }
}
