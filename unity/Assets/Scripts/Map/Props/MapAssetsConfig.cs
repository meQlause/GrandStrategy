using System;
using System.IO;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class MapAssetsConfig
    {
        public const string ResourcePath = "Map/map_assets";
        private const string OverrideArgument = "-gs-assets";

        public MapCameraConfig camera = new MapCameraConfig();
        public MapSiteDecal siteDecal = new MapSiteDecal();
        public MapAnimConfig anim = new MapAnimConfig();
        public MapScaleConfig exaggeration = new MapScaleConfig();
        public MapProfile[] profiles = Array.Empty<MapProfile>();
        public MapLevel[] levels = Array.Empty<MapLevel>();
        public MapPlumeStyle[] plumes = Array.Empty<MapPlumeStyle>();
        public MapNetwork[] networks = Array.Empty<MapNetwork>();
        public MapSite[] sites = Array.Empty<MapSite>();
        public MapAirConfig air = new MapAirConfig();
        public MapShipConfig ships = new MapShipConfig();
        public MapSite[] war = Array.Empty<MapSite>();
        public MapCondition[] futureStyle = Array.Empty<MapCondition>();
        public int linkCities = 10;
        public float linkMinLength = 1f;

        public static MapAssetsConfig Load()
        {
            string[] args = Environment.GetCommandLineArgs();
            int flag = Array.IndexOf(args, OverrideArgument);
            if (flag >= 0 && flag + 1 < args.Length && File.Exists(args[flag + 1]))
            {
                return JsonUtility.FromJson<MapAssetsConfig>(File.ReadAllText(args[flag + 1]));
            }

            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<MapAssetsConfig>(asset.text) : new MapAssetsConfig();
        }

        public MapProfile Profile(bool isMobile)
        {
            string wanted = isMobile ? "mobile" : "desktop";
            foreach (MapProfile profile in profiles)
            {
                if (profile.name == wanted)
                {
                    return profile;
                }
            }

            return profiles.Length > 0 ? profiles[0] : new MapProfile();
        }
    }
}
