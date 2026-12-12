using UnityEngine;

namespace GS.Unity.Map
{
    public static class TerrainRaycast
    {
        private const float StepLength = 0.15f;
        private const int Refinements = 10;

        public static bool Hit(TerrainSurface surface, Ray ray, out Vector3 point)
        {
            point = default;
            if (ray.direction.y >= -0.0001f)
            {
                return false;
            }

            float enter = Mathf.Max((WorldMap25D.MaxLandY - ray.origin.y) / ray.direction.y, 0f);
            float exit = (WorldMap25D.SeaFloorY - ray.origin.y) / ray.direction.y;
            float previous = enter;
            for (float t = enter; t <= exit; t += StepLength)
            {
                if (Above(surface, ray.GetPoint(t)))
                {
                    previous = t;
                    continue;
                }

                point = Refine(surface, ray, previous, t);
                return true;
            }

            return false;
        }

        private static bool Above(TerrainSurface surface, Vector3 p)
        {
            return p.y > surface.HeightAt(p.x, p.z);
        }

        private static Vector3 Refine(TerrainSurface surface, Ray ray, float above, float below)
        {
            for (int i = 0; i < Refinements; i++)
            {
                float mid = (above + below) * 0.5f;
                if (Above(surface, ray.GetPoint(mid)))
                {
                    above = mid;
                }
                else
                {
                    below = mid;
                }
            }

            return ray.GetPoint(below);
        }
    }
}
