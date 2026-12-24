using System.Numerics;

namespace GS.Shapes
{
    internal readonly struct LogoPoint
    {
        public LogoPoint(Vector2 flat, float near, float tone)
        {
            Flat = flat;
            Near = near;
            Tone = tone;
        }

        public Vector2 Flat { get; }
        public float Near { get; }
        public float Tone { get; }
    }
}
