using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ViewCull
    {
        private readonly Plane[] _planes = new Plane[6];

        public void Update(Camera view)
        {
            GeometryUtility.CalculateFrustumPlanes(view, _planes);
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
    }
}
