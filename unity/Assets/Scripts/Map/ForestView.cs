using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct ForestView
    {
        public ForestView(Rect ground, Vector3 target)
        {
            Ground = ground;
            Target = target;
        }

        public Rect Ground { get; }
        public Vector3 Target { get; }
    }
}
