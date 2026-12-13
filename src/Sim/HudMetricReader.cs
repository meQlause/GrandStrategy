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
                    return models.Society.Read(countryId).Stability;
                case HudMetricIds.Satisfaction:
                    return MeanSatisfaction(models.Society.Read(countryId).Satisfaction.Values.ToList());
                case HudMetricIds.Output:
                    return models.Finance.Read(countryId).Output;
                case HudMetricIds.Budget:
                    return -models.Finance.Read(countryId).Deficit;
                case HudMetricIds.Trust:
                    return models.Finance.Read(countryId).Trust;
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
