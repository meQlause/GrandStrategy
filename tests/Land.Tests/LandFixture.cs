using System;
using System.Collections.Generic;
using GS.Land;

namespace GS.Tests.Land
{
    internal static class LandFixture
    {
        public const int Width = 80;
        public const int Height = 40;
        public const int Left = 1;
        public const int Right = 2;
        public const int CityCell = (20 * Width) + 20;

        public static SpreadRules Rules() =>
            new SpreadRules
            {
                ProtectedFrom = 225,
                HarshCost = 6.0,
                AppealGain = 0.45,
                Roughness = 0.9,
                RoughCells = 5,
                BuiltFrom = 8,
                BuiltDelay = 12.0,
                MaxCost = 96.0,
                TownSpacing = 11,
                TownGap = 9.0,
                TownFirst = 5.0,
                TownSpan = 22.0,
                TownJitter = 0.4,
            };

        public static ShareRules Shares() =>
            new ShareRules
            {
                UrbanMax = 0.7,
                Gain = 0.035,
                FloorMax = 0.12,
                FloorFrom = 0.35,
                FloorTo = 0.9,
                FloorDensity = 1.0,
                RealMix = 0.7,
                RealWeightMax = 2.5,
                CoreShare = 0.45,
                SuburbBase = 0.3,
                SuburbGain = 0.6,
                ClearBase = 0.4,
                ClearGain = 1.2,
                ClearMax = 0.85,
            };

        public static LandSurvey Survey()
        {
            int count = Width * Height;
            var provinces = new ushort[count];
            var built = new byte[count];
            var harsh = new byte[count];
            var appeal = new byte[count];
            for (int cell = 0; cell < count; cell++)
            {
                int col = cell % Width;
                provinces[cell] = ProvinceOf(col);
                harsh[cell] = IsMountain(col) ? byte.MaxValue : byte.MinValue;
                appeal[cell] = (byte)(col < 6 ? 200 : 40);
            }

            built[CityCell] = 220;
            return new LandSurvey(Width, provinces, built, new LandGround(harsh, appeal));
        }

        public static LandPlan Plan(long seed)
        {
            var cities = new List<TownSite> { new TownSite(CityCell, 0.0, 0) };
            return new LandPlan(Survey(), Rules(), cities, seed);
        }

        public static IReadOnlyList<ProvinceSeat> Seats() =>
            new[] { new ProvinceSeat("aaa_p1", "aaa", 0.5), new ProvinceSeat("aaa_p2", "aaa", 0.5) };

        public static int CountBelow(LandPlan plan, double limit)
        {
            int count = 0;
            for (int cell = 0; cell < plan.Survey.CellCount; cell++)
            {
                bool isOpen = plan.Survey.ProvinceAt(cell) == Left;
                count += isOpen && plan.CostAt(cell) <= limit ? 1 : 0;
            }

            return count;
        }

        public static ushort[] Codes(long seed) => Plan(seed).Encode() ?? Array.Empty<ushort>();

        private static bool IsMountain(int col) => col >= 60 && col < 66;

        private static ushort ProvinceOf(int col)
        {
            if (col < 2 || col >= Width - 2)
            {
                return 0;
            }

            return (ushort)(col < Width / 2 ? Left : Right);
        }
    }
}
