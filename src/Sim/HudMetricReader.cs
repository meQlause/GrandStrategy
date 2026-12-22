using System;
using System.Linq;
using GS.Actors;

namespace GS.Sim
{
    internal static class HudMetricReader
    {
        public static double Read(ModelSet models, ActorStep actors, string countryId, string metric)
        {
            switch (metric)
            {
                case HudMetricIds.Stability:
                    return models.Society.ReadNow(countryId).Stability;
                case HudMetricIds.Satisfaction:
                    return MeanSatisfaction(models.Society.ReadNow(countryId).Satisfaction.Values.ToList());
                case HudMetricIds.Output:
                    return models.Finance.ReadNow(countryId).Output;
                case HudMetricIds.Budget:
                    return -models.Finance.ReadNow(countryId).Deficit;
                case HudMetricIds.Trust:
                    return models.Finance.ReadNow(countryId).Trust;
                case HudMetricIds.Direction:
                    return models.Society.ReadNow(countryId).Direction;
                case HudMetricIds.Capital:
                    return actors.TryGovernment(countryId, out Government? government) ? government!.Capital : 0.0;
                default:
                    throw new ArgumentException("unknown hud metric '" + metric + "'");
            }
        }

        public static double MeanSatisfaction(System.Collections.Generic.IReadOnlyCollection<double> values) =>
            values.Count > 0 ? values.Sum() / values.Count : 0.0;
    }
}
