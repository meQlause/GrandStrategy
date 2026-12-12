using UnityEngine;

namespace GS.Unity.Map
{
    internal enum PointerKind
    {
        None,
        Began,
        Dragged,
        Tapped,
        LongPressed,
    }

    internal readonly struct PointerStep
    {
        public PointerStep(PointerKind kind, Vector2 position, Vector2 delta)
        {
            Kind = kind;
            Position = position;
            Delta = delta;
        }

        public PointerKind Kind { get; }
        public Vector2 Position { get; }
        public Vector2 Delta { get; }
    }
}
