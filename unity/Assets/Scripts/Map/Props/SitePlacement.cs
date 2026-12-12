using UnityEngine;

namespace GS.Unity.Map
{
    internal struct SitePlacement
    {
        public SitePlacement(Vector3 position, Vector3 direction, bool isValid)
        {
            Position = position;
            Direction = direction;
            IsValid = isValid;
            HasPad = false;
            PadHeight = 0f;
            IsFlipped = false;
        }

        public Vector3 Position { get; private set; }
        public Vector3 Direction { get; private set; }
        public bool IsValid { get; private set; }
        public bool HasPad { get; private set; }
        public float PadHeight { get; private set; }
        public bool IsFlipped { get; private set; }
        public float Yaw => Mathf.Atan2(Direction.x, Direction.z) * Mathf.Rad2Deg + (IsFlipped ? FlipDegrees : 0f);

        public static SitePlacement None => new SitePlacement(Vector3.zero, Vector3.forward, false);

        private const float FlipDegrees = 180f;

        public SitePlacement WithPad(float height)
        {
            SitePlacement copy = this;
            copy.HasPad = true;
            copy.PadHeight = height;
            return copy;
        }

        public SitePlacement Flipped()
        {
            SitePlacement copy = this;
            copy.IsFlipped = true;
            return copy;
        }
    }
}
