using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ProfileLoader
    {
        private const double ShareTolerance = 0.001;

        public static Dictionary<string, SocialProfile> Load(JToken root, ISet<string> groupIds)
        {
            var profiles = new Dictionary<string, SocialProfile>();
            foreach (JToken item in root.Children())
            {
                string id = ContentCheck.Text(item, "id", "country");
                string owner = "country '" + id + "'";
                double direction = ContentCheck.Fraction(item, "arahNegara", owner);
                double stability = ContentCheck.Fraction(item, "stability", owner);
                var shares = ContentCheck.Amounts(item, "groups", groupIds, true);
                if (!groupIds.SetEquals(shares.Keys) || Math.Abs(shares.Values.Sum() - 1.0) > ShareTolerance)
                {
                    throw new InvalidDataException(owner + " needs one share per group summing to 1");
                }

                profiles[id] = new SocialProfile(direction, stability, shares);
            }

            return profiles;
        }
    }
}
