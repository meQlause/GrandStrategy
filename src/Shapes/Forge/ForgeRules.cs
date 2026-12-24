using System.Collections.Generic;

namespace GS.Shapes
{
    internal sealed class ForgeRules
    {
        private readonly float _facetLow;
        private readonly float _facetHigh;

        public ForgeRules(float facetLow, float facetHigh)
        {
            _facetLow = facetLow;
            _facetHigh = facetHigh;
        }

        public IReadOnlyList<int> Budgets { get; set; } = new List<int>();
        public IReadOnlyList<ForgeTrait> Traits { get; set; } = new List<ForgeTrait>();
        public IReadOnlyList<ForgeAge> Ages { get; set; } = new List<ForgeAge>();
        public IReadOnlyDictionary<string, ForgeKind> Kinds { get; set; } = new Dictionary<string, ForgeKind>();
        public IReadOnlyDictionary<string, ForgeLadder> Ladders { get; set; } = new Dictionary<string, ForgeLadder>();
        public IReadOnlyDictionary<string, ForgeZone> Zones { get; set; } = new Dictionary<string, ForgeZone>();

        public IReadOnlyDictionary<string, IReadOnlyList<float>> Fallback { get; set; } =
            new Dictionary<string, IReadOnlyList<float>>();

        public ForgePaintRules Paint { get; set; } = new ForgePaintRules();
        public ForgeReach Reach { get; set; } = new ForgeReach(0f, 1f);
        public string DefaultZone { get; set; } = string.Empty;

        public float Facet(float chance) => _facetLow + ((_facetHigh - _facetLow) * chance);

        public ForgeZone ZoneOf(string countryId)
        {
            return Zones.TryGetValue(countryId, out ForgeZone? zone) ? zone : Zones[DefaultZone];
        }
    }
}
