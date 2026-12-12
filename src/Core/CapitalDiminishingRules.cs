using System;

namespace GS.Core
{
    public sealed class CapitalDiminishingRules
    {
        public CapitalDiminishingRules(string stockId, double halfRatio, double upkeepRate, double freeRatio)
        {
            StockId = stockId;
            HalfRatio = halfRatio;
            UpkeepRate = upkeepRate;
            FreeRatio = freeRatio;
        }

        public static CapitalDiminishingRules None { get; } = new CapitalDiminishingRules(string.Empty, 0.0, 0.0, 0.0);

        public bool IsActive => !string.IsNullOrEmpty(StockId) && HalfRatio > 0.0;

        public string StockId { get; }

        public double HalfRatio { get; }

        public double UpkeepRate { get; }

        public double FreeRatio { get; }

        public double ReturnFactor(double ratio)
        {
            return IsActive ? 1.0 / (1.0 + (Math.Max(0.0, ratio) / HalfRatio)) : 1.0;
        }

        public double MonthlyUpkeepRate(double ratio)
        {
            double excess = Math.Max(0.0, ratio - FreeRatio);
            return IsActive && UpkeepRate > 0.0 ? UpkeepRate * excess / TickScheduler.MonthsPerYear : 0.0;
        }
    }
}
