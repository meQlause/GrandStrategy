using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class CityFormConfig
    {
        public const string ResourcePath = "Map/city_form";

        public CityMetroConfig metro = new CityMetroConfig();
        public CityRouteConfig route = new CityRouteConfig();
        public CityFieldConfig field = new CityFieldConfig();
        public CityStreetConfig streets = new CityStreetConfig();
        public CityLotConfig lots = new CityLotConfig();
        public CityDensityConfig density = new CityDensityConfig();
        public CityGiantConfig giants = new CityGiantConfig();
        public CityShoreConfig shore = new CityShoreConfig();
        public CitySeaConfig sea = new CitySeaConfig();
        public CityTrackConfig tracks = new CityTrackConfig();
        public CityNatureConfig nature = new CityNatureConfig();
        public CityViewConfig view = new CityViewConfig();
        public CityColorConfig[] colors = Array.Empty<CityColorConfig>();
        public CityStyleConfig[] styles = Array.Empty<CityStyleConfig>();
        public CityShapeConfig[] shapes = Array.Empty<CityShapeConfig>();

        public static CityFormConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<CityFormConfig>(asset.text) : null;
        }
    }
}
