using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropLocator
    {
        private readonly MapPropsLayer _layer;
        private readonly CityLayer _cities;
        private AuditLog _trace = new AuditLog();

        public PropLocator(MapPropsLayer layer, CityLayer cities)
        {
            _layer = layer;
            _cities = cities;
        }

        public void Begin()
        {
            _trace = new AuditLog();
            _layer.Plan.Audit = _trace;
            _layer.Reset();
        }

        public bool Finish(string name, Vector3 origin, out Vector3 found)
        {
            _layer.Plan.Audit = null;
            return Nearest(_trace, name, origin, out found);
        }

        public bool Find(string name, Vector3 origin, float zoom, out Vector3 found)
        {
            PlanContext plan = _layer.Plan;
            var log = new AuditLog();
            plan.Audit = log;
            int level = _layer.LevelOf(zoom);
            float reach = plan.Config.anim.focusRadius;
            for (int index = 0; index < _cities.Cities.Count; index++)
            {
                if (Flat(_cities.Positions[index] - origin).magnitude <= reach)
                {
                    Rect window = Around(_cities.Positions[index], reach);
                    _cities.Select(window);
                    _layer.Rebuild(window, window, level);
                }
            }

            plan.Audit = null;
            _layer.Reset();
            return Nearest(log, name, origin, out found);
        }

        public static Rect Around(Vector3 center, float reach)
        {
            return Rect.MinMaxRect(center.x - reach, center.z - reach, center.x + reach, center.z + reach);
        }

        private static bool Nearest(AuditLog log, string name, Vector3 origin, out Vector3 found)
        {
            float best = float.MaxValue;
            found = origin;
            for (int index = 0; index < log.Marked.Count; index++)
            {
                float distance = Flat(log.Marked[index] - origin).sqrMagnitude;
                if (log.MarkedNames[index] == name && distance < best)
                {
                    best = distance;
                    found = log.Marked[index];
                }
            }

            return best < float.MaxValue;
        }

        private static Vector3 Flat(Vector3 value)
        {
            return new Vector3(value.x, 0f, value.z);
        }
    }
}
