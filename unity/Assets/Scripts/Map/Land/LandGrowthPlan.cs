using System.Collections.Generic;
using GS.Core;
using GS.Land;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LandGrowthPlan
    {
        private readonly LandOrder _order;
        private readonly ShareRules _shares;
        private readonly double[] _weights;
        private readonly double _maxCost;

        private LandGrowthPlan(LandPlan plan, LandGrowthConfig config, LandSeats seats)
        {
            _shares = config.ShareRules();
            _maxCost = config.spread.maxCost;
            _order = plan.OrderFor(seats.List.Count);
            _weights = RealWeights.From(_order, seats.List, _shares);
            Seats = seats;
            Sites = plan.Sites;
            Costs = plan.Encode();
        }

        public LandSeats Seats { get; }
        public ushort[] Costs { get; }
        public IReadOnlyList<TownSite> Sites { get; }

        public static LandGrowthPlan Build(LandGrowthSource source)
        {
            var seats = new LandSeats(source.Grid, source.Table, source.Countries);
            LandSurvey survey = LandSurveyor.Build(source.Pixels, seats.Cells, source.Grid.Width);
            var plan = new LandPlan(survey, source.Config.SpreadRules(), Cities(source), source.Seed);
            return new LandGrowthPlan(plan, source.Config, seats);
        }

        public Vector4 LimitsOf(int seat, LandNeed need)
        {
            var weighted = new LandNeed(need.Development, need.Footprint * _weights[seat], need.Ruin);
            LandShares shares = LandShares.From(weighted, _order.OpenCells(seat + 1), _shares);
            LandLimits limits = LandLimits.From(_order, seat + 1, shares);
            return new Vector4(
                (float)(limits.Core / _maxCost),
                (float)(limits.Urban / _maxCost),
                (float)(limits.Suburb / _maxCost),
                (float)(limits.Clear / _maxCost)
            );
        }

        private static List<TownSite> Cities(LandGrowthSource source)
        {
            var sites = new List<TownSite>();
            float[] delays = source.Config.spread.cityDelays;
            for (int index = 0; index < source.Cities.Count; index++)
            {
                WorldCityEntry city = source.Cities[index];
                var spot = new Vector2(
                    (city.uvX - 0.5f) * WorldMap25D.MapWidth,
                    (city.uvY - 0.5f) * WorldMap25D.MapHeight
                );
                int tier = Mathf.Clamp(city.tier - 1, 0, delays.Length - 1);
                sites.Add(new TownSite(source.Grid.CellAt(spot), delays[tier], index));
            }

            return sites;
        }
    }

    internal sealed class LandGrowthSource
    {
        public WarGrid Grid { get; set; }
        public WorldIdTable Table { get; set; }
        public List<Country> Countries { get; set; }
        public List<WorldCityEntry> Cities { get; set; }
        public Color32[] Pixels { get; set; }
        public LandGrowthConfig Config { get; set; }
        public long Seed { get; set; }
    }
}
