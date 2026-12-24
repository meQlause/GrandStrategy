using UnityEngine;

namespace GS.Unity.Map
{
    internal struct ArrowSpec
    {
        public WarLine Path;
        public float From;
        public float Until;
        public float Width;
        public float Lift;
        public float Flow;
        public Vector4 Color;
        public bool IsDashed;
        public bool IsSea;
    }
}
