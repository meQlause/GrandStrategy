using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class Occupancy
    {
        private readonly List<Vector3> _circles = new List<Vector3>();

        public void Clear()
        {
            _circles.Clear();
        }

        public void Add(float worldX, float worldZ, float radius)
        {
            _circles.Add(new Vector3(worldX, worldZ, radius));
        }

        public bool IsFree(float worldX, float worldZ, float radius)
        {
            foreach (Vector3 circle in _circles)
            {
                float deltaX = worldX - circle.x;
                float deltaZ = worldZ - circle.y;
                float reach = radius + circle.z;
                if (deltaX * deltaX + deltaZ * deltaZ < reach * reach)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
