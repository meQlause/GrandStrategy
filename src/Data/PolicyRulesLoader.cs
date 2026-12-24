using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class PolicyRulesLoader
    {
        public static PolicyRules Load(JToken root, ISet<string> targets)
        {
            JToken section = root["policy"] ?? throw new InvalidDataException("actors.json needs 'policy'");
            var levers = LoadLevers(section, targets);
            var options = LoadOptions(section);
            var costs = new PolicyCosts(Ends(section, "delayMonths"), Ends(section, "costScale"));
            var rules = new PolicyRules(levers, options, costs, LoadPackages(section));
            return rules.WithEmergency(LoadEmergency(section));
        }

        private static EmergencyRules LoadEmergency(JToken section)
        {
            JToken? item = section["emergency"];
            if (item == null)
            {
                return EmergencyRules.Always;
            }

            double inflation = ContentCheck.Positive(item, "inflation", "emergency");
            return new EmergencyRules(inflation, ContentCheck.Fraction(item, "direction", "emergency"));
        }

        private static PowerEnds Ends(JToken section, string key)
        {
            JToken ends = section[key] ?? throw new InvalidDataException("policy needs '" + key + "'");
            double democratic = ContentCheck.Number(ends, "democratic", key);
            double authoritarian = ContentCheck.Number(ends, "authoritarian", key);
            if (democratic < 0.0 || authoritarian < 0.0)
            {
                throw new InvalidDataException(key + " must not be negative");
            }

            return new PowerEnds(democratic, authoritarian);
        }

        private static List<PolicyLever> LoadLevers(JToken section, ISet<string> targets)
        {
            var levers = new List<PolicyLever>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "levers"))
            {
                string id = ContentCheck.Text(item, "id", "lever");
                ContentCheck.Unique(seen, id, "lever");
                string target = ContentCheck.Text(item, "target", id);
                ContentCheck.Known(targets, target, "lever '" + id + "'");
                levers.Add(new PolicyLever(id, target, LoadRange(section, item, id), LoadTerms(item, id)));
            }

            return levers;
        }

        private static PackageRules LoadPackages(JToken section)
        {
            JToken packages = section["packages"] ?? throw new InvalidDataException("policy needs 'packages'");
            double discount = ContentCheck.Fraction(packages, "discount", "packages");
            return new PackageRules(discount, ContentCheck.Count(packages, "width", "packages"));
        }

        private static LeverRange LoadRange(JToken section, JToken item, string id)
        {
            string owner = "lever '" + id + "'";
            List<double> levels = ContentCheck.Items(item, "levels").Select(level => level.Value<double>()).ToList();
            bool isOrdered = levels.Zip(levels.Skip(1), (low, high) => low < high).All(ok => ok);
            if (levels.Count < 2 || !isOrdered || levels[0] < 0.0 || levels[levels.Count - 1] > 1.0)
            {
                throw new InvalidDataException(owner + " needs 2+ ascending levels within 0 and 1");
            }

            JToken names =
                item["names"]
                ?? section["levelNames"]?[levels.Count.ToString(CultureInfo.InvariantCulture)]
                ?? throw new InvalidDataException(owner + " has no level names for " + levels.Count + " levels");
            var list = names.Select(name => name.Value<string>() ?? string.Empty).ToList();
            if (list.Count != levels.Count || list.Distinct().Count() != list.Count)
            {
                throw new InvalidDataException(owner + " needs one distinct name per level");
            }

            return new LeverRange(levels, list).WithStart(LoadStart(item, list, owner));
        }

        private static string? LoadStart(JToken item, List<string> names, string owner)
        {
            string? start = item.Value<string>("start");
            if (start != null && !names.Contains(start))
            {
                throw new InvalidDataException(owner + " has unknown 'start' level '" + start + "'");
            }

            return start;
        }

        private static LeverTerms LoadTerms(JToken item, string id)
        {
            double cost = ContentCheck.Number(item, "cost", "lever '" + id + "'");
            bool isDelayed = item.Value<bool?>("delayed") ?? false;
            var terms = new LeverTerms(cost, isDelayed, item.Value<string>("role") ?? string.Empty);
            return item.Value<bool?>("emergency") == true ? terms.AsEmergency() : terms;
        }

        private static List<CrisisOption> LoadOptions(JToken section)
        {
            var options = new List<CrisisOption>();
            foreach (JToken item in ContentCheck.Items(section, "crisisOptions"))
            {
                string id = ContentCheck.Text(item, "id", "crisis option");
                string owner = "crisis option '" + id + "'";
                double factor = item.Value<double?>("budgetFactor") ?? 1.0;
                options.Add(new CrisisOption(id, LoadRelief(item), factor, ContentCheck.Number(item, "cost", owner)));
            }

            return options;
        }

        private static DebtRelief? LoadRelief(JToken item)
        {
            double cut = Optional(item, "debtCut");
            double penalty = Optional(item, "trustPenalty");
            double mint = Optional(item, "mint");
            double loan = Optional(item, "loanShare");
            double bonus = Optional(item, "trustBonus");
            double stability = Optional(item, "stabilityPenalty");
            bool hasRelief = cut > 0.0 || mint > 0.0 || loan > 0.0 || bonus > 0.0;
            return hasRelief ? new DebtRelief(cut, penalty, mint).WithLoan(loan, bonus, stability) : null;
        }

        private static double Optional(JToken item, string key) => item.Value<double?>(key) ?? 0.0;
    }
}
