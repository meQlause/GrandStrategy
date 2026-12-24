using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct ArchCut
    {
        private const float Thickness = 0.26f;
        private const float Waist = 0.45f;

        private readonly PartWork _work;
        private readonly float _turn;
        private readonly Vector2 _span;

        public ArchCut(PartWork work, Vector2 span, float part)
        {
            _work = work;
            _span = span;
            _turn = part * Mathf.PI;
        }

        public Vector3 Outer(float hand) => At(hand, 0f);

        public Vector3 Inner(float hand) => At(hand, Thickness);

        private Vector3 At(float hand, float inset)
        {
            float reach = _work.Frame.Half.x * _work.Part.wide * (1f - inset);
            float thin = 1f - (Waist * Mathf.Sin(_turn));
            float side = _work.Frame.Half.x * _work.Part.deep * thin * hand;
            Vector2 spot = _work.Spot - (_work.Axis * (Mathf.Cos(_turn) * reach));
            float rise = (_span.y - _span.x) * (1f - inset) * Mathf.Sin(_turn);
            return CityMesh.Raise(spot + (CityLine.Side(_work.Axis) * side), _span.x + rise);
        }
    }
}
