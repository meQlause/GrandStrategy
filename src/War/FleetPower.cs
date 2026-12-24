using System;
using GS.Core;

namespace GS.War
{
    public static class FleetPower
    {
        public static double Read(Country country, WarRules rules)
        {
            Country owner = country ?? throw new ArgumentNullException(nameof(country));
            return FleetRule.Readiness(owner.Ledger, rules) * TechScale.Read(owner, TechTargets.Sea);
        }
    }
}
