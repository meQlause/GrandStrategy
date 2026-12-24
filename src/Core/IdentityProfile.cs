using System;
using System.Collections.Generic;
using System.Linq;
using Shares = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class IdentityProfile
    {
        private readonly Dictionary<string, double> _ethnicity;
        private readonly Dictionary<string, double> _religion;

        public IdentityProfile(Shares? ethnicity, Shares? religion, Shares? ancestry)
        {
            _ethnicity = Copy(ethnicity);
            _religion = Copy(religion);
            Ancestry = Copy(ancestry);
            Diversity = Math.Max(DiversityOf(_ethnicity), DiversityOf(_religion));
        }

        public static IdentityProfile Empty { get; } = new IdentityProfile(null, null, null);

        public IReadOnlyDictionary<string, double> Ethnicity => _ethnicity;

        public IReadOnlyDictionary<string, double> Religion => _religion;

        public IReadOnlyDictionary<string, double> Ancestry { get; }

        public bool IsEmpty => Ethnicity.Count == 0 && Religion.Count == 0;

        public double Diversity { get; }

        public static IdentityProfile FromProvinces(IReadOnlyList<Province> provinces, string homeId)
        {
            IReadOnlyList<Province> list = provinces ?? throw new ArgumentNullException(nameof(provinces));
            var ethnicity = new Dictionary<string, double>();
            var religion = new Dictionary<string, double>();
            foreach (Province province in list)
            {
                AddWeighted(ethnicity, province.Traits.Identity.Ethnicity, province.PopulationShare);
                AddWeighted(religion, province.Traits.Identity.Religion, province.PopulationShare);
            }

            if (ethnicity.Count == 0 && religion.Count == 0)
            {
                return Empty;
            }

            var ancestry = new Dictionary<string, double> { { homeId, 1.0 } };
            return new IdentityProfile(Normalize(ethnicity), Normalize(religion), ancestry);
        }

        public static IdentityProfile FromCounts(Shares ethnicity, Shares religion, Shares ancestry, double population)
        {
            Shares checkedEthnicity = ethnicity ?? throw new ArgumentNullException(nameof(ethnicity));
            Shares checkedReligion = religion ?? throw new ArgumentNullException(nameof(religion));
            Shares checkedAncestry = ancestry ?? throw new ArgumentNullException(nameof(ancestry));
            if (population <= 0.0)
            {
                return Empty;
            }

            var normalizedEthnicity = Normalize(checkedEthnicity);
            var normalizedReligion = Normalize(checkedReligion);
            return new IdentityProfile(normalizedEthnicity, normalizedReligion, Normalize(checkedAncestry));
        }

        public double Affinity(IdentityProfile other)
        {
            IdentityProfile target = other ?? throw new ArgumentNullException(nameof(other));
            double ethnic = Overlap(_ethnicity, target._ethnicity);
            double religious = Overlap(_religion, target._religion);
            int ethnicPair = Ethnicity.Count > 0 && target.Ethnicity.Count > 0 ? 1 : 0;
            int religiousPair = Religion.Count > 0 && target.Religion.Count > 0 ? 1 : 0;
            int dimensions = ethnicPair + religiousPair;
            return dimensions > 0 ? (ethnic + religious) / dimensions : 0.0;
        }

        public double Relatedness(IdentityProfile other, string selfId, string otherId)
        {
            IdentityProfile target = other ?? throw new ArgumentNullException(nameof(other));
            double diaspora = Ancestry.GetValueOrDefault(otherId) + target.Ancestry.GetValueOrDefault(selfId);
            return Math.Clamp(Math.Max(Affinity(target), diaspora), 0.0, 1.0);
        }

        public double Mismatch(IdentityProfile other)
        {
            IdentityProfile target = other ?? throw new ArgumentNullException(nameof(other));
            return IsEmpty || target.IsEmpty ? 0.0 : 1.0 - Affinity(target);
        }

        public double ReligiousShare(string secularReligionId)
        {
            if (Religion.Count == 0)
            {
                return 0.0;
            }

            double secular = string.IsNullOrEmpty(secularReligionId)
                ? 0.0
                : Religion.GetValueOrDefault(secularReligionId);
            return Math.Clamp(Religion.Values.Sum() - secular, 0.0, 1.0);
        }

        internal static void AddWeighted(Dictionary<string, double> target, Shares values, double weight)
        {
            foreach (KeyValuePair<string, double> item in values)
            {
                target[item.Key] = target.GetValueOrDefault(item.Key) + (item.Value * weight);
            }
        }

        private static Dictionary<string, double> Copy(Shares? values)
        {
            return values == null
                ? new Dictionary<string, double>()
                : values.ToDictionary(item => item.Key, item => item.Value, StringComparer.Ordinal);
        }

        private static Dictionary<string, double> Normalize(Shares values)
        {
            double total = values.Values.Sum();
            return total > 0.0
                ? values.ToDictionary(item => item.Key, item => item.Value / total, StringComparer.Ordinal)
                : Copy(values);
        }

        private static double DiversityOf(Shares values) =>
            values.Count > 0 ? Math.Clamp(1.0 - values.Values.Sum(value => value * value), 0.0, 1.0) : 0.0;

        private static double Overlap(Dictionary<string, double> first, Dictionary<string, double> second)
        {
            if (first.Count == 0 || second.Count == 0)
            {
                return 0.0;
            }

            double total = 0.0;
            foreach (KeyValuePair<string, double> item in first)
            {
                total += Math.Min(item.Value, second.TryGetValue(item.Key, out double share) ? share : 0.0);
            }

            return total;
        }
    }
}
