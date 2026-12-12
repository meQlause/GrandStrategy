using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class CivilWarLoader
    {
        public static CivilWarRules Load(JToken root)
        {
            JToken? section = root["civilWar"];
            if (section == null)
            {
                return CivilWarRules.None;
            }

            int years = ContentCheck.Count(section, "minExtremeYears", "war civilWar");
            int provinces = ContentCheck.Count(section, "minProvinces", "war civilWar");
            int cooldown = ContentCheck.Count(section, "cooldownYears", "war civilWar");
            double share = ContentCheck.Fraction(section, "rebelShare", "war civilWar");
            double defect = ContentCheck.Fraction(section, "militaryDefectWeight", "war civilWar");
            double stability = ContentCheck.Fraction(section, "initialStability", "war civilWar");
            double relation = ContentCheck.Number(section, "relationPenalty", "war civilWar");
            return new CivilWarRules(years, provinces, cooldown, share).WithEffects(defect, stability, relation);
        }
    }
}
