using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal sealed class ProvinceKronik
    {
        private static readonly CultureInfo Local = new CultureInfo("id-ID");

        private readonly double _share;
        private readonly HashSet<string> _large = new HashSet<string>();

        public ProvinceKronik(double share)
        {
            _share = share;
        }

        public IEnumerable<string> Notable(CountrySnapshot country, IReadOnlyDictionary<string, double> populations)
        {
            ProvinceLifeReading life = country.Province;
            foreach (string province in life.Alarms)
            {
                yield return "tekanan separatisme naik di provinsi "
                    + province
                    + "; sebaran ketimpangan "
                    + life.Inequality.ToString("F2", CultureInfo.InvariantCulture);
            }

            foreach (string change in life.FocusChanges)
            {
                yield return "fokus provinsi berubah: " + change.Replace('_', ' ');
            }

            if (IsLarge(country, populations))
            {
                string people = life.Moved.ToString("N0", Local);
                yield return "arus " + people + " orang pindah antarprovinsi (urbanisasi atau pengungsi)";
            }
        }

        private bool IsLarge(CountrySnapshot country, IReadOnlyDictionary<string, double> populations)
        {
            double limit = _share * populations.GetValueOrDefault(country.CountryId);
            bool isLarge = country.Province.Moved >= limit && country.Province.Moved > 0.0;
            if (isLarge)
            {
                return _large.Add(country.CountryId);
            }

            _large.Remove(country.CountryId);
            return false;
        }
    }
}
