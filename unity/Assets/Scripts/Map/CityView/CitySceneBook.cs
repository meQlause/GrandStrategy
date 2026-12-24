using GS.Land;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CitySceneBook
    {
        private readonly LandGrowth _land;
        private readonly GameSession _session;
        private readonly CityStyles _styles;
        private readonly CityViewConfig _view;

        public CitySceneBook(LandGrowth land, CityLayerContext context, CityViewConfig view)
        {
            _land = land;
            _view = view;
            _session = context.Session;
            _styles = new CityStyles(context.Assets.Config.city);
            Now = new CityScene[land.Plan.Seats.List.Count + 1];
        }

        public CityScene[] Now { get; private set; }

        public void Refresh()
        {
            var next = new CityScene[Now.Length];
            for (int seat = 1; seat < next.Length; seat++)
            {
                CityScene fresh = Read(seat);
                CityScene old = Now[seat];
                next[seat] = old != null && fresh != null && old.IsSame(fresh, _view.sceneSlack) ? old : fresh;
            }

            Now = next;
        }

        private CityScene Read(int seat)
        {
            ProvinceSeat place = _land.Plan.Seats.List[seat - 1];
            if (!_land.Clock.TryLand(place.ProvinceId, out ProvinceLandReading land))
            {
                return null;
            }

            float part = _land.Clock.Part;
            Vector4 limits = _land.LimitsAt(seat) * _land.CostScale;
            return new CityScene
            {
                Level = Mathf.Lerp((float)land.LastDevelopment, (float)land.Development, part),
                Stage = Mathf.Lerp((float)land.LastStage, (float)land.Stage, part),
                Ruin = Mathf.Lerp((float)land.LastRuin, (float)land.Ruin, part),
                Limit = limits.y,
                Clear = limits.w,
                SeaLevel = _land.Clock.SeaLevel,
                FarmTier = TierOf(land.OwnerId, _view.farmBranch),
                RailTier = TierOf(land.OwnerId, _view.railBranch),
                Style = _styles.StyleOf(place.HomeId),
            };
        }

        private int TierOf(string countryId, string branch)
        {
            CountrySnapshot snapshot = _session.ReadCountry(countryId);
            return snapshot != null && snapshot.TechTiers.TryGetValue(branch, out int tier) ? tier : 0;
        }
    }
}
