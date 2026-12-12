using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class ProvinceColumns
    {
        public const string Header =
            "ketimpangan,tekanan_separatisme,arus_internal,peneliti_kampus,pendapatan_wisata,"
            + "rata_edukasi,rata_integrasi,rata_usia_muda";

        public static IEnumerable<string> Cells(ProvinceLifeReading life)
        {
            yield return Format(life.Inequality);
            yield return Format(life.Pressure);
            yield return Format(life.Moved);
            yield return Format(life.Campus);
            yield return Format(life.Tourism);
            yield return Format(life.AverageEducation);
            yield return Format(life.AverageIntegration);
            yield return Format(life.AverageYouth);
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
