using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Groups = System.Collections.Generic.IReadOnlyList<GS.Core.GroupDefinition>;

namespace GS.Society
{
    internal static class PowerRule
    {
        public static Dictionary<string, double> Weights(Groups groups, SocialProfile profile, double? direction = null)
        {
            Amounts shares = profile.Shares;
            double activeDirection = direction ?? profile.Direction;
            var raw = new Dictionary<string, double>();
            foreach (GroupDefinition group in groups)
            {
                raw[group.GroupId] = shares[group.GroupId] * group.Power.PowerAt(activeDirection);
            }

            double total = raw.Values.Sum();
            return raw.ToDictionary(item => item.Key, item => item.Value / total);
        }
    }
}
