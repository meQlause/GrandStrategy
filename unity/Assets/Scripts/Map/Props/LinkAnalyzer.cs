using UnityEngine;

namespace GS.Unity.Map
{
    internal static class LinkAnalyzer
    {
        public static void Analyze(CityLink link, PropTerrain terrain, MapAnimConfig anim, float endGrace)
        {
            link.IsAnalyzed = true;
            link.IsValid = true;
            float runStart = -1f;
            int steps = Mathf.CeilToInt(link.Length / anim.sampleStep);
            for (int step = 0; step <= steps; step++)
            {
                float along = Mathf.Min(step * anim.sampleStep, link.Length);
                bool isGrace = along < endGrace || along > link.Length - endGrace;
                Vector3 point = link.Start + link.Direction * along;
                bool isSea = !isGrace && !terrain.IsLand(point.x, point.z);
                if (isSea && runStart < 0f)
                {
                    runStart = along;
                }
                else if (!isSea && runStart >= 0f)
                {
                    Close(link, runStart, along, anim);
                    runStart = -1f;
                }
            }
        }

        private static void Close(CityLink link, float first, float last, MapAnimConfig anim)
        {
            if (last - first > anim.bridgeMax)
            {
                link.IsValid = false;
                return;
            }

            link.AddSeaRun(first - anim.sampleStep * 0.5f, last);
        }
    }
}
