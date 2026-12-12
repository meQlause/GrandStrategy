using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ViewCull
    {
        private readonly Plane[] _planes = new Plane[6];

        public Rect Ground { get; private set; }
        public float Prefetch { get; set; }
        public Rect Padded => Pad(Ground, Prefetch);

        public void Update(Camera view, Rect ground)
        {
            GeometryUtility.CalculateFrustumPlanes(view, _planes);
            Ground = ground;
        }

        public bool Sees(Vector3 point, float radius)
        {
            for (int index = 0; index < _planes.Length; index++)
            {
                if (_planes[index].GetDistanceToPoint(point) < -radius)
                {
                    return false;
                }
            }

            return true;
        }

        public static Rect Pad(Rect box, float fraction)
        {
            float grow = Mathf.Max(box.width, box.height) * fraction;
            return Rect.MinMaxRect(box.xMin - grow, box.yMin - grow, box.xMax + grow, box.yMax + grow);
        }

        public static bool Covers(Rect outer, Rect inner)
        {
            return outer.xMin <= inner.xMin
                && outer.yMin <= inner.yMin
                && outer.xMax >= inner.xMax
                && outer.yMax >= inner.yMax;
        }
    }
}
