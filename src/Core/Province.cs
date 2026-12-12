using System.Collections.Generic;

namespace GS.Core
{
    public sealed class Province
    {
        public Province(string id, IReadOnlyList<string> neighbourIds, ProvinceTraits traits)
        {
            ProvinceId = id;
            NeighbourIds = neighbourIds;
            Traits = traits;
        }

        public string ProvinceId { get; }

        public IReadOnlyList<string> NeighbourIds { get; }

        public ProvinceTraits Traits { get; }

        public string Terrain => Traits.Terrain;

        public string Latitude => Traits.Latitude;

        public double PopulationShare => Traits.PopulationShare;

        public double ResourceShare => Traits.ResourceShare;
    }
}
