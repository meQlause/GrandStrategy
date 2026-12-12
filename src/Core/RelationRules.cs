using System;
using System.Linq;
using Bands = System.Collections.Generic.IReadOnlyList<GS.Core.StabilityBand>;

namespace GS.Core
{
    public sealed class RelationRules
    {
        private static readonly StabilityBand[] OneBand = { new StabilityBand("netral", -1.0) };

        private readonly RelationStarts _starts;

        public RelationRules(RelationImpacts impacts, RelationTuning tuning, Bands bands, RelationStarts starts)
        {
            Impacts = impacts;
            Tuning = tuning;
            Bands = bands;
            _starts = starts;
        }

        public static RelationRules None { get; } = NewNone();

        public RelationImpacts Impacts { get; }

        public RelationTuning Tuning { get; }

        public Bands Bands { get; }

        public static string PairKey(string holder, string target)
        {
            return holder + ">" + target;
        }

        public static double Clamp(double value)
        {
            return Math.Min(1.0, Math.Max(-1.0, value));
        }

        public RelationStart Start(string holder, string target)
        {
            return _starts.For(PairKey(holder, target));
        }

        public double Drift(double value, double baseline)
        {
            return Clamp(value + (Tuning.DriftRate * (baseline - value)));
        }

        public double Extra(double mean)
        {
            return -Tuning.CostScale * mean;
        }

        public string BandOf(double value)
        {
            return Bands.Last(band => band.Minimum <= value || band == Bands[0]).Name;
        }

        private static RelationRules NewNone()
        {
            var impacts = new RelationImpacts(0.0, 0.0, 0.0, 0.0);
            return new RelationRules(impacts, new RelationTuning(0.0, 0.0, 1.0, 0.0), OneBand, RelationStarts.Neutral);
        }
    }
}
