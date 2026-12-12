using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ActorForecastLoader
    {
        public static ForecastRules LoadDebtScale(JToken section, ForecastRules forecast)
        {
            if (section["debtRatioHalf"] != null)
            {
                forecast = forecast.WithDebtRatioHalf(ContentCheck.Positive(section, "debtRatioHalf", "forecast"));
            }

            if (section["debtOutputReference"] != null)
            {
                double reference = ContentCheck.Positive(section, "debtOutputReference", "forecast");
                forecast = forecast.WithDebtOutputReference(reference);
            }

            return forecast;
        }
    }
}
