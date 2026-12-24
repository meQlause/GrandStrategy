using System;
using System.Collections.Generic;

namespace GS.Land
{
    public static class RealWeights
    {
        public static double[] From(LandOrder order, IReadOnlyList<ProvinceSeat> seats, ShareRules rules)
        {
            LandOrder ranks = order ?? throw new ArgumentNullException(nameof(order));
            IReadOnlyList<ProvinceSeat> list = seats ?? throw new ArgumentNullException(nameof(seats));
            ShareRules tuning = rules ?? throw new ArgumentNullException(nameof(rules));
            var totals = new Dictionary<string, double>();
            for (int index = 0; index < list.Count; index++)
            {
                totals.TryGetValue(list[index].HomeId, out double total);
                totals[list[index].HomeId] = total + ranks.BuiltCells(index + 1);
            }

            var weights = new double[list.Count];
            for (int index = 0; index < list.Count; index++)
            {
                double total = totals[list[index].HomeId];
                double real = total > 0.0 ? ranks.BuiltCells(index + 1) / total : list[index].PeopleShare;
                double ratio = Math.Min(tuning.RealWeightMax, real / Math.Max(1e-6, list[index].PeopleShare));
                weights[index] = 1.0 + ((ratio - 1.0) * tuning.RealMix);
            }

            return weights;
        }
    }
}
