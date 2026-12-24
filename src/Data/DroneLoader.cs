using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class DroneLoader
    {
        private const string Owner = "drones";

        public static DroneRules Load(JToken root, ISet<string> stocks, ISet<string> damageKinds)
        {
            JToken? section = root[Owner];
            if (section == null)
            {
                return DroneRules.None;
            }

            string stockId = ContentCheck.Text(section, "stock", Owner);
            ContentCheck.Known(stocks, stockId, Owner);
            Dictionary<string, double> damage = ContentCheck.Amounts(section, "damage", damageKinds, true);
            if (damage.Values.Any(fraction => fraction > 1.0))
            {
                throw new InvalidDataException("drones damage must be a fraction");
            }

            return new DroneRules(stockId, LoadRates(section), LoadScreen(section, stocks), damage);
        }

        private static DroneRates LoadRates(JToken section)
        {
            double launch = ContentCheck.Fraction(section, "launchRate", Owner);
            double kill = ContentCheck.Fraction(section, "killRate", Owner);
            double wreck = ContentCheck.Fraction(section, "wreckRate", Owner);
            return new DroneRates(launch, kill, wreck, ContentCheck.Fraction(section, "wear", Owner))
            {
                HalfPerTroop = ContentCheck.Positive(section, "halfPerTroop", Owner),
            };
        }

        private static DroneScreen LoadScreen(JToken section, ISet<string> stocks)
        {
            string stockId = ContentCheck.Text(section, "defenseStock", Owner);
            ContentCheck.Known(stocks, stockId, Owner);
            double intercept = ContentCheck.Fraction(section, "intercept", Owner);
            double perTroop = ContentCheck.Fraction(section, "screenPerTroop", Owner);
            return new DroneScreen(stockId, intercept, perTroop, ContentCheck.Fraction(section, "defenseCost", Owner));
        }
    }
}
