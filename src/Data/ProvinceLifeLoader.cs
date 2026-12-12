using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class ProvinceLifeLoader
    {
        private const string Owner = "province life";

        public static ProvinceLifeRules Load(JToken? life, string populationId, IdSet stocks, IdSet focuses)
        {
            JToken section = life ?? throw new InvalidDataException("province focus needs 'life'");
            var rules = new ProvinceLifeRules
            {
                PopulationId = populationId,
                OutflowRate = ContentCheck.Rate(section, "outflow", Owner),
                Pulls = ContentCheck.Amounts(section, "pull", focuses, false),
                InequalityWeight = ContentCheck.Rate(section, "inequality", Owner),
                ChronicleShare = ContentCheck.Rate(section, "chronicleShare", Owner),
            };
            ReadSatisfaction(section["satisfaction"], rules);
            ReadSeparatism(section["separatism"], rules);
            ReadOverstretch(section["overstretch"], rules);
            ReadCampus(section["campus"], rules, stocks, focuses);
            ReadTourism(section["tourism"], rules, stocks, focuses);
            ReadGarrison(section["garrison"], rules, stocks);
            var order = new List<string>();
            rules.IntegrationPolicies = IntegrationPolicyLoader.Load(section["integrationPolicies"], order);
            rules.IntegrationPolicyOrder = order;
            rules.Secession = SecessionLoader.Load(section["secession"], stocks);
            return rules;
        }

        private static void ReadSatisfaction(JToken? section, ProvinceLifeRules rules)
        {
            JToken terms = section ?? throw new InvalidDataException(Owner + " needs 'satisfaction'");
            rules.SatisfactionBase = ContentCheck.Fraction(terms, "base", Owner);
            rules.SatisfactionOutput = ContentCheck.Number(terms, "output", Owner);
            rules.SatisfactionCrowding = ContentCheck.Number(terms, "crowding", Owner);
            rules.SatisfactionDamage = ContentCheck.Number(terms, "damage", Owner);
        }

        private static void ReadSeparatism(JToken? section, ProvinceLifeRules rules)
        {
            JToken terms = section ?? throw new InvalidDataException(Owner + " needs 'separatism'");
            rules.SeparatismRate = ContentCheck.Number(terms, "rate", Owner);
            rules.SeparatismDecay = ContentCheck.Rate(terms, "decay", Owner);
            rules.SeparatismThreshold = ContentCheck.Fraction(terms, "threshold", Owner);
            rules.SeparatismTrigger = ContentCheck.Fraction(terms, "trigger", Owner);
            rules.SeparatismRelease = ContentCheck.Fraction(terms, "release", Owner);
            rules.SeparatismStability = ContentCheck.Rate(terms, "stability", Owner);
            if (terms["annexedRateScale"] != null)
            {
                rules.SeparatismAnnexedRateScale = ContentCheck.Positive(terms, "annexedRateScale", Owner);
            }

            if (terms["annexedThreshold"] != null)
            {
                rules.SeparatismAnnexedThreshold = ContentCheck.Fraction(terms, "annexedThreshold", Owner);
            }

            if (terms["annexedDecayScale"] != null)
            {
                rules.SeparatismAnnexedDecayScale = ContentCheck.Rate(terms, "annexedDecayScale", Owner);
            }
        }

        private static void ReadOverstretch(JToken? section, ProvinceLifeRules rules)
        {
            if (section == null)
            {
                return;
            }

            double free = ContentCheck.Number(section, "freeProvinces", Owner);
            if (free < 0.0)
            {
                throw new InvalidDataException(Owner + " needs non-negative 'freeProvinces'");
            }

            rules.OverstretchFreeProvinces = (int)free;
            rules.OverstretchPerProvince = ContentCheck.Rate(section, "stabilityPerExtra", Owner);
            rules.OverstretchMaxPenalty = ContentCheck.Fraction(section, "maxPenalty", Owner);
        }

        private static void ReadCampus(JToken? section, ProvinceLifeRules rules, IdSet stocks, IdSet focuses)
        {
            JToken terms = section ?? throw new InvalidDataException(Owner + " needs 'campus'");
            rules.CampusFocus = ContentCheck.Text(terms, "focus", Owner);
            rules.CampusStock = ContentCheck.Text(terms, "stock", Owner);
            rules.CampusRate = ContentCheck.Rate(terms, "rate", Owner);
            ContentCheck.Known(focuses, rules.CampusFocus, Owner);
            ContentCheck.Known(stocks, rules.CampusStock, Owner);
        }

        private static void ReadTourism(JToken? section, ProvinceLifeRules rules, IdSet stocks, IdSet focuses)
        {
            JToken terms = section ?? throw new InvalidDataException(Owner + " needs 'tourism'");
            rules.TourismFocus = ContentCheck.Text(terms, "focus", Owner);
            rules.TourismStock = ContentCheck.Text(terms, "stock", Owner);
            rules.ReputationStock = ContentCheck.Text(terms, "reputation", Owner);
            rules.TourismRate = ContentCheck.Rate(terms, "rate", Owner);
            rules.ReputationRate = ContentCheck.Rate(terms, "reputationRate", Owner);
            rules.TourismWarDrop = ContentCheck.Fraction(terms, "warDrop", Owner);
            ContentCheck.Known(focuses, rules.TourismFocus, Owner);
            ContentCheck.Known(stocks, rules.TourismStock, Owner);
            ContentCheck.Known(stocks, rules.ReputationStock, Owner);
        }

        private static void ReadGarrison(JToken? section, ProvinceLifeRules rules, IdSet stocks)
        {
            JToken terms = section ?? throw new InvalidDataException(Owner + " needs 'garrison'");
            rules.GarrisonStock = ContentCheck.Text(terms, "stock", Owner);
            rules.GarrisonRate = ContentCheck.Rate(terms, "rate", Owner);
            ContentCheck.Known(stocks, rules.GarrisonStock, Owner);
        }
    }
}
