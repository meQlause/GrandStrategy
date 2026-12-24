using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ProvinceTraits
    {
        public ProvinceTraits(string terrain, double populationShare, double resourceShare, string? seaZone = null)
        {
            Terrain = terrain;
            PopulationShare = populationShare;
            ResourceShare = resourceShare;
            SeaZones = seaZone == null ? Array.Empty<string>() : new[] { seaZone };
            Identity = IdentityProfile.Empty;
        }

        public string Terrain { get; }

        public double PopulationShare { get; }

        public double ResourceShare { get; }

        public string? SeaZone => SeaZones.Count > 0 ? SeaZones[0] : null;

        public IReadOnlyList<string> SeaZones { get; private set; }

        public IdentityProfile Identity { get; private set; }

        public string Latitude { get; private set; } = ClimateKeys.DefaultBand;

        public ProvinceTraits WithLatitude(string? latitude)
        {
            ProvinceTraits copy = Copy();
            copy.Latitude = string.IsNullOrWhiteSpace(latitude) ? ClimateKeys.DefaultBand : latitude;
            return copy;
        }

        public ProvinceTraits WithIdentity(IdentityProfile? identity)
        {
            ProvinceTraits copy = Copy();
            copy.Identity = identity ?? IdentityProfile.Empty;
            return copy;
        }

        public ProvinceTraits WithSeaZones(IReadOnlyList<string> zones)
        {
            ProvinceTraits copy = Copy();
            copy.SeaZones = zones ?? throw new ArgumentNullException(nameof(zones));
            return copy;
        }

        private ProvinceTraits Copy() => (ProvinceTraits)MemberwiseClone();
    }
}
