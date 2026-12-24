using System;

namespace GS.Core
{
    public sealed class SeniorRules
    {
        public SeniorRules(double years, double startShare, double startPerYoung)
        {
            Years = years;
            ShareAtNoYoung = startShare;
            SharePerYoung = startPerYoung;
        }

        public static SeniorRules None { get; } = new SeniorRules(0.0, 0.0, 0.0);

        public bool IsActive => Years > 0.0;

        public double Years { get; }

        public double ShareAtNoYoung { get; }

        public double SharePerYoung { get; }

        public double StartShare(double young) => Math.Clamp(ShareAtNoYoung + (SharePerYoung * young), 0.05, 0.95);
    }
}
