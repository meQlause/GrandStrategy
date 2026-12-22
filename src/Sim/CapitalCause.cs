using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;

namespace GS.Sim
{
    internal static class CapitalCause
    {
        private const string InDetail = "masuk";
        private const string OutDetail = "keluar";
        private const string Topic = "modal_politik";

        public static CauseReport Build(ActorStep actors, string countryId)
        {
            if (!actors.TryGovernment(countryId, out Government? government))
            {
                return new CauseReport(countryId, Topic, 0.0, Array.Empty<CauseFactor>());
            }

            IEnumerable<KeyValuePair<string, double>> totals = government!.Ledger.Totals;
            List<CauseFactor> factors = totals.OrderByDescending(item => item.Value).Select(Factor).ToList();
            return new CauseReport(countryId, Topic, government.Capital, factors);
        }

        private static CauseFactor Factor(KeyValuePair<string, double> item) =>
            new CauseFactor(item.Key, item.Value, item.Value, item.Value >= 0.0 ? InDetail : OutDetail);
    }
}
