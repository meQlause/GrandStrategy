using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Sim;

namespace GS.Console
{
    internal sealed class ActorColumns
    {
        private readonly List<string> _targets;
        private readonly IReadOnlyDictionary<string, LeverRange> _ranges;

        public ActorColumns(IEnumerable<string> categoryIds, IReadOnlyDictionary<string, LeverRange> ranges)
        {
            _ranges = ranges;
            _targets = new[] { FiscalPolicy.IncomeTax, FiscalPolicy.ConsumptionTax }
                .Concat(categoryIds.Select(id => FiscalPolicy.BudgetPrefix + id))
                .Concat(Extra(ranges))
                .ToList();
        }

        public string Header()
        {
            IEnumerable<string> levers = _targets.Select(Name);
            return "political_capital,leader,leader_traits,agenda," + string.Join(",", levers);
        }

        public IEnumerable<string> Cells(ActorReading actors)
        {
            yield return actors.Capital.ToString("F4", CultureInfo.InvariantCulture);
            yield return actors.LeaderNumber.ToString(CultureInfo.InvariantCulture);
            yield return string.Join("+", actors.Traits);
            yield return actors.AgendaId;
            foreach (string target in _targets)
            {
                double value = actors.Levers.TryGetValue(target, out double found) ? found : 0.0;
                LeverRange range = _ranges[target];
                yield return range.Names[range.Floor(value)];
            }
        }

        private static string Name(string target)
        {
            return target.Replace(':', '_');
        }

        private static string[] Extra(IReadOnlyDictionary<string, LeverRange> ranges)
        {
            string[] extras =
            {
                MigrationKeys.Immigration,
                ResearchKeys.Budget,
                GovernanceKeys.Bureaucracy,
                ClimateKeys.CarbonTax,
                MilitaryKeys.Mobilization,
                MilitaryKeys.Quality,
            };
            IEnumerable<string> switches = ranges.Keys.Where(IsTradeSwitch).OrderBy(key => key, StringComparer.Ordinal);
            return extras.Where(ranges.ContainsKey).Concat(switches).ToArray();
        }

        private static bool IsTradeSwitch(string key)
        {
            return key.StartsWith(TradeKeys.Ban, StringComparison.Ordinal)
                || key.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal);
        }
    }
}
