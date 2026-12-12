using System;
using System.Collections.Generic;
using Bands = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.ClimateBandCurve>;

namespace GS.Core
{
    public sealed class ClimateFarmImpact
    {
        private static readonly Bands EmptyBands = new Dictionary<string, ClimateBandCurve>();

        public ClimateFarmImpact(Bands bands, double minFactor, double maxFactor)
        {
            Bands = bands ?? throw new ArgumentNullException(nameof(bands));
            MinFactor = minFactor;
            MaxFactor = maxFactor;
        }

        public static ClimateFarmImpact None { get; } = new ClimateFarmImpact(EmptyBands, 1.0, 1.0);

        public Bands Bands { get; }

        public double MinFactor { get; }

        public double MaxFactor { get; }

        public double Factor(string band, double temperatureDelta)
        {
            if (Bands.Count == 0 || temperatureDelta <= 0.0)
            {
                return 1.0;
            }

            ClimateBandCurve? curve = Curve(band);
            return curve == null ? 1.0 : Math.Clamp(1.0 + curve.Delta(temperatureDelta), MinFactor, MaxFactor);
        }

        private ClimateBandCurve? Curve(string band)
        {
            if (Bands.TryGetValue(band, out ClimateBandCurve? curve))
            {
                return curve;
            }

            return Bands.TryGetValue(ClimateKeys.DefaultBand, out curve) ? curve : null;
        }
    }
}
