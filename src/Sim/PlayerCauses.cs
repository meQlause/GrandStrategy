using GS.Core;

namespace GS.Sim
{
    internal static class PlayerCauses
    {
        public static CauseReport? Build(ModelSet models, ActorStep actors, Country country, string key)
        {
            switch (key)
            {
                case "OUTPUT":
                    return OutputCause.Build(models, country);
                case "PERTUMBUHAN":
                    GrowthReading growth = models.Growth.Read(country.CountryId);
                    return new CauseReport(country.CountryId, "pertumbuhan", growth.Rate, growth.Factors);
                case "MODAL_POLITIK":
                    return CapitalCause.Build(actors, country.CountryId);
                default:
                    return null;
            }
        }
    }
}
