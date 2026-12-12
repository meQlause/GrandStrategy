using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class LeaderLoader
    {
        public static LeaderRules Load(JToken root, ISet<string> recipeIds, ISet<string> metrics)
        {
            JToken section = root["leaders"] ?? throw new InvalidDataException("actors.json needs 'leaders'");
            var targets = new HashSet<string>(recipeIds) { FinanceKeys.Mortality, FinanceKeys.Leakage };
            var biasKeys = new HashSet<string>(metrics) { ActorKeys.Satisfaction };
            List<LeaderTrait> traits = LoadTraits(section, targets, biasKeys);
            List<AgendaGoal> agendas = LoadAgendas(section, metrics);
            if (traits.Count < 2 || agendas.Count == 0)
            {
                throw new InvalidDataException("leaders need at least two traits and one agenda");
            }

            double bonus = ContentCheck.Number(section, "agendaBonus", "leaders");
            return new LeaderRules(traits, agendas, LoadTerm(section), bonus);
        }

        private static YearSpan LoadTerm(JToken section)
        {
            JToken term = section["termYears"] ?? throw new InvalidDataException("leaders need 'termYears'");
            int min = ContentCheck.Count(term, "min", "termYears");
            int max = ContentCheck.Count(term, "max", "termYears");
            return max >= min ? new YearSpan(min, max) : throw new InvalidDataException("termYears max below min");
        }

        private static List<LeaderTrait> LoadTraits(JToken section, ISet<string> targets, ISet<string> biasKeys)
        {
            var traits = new List<LeaderTrait>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "traits"))
            {
                string id = ContentCheck.Text(item, "id", "trait");
                ContentCheck.Unique(seen, id, "trait");
                var modifiers = ContentCheck.Items(item, "modifiers").Select(mod => LoadModifier(mod, id, targets));
                double delay = item.Value<double?>("delayScale") ?? 1.0;
                var bias = ContentCheck.Amounts(item, "bias", biasKeys, true);
                traits.Add(new LeaderTrait(id, modifiers.ToList(), delay, bias));
            }

            return traits;
        }

        private static Modifier LoadModifier(JToken item, string traitId, ISet<string> targets)
        {
            string target = ContentCheck.Text(item, "target", "trait '" + traitId + "'");
            ContentCheck.Known(targets, target, "trait '" + traitId + "'");
            double multiplier = item.Value<double?>("multiplier") ?? 1.0;
            string source = LeaderTrait.SourcePrefix + traitId;
            return new Modifier(source, target, multiplier, item.Value<double?>("addend") ?? 0.0);
        }

        private static List<AgendaGoal> LoadAgendas(JToken section, ISet<string> metrics)
        {
            var agendas = new List<AgendaGoal>();
            foreach (JToken item in ContentCheck.Items(section, "agendas"))
            {
                string id = ContentCheck.Text(item, "id", "agenda");
                string metric = ContentCheck.Text(item, "metric", id);
                ContentCheck.Known(metrics, metric, "agenda '" + id + "'");
                double direction = ContentCheck.Number(item, "direction", id) < 0.0 ? -1.0 : 1.0;
                agendas.Add(new AgendaGoal(id, metric, direction, ContentCheck.Positive(item, "gain", id)));
            }

            return agendas;
        }
    }
}
