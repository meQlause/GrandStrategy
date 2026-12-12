namespace GS.Core
{
    public sealed class ProvinceTraits
    {
        public ProvinceTraits(string terrain, double populationShare, double resourceShare, string? seaZone = null)
        {
            Terrain = terrain;
            PopulationShare = populationShare;
            ResourceShare = resourceShare;
            SeaZone = seaZone;
            Identity = IdentityProfile.Empty;
        }

        public string Terrain { get; }

        public double PopulationShare { get; }

        public double ResourceShare { get; }

        public string? SeaZone { get; }

        public IdentityProfile Identity { get; private set; }

        public string Latitude { get; private set; } = ClimateKeys.DefaultBand;

        public ProvinceTraits WithLatitude(string? latitude)
        {
            return new ProvinceTraits(Terrain, PopulationShare, ResourceShare, SeaZone)
            {
                Latitude = string.IsNullOrWhiteSpace(latitude) ? ClimateKeys.DefaultBand : latitude,
                Identity = Identity,
            };
        }

        public ProvinceTraits WithIdentity(IdentityProfile? identity)
        {
            return new ProvinceTraits(Terrain, PopulationShare, ResourceShare, SeaZone)
            {
                Latitude = Latitude,
                Identity = identity ?? IdentityProfile.Empty,
            };
        }
    }
}
