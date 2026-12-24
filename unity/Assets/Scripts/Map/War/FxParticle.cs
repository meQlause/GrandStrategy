using UnityEngine;

namespace GS.Unity.Map
{
    internal struct FxParticle
    {
        private const float Tau = 6.28318f;

        public FxKind Kind;
        public Vector3 Position;
        public Vector3 Velocity;
        public Vector4 Color;
        public float Life;
        public float SizeFrom;
        public float SizeTo;
        public float Gravity;
        public float Drag;
        public float Age;
        public float Seed;

        public float Share => Age / Life;

        public float Size
        {
            get
            {
                float share = Share;
                bool isQuick = Kind == FxKind.Fire || Kind == FxKind.Ring || Kind == FxKind.Flash;
                return Mathf.Lerp(SizeFrom, SizeTo, isQuick ? 1f - (1f - share) * (1f - share) : share);
            }
        }

        public float Turn => Seed * Tau + Share * 0.6f * (Seed - 0.5f);

        public float Alpha
        {
            get
            {
                float share = Share;
                switch (Kind)
                {
                    case FxKind.Smoke:
                    case FxKind.Dust:
                        return Color.w * Mathf.Min(1f, share * 6f) * (1f - share) * (1f - share * 0.3f);
                    case FxKind.Fire:
                        return Color.w * (1f - share * share);
                    case FxKind.Foam:
                        return Color.w * Mathf.Min(1f, share * 5f) * (1f - share);
                    default:
                        return Color.w * (1f - share);
                }
            }
        }

        public bool Step(float delta)
        {
            Age += delta;
            float slow = Mathf.Exp(-Drag * delta);
            Velocity *= slow;
            Velocity.y -= Gravity * delta;
            Position += Velocity * delta;
            return Age < Life;
        }
    }
}
