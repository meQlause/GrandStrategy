using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class PropAudit
    {
        private const int AuditLevel = 1;
        private const float Quantum = 100f;
        private const int MaxProbes = 40000;

        public static string Run(MapPropsLayer layer, CityLayer cities, WorldMap25D map)
        {
            PlanContext plan = layer.Plan;
            var log = new AuditLog();
            plan.Audit = log;
            plan.State.ForceAll = true;
            float reach = plan.Config.anim.focusRadius;
            for (int index = 0; index < cities.Cities.Count; index++)
            {
                Rect window = PropLocator.Around(cities.Positions[index], reach);
                cities.Select(window);
                layer.Rebuild(window, window, AuditLevel);
            }

            plan.Audit = null;
            plan.State.ForceAll = false;
            layer.Reset();
            return Format(log, map, plan.Config.anim.gradientStep);
        }

        private static string Format(AuditLog log, WorldMap25D map, float margin)
        {
            var truth = new CoastTruth(map, margin);
            Func<Vector3, bool> isSea = truth.IsSea;
            (int landTotal, int landInSea) = Count(log.Land, log.LandNames, isSea, true);
            (int seaTotal, int seaOnLand) = Count(log.Sea, log.SeaNames, isSea, false);
            int gridSea = CountGrid(log.Land, truth.IsGridSea);
            int gridLand = CountGrid(log.Sea, truth.IsGridLand);
            var text = new StringBuilder();
            text.AppendLine("PROP_AUDIT land_props=" + landTotal + " land_props_in_sea=" + landInSea);
            text.AppendLine("PROP_AUDIT sea_props=" + seaTotal + " sea_props_on_land=" + seaOnLand);
            text.AppendLine("PROP_AUDIT grid_confirmed_land_in_sea=" + gridSea + " sea_on_land=" + gridLand);
            text.Append(FormatQuays(log, truth));
            return text.ToString();
        }

        private static string FormatQuays(AuditLog log, CoastTruth truth)
        {
            float worst = 0f;
            foreach (Vector3 front in log.Quays)
            {
                worst = Mathf.Max(worst, Mathf.Abs(truth.CoastDistance(front)));
            }

            return "PROP_AUDIT quays=" + log.Quays.Count + " quay_worst_offset=" + worst.ToString("F4") + "\n";
        }

        private static int CountGrid(List<Vector3> points, Func<Vector3, bool> isConfirmed)
        {
            int stride = Mathf.Max(1, points.Count / MaxProbes);
            int confirmed = 0;
            for (int index = 0; index < points.Count; index += stride)
            {
                if (isConfirmed(points[index]))
                {
                    confirmed++;
                }
            }

            return confirmed;
        }

        private static (int, int) Count(
            List<Vector3> points,
            List<string> names,
            Func<Vector3, bool> isSea,
            bool wantLand
        )
        {
            var seen = new HashSet<Vector2Int>();
            int wrong = 0;
            int stride = Mathf.Max(1, points.Count / MaxProbes);
            for (int index = 0; index < points.Count; index += stride)
            {
                Vector3 point = points[index];
                var key = new Vector2Int(Mathf.RoundToInt(point.x * Quantum), Mathf.RoundToInt(point.z * Quantum));
                if (seen.Add(key) && isSea(point) == wantLand)
                {
                    wrong++;
                    Debug.Log(
                        "PROP_AUDIT_BAD land=" + wantLand + " x=" + point.x + " z=" + point.z + " name=" + names[index]
                    );
                }
            }

            return (seen.Count, wrong);
        }
    }
}
