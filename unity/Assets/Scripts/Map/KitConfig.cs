using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class KitConfig
    {
        public const string ResourcePath = "Map/citykit";

        public float heightSeaCut;
        public KitDetailConfig detail = new KitDetailConfig();
        public CityKitConfig city = new CityKitConfig();
        public ForestKitConfig forest = new ForestKitConfig();
        public ScatterConfig scatter = new ScatterConfig();

        public static KitConfig Parse(string json)
        {
            return JsonUtility.FromJson<KitConfig>(json) ?? new KitConfig();
        }

        public static KitConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? Parse(asset.text) : new KitConfig();
        }
    }
}
