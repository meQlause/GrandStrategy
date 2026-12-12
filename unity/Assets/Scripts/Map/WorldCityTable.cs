using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class WorldCityTableDto
    {
        public List<WorldCityEntry> cities;
    }

    internal static class WorldCityTable
    {
        public static List<WorldCityEntry> Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Map/world_cities");
            WorldCityTableDto dto = asset != null ? JsonUtility.FromJson<WorldCityTableDto>(asset.text) : null;
            return dto?.cities ?? new List<WorldCityEntry>();
        }
    }
}
