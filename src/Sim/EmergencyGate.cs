using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal static class EmergencyGate
    {
        public static bool IsActive(ModelSet models, string countryId)
        {
            EmergencyRules rules = models.Content.World.Politics.Actors.Policy.Emergency;
            double inflation = models.Finance.ReadNow(countryId).Inflation;
            return models.Finance.IsInCrisis(countryId)
                || models.War.Book.IsAtWar(countryId)
                || rules.IsMet(inflation, models.Society.Read(countryId).Direction);
        }

        public static bool IsOpen(ModelSet models, string countryId, string target)
        {
            PolicyRules rules = models.Content.World.Politics.Actors.Policy;
            PolicyLever? lever = rules.Levers.FirstOrDefault(item => item.Target == target);
            return lever?.Terms.IsEmergency != true || IsActive(models, countryId);
        }

        public static Steps Allowed(ModelSet models, string countryId, Steps changes)
        {
            Steps current = models.Finance.Policy(countryId).Steps;
            var allowed = new Dictionary<string, int>();
            foreach (KeyValuePair<string, int> change in changes)
            {
                bool isRaise = current.TryGetValue(change.Key, out int now) && change.Value > now;
                if (!isRaise || IsOpen(models, countryId, change.Key))
                {
                    allowed[change.Key] = change.Value;
                }
            }

            return allowed;
        }
    }
}
