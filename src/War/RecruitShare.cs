using System;
using GS.Core;
using WeightReader = System.Func<string, GS.War.RecruitWeight>;

namespace GS.War
{
    public static class RecruitShare
    {
        public static double Healthy(TerritoryMap map, ProvinceDamage damage, string holderId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            ProvinceDamage ruin = damage ?? throw new ArgumentNullException(nameof(damage));
            if (ruin.IsEmpty)
            {
                return 1.0;
            }

            double total = 0.0;
            double healthy = 0.0;
            foreach (string id in world.HeldBy(holderId))
            {
                double share = world.Province(id).PopulationShare;
                total += share;
                healthy += share * ruin.Health(id);
            }

            return total > 0.0 ? healthy / total : 1.0;
        }

        public static double Eligible(TerritoryMap map, ProvinceDamage damage, string holderId, WeightReader reader)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            ProvinceDamage ruin = damage ?? throw new ArgumentNullException(nameof(damage));
            Func<string, RecruitWeight> profile = reader ?? throw new ArgumentNullException(nameof(reader));
            double total = 0.0;
            double eligible = 0.0;
            foreach (string id in world.HeldBy(holderId))
            {
                RecruitWeight weight = profile(id);
                total += weight.Share;
                eligible += weight.Share * ruin.Health(id) * weight.Factor;
            }

            return total > 0.0 ? eligible / total : 1.0;
        }
    }
}
