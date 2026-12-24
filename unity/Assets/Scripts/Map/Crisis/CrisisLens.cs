using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisLens
    {
        private readonly CrisisScaleConfig _scale;
        private float _square;

        public CrisisLens(CrisisScaleConfig scale)
        {
            _scale = scale;
        }

        public Vector2 Target { get; private set; }
        public float Distance { get; private set; }
        public float UnitsPerPoint { get; private set; }
        public float Head { get; private set; }
        public float SquareHead { get; private set; }
        public float People { get; private set; }
        public float Landmarks { get; private set; }
        public float Delta { get; private set; }
        public float Time { get; private set; }

        public void Update(WarView view, float pace, bool isPlain)
        {
            Target = view.Target;
            Distance = view.Distance;
            UnitsPerPoint = view.UnitsPerPoint;
            Head = Mathf.Clamp(_scale.headPoints * UnitsPerPoint, _scale.headMin, _scale.headMax);
            SquareHead = StepOf(Head);
            People = isPlain ? 0f : 1f - WarView.Smooth(_scale.peopleFadeFrom, _scale.peopleFadeTo, Distance);
            Landmarks = isPlain ? 0f : 1f - WarView.Smooth(_scale.landmarkFadeFrom, _scale.landmarkFadeTo, Distance);
            Delta = view.Delta * pace;
            Time += Delta;
        }

        private float StepOf(float head)
        {
            bool isFitting = head <= _square && head * _scale.squareStep * _scale.squareStep >= _square;
            if (!isFitting)
            {
                float steps = Mathf.Ceil(Mathf.Log(head / _scale.headMin) / Mathf.Log(_scale.squareStep));
                _square = Mathf.Min(_scale.headMin * Mathf.Pow(_scale.squareStep, steps), _scale.headMax);
            }

            return _square;
        }
    }
}
