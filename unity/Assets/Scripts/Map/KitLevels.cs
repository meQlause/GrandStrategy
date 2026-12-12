using UnityEngine;

namespace GS.Unity.Map
{
    public static class KitLevels
    {
        public static int Pick(KitScaleLevel[] levels, float zoom)
        {
            for (int index = 0; index < levels.Length; index++)
            {
                if (zoom <= levels[index].maxZoom)
                {
                    return index;
                }
            }

            return Mathf.Max(0, levels.Length - 1);
        }

        public static KitProfile PickProfile(KitProfile[] profiles, bool isMobile)
        {
            string wanted = isMobile ? "mobile" : "desktop";
            for (int index = 0; index < profiles.Length; index++)
            {
                if (profiles[index].name == wanted)
                {
                    return profiles[index];
                }
            }

            return new KitProfile { maxTiles = 128, maxCities = 24 };
        }
    }
}
