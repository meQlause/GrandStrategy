using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GS.Unity.Map
{
    public static class PlacementAudit
    {
        public static string Run(WorldMap25D map, GroundingSettings settings, KitConfig kit, ForestField field)
        {
            var context = new AuditContext
            {
                Map = map,
                Grounding = new PropGrounding(map.Surface, map.Land, settings),
                Probe = new SurfaceProbe(map.Surface),
            };
            foreach (KeyValuePair<Vector3, Vector2> item in CollectDesired(map, settings))
            {
                Measure(context, item.Key, item.Value);
            }

            context.Probe.Dispose();
            string forest =
                field == null ? "PLACEMENT_AUDIT forest=skipped\n" : ForestAudit.Run(context.Grounding, kit, field);
            return Format(context.Stats) + forest;
        }

        private static List<KeyValuePair<Vector3, Vector2>> CollectDesired(WorldMap25D map, GroundingSettings settings)
        {
            var list = new List<KeyValuePair<Vector3, Vector2>>();
            var reach = new Vector2(settings.CitySearchRadius, settings.CityClearance);
            foreach (WorldCityEntry city in WorldCityTable.Load())
            {
                Vector3 center = Flat(map, city.uvX, city.uvY);
                list.Add(Pair(center, reach));
            }

            return list;
        }

        private static KeyValuePair<Vector3, Vector2> Pair(Vector3 point, Vector2 radius)
        {
            return new KeyValuePair<Vector3, Vector2>(point, radius);
        }

        private static Vector3 Flat(WorldMap25D map, float uvX, float uvY)
        {
            Vector3 world = map.UvToWorld(uvX, uvY);
            return new Vector3(world.x, 0f, world.z);
        }

        private static void Measure(AuditContext context, Vector3 desired, Vector2 radius)
        {
            AuditStats stats = context.Stats;
            stats.Total++;
            if (IsSea(context, desired))
            {
                stats.SeaBefore++;
            }

            PropPlacement placement = context.Grounding.Resolve(desired, radius.x, radius.y);
            if (!placement.IsValid)
            {
                stats.Dropped++;
                return;
            }

            stats.Kept++;
            if (IsSea(context, placement.Position))
            {
                stats.SeaAfter++;
            }

            if (placement.Shift > 0f)
            {
                stats.Shifted++;
                stats.ShiftSum += placement.Shift;
                stats.ShiftMax = Mathf.Max(stats.ShiftMax, placement.Shift);
            }

            float meshY = context.Probe.HeightAt(placement.Position, out _);
            stats.HeightDeltaMax = Mathf.Max(stats.HeightDeltaMax, Mathf.Abs(meshY - placement.Position.y));
        }

        internal static bool IsSeaPoint(WorldMap25D map, SurfaceProbe probe, Vector3 point)
        {
            bool idSea = !IdLand(map, point) || map.Land.CoastDistance(point.x, point.z) < 0f;
            return idSea || probe.HeightAt(point, out bool hit) < TerrainSurface.WaterLevel || !hit;
        }

        private static bool IsSea(AuditContext context, Vector3 point)
        {
            return IsSeaPoint(context.Map, context.Probe, point);
        }

        private static bool IdLand(WorldMap25D map, Vector3 point)
        {
            Texture2D idTex = map.IdTexture;
            int px = Mathf.Clamp(
                Mathf.FloorToInt((point.x / WorldMap25D.MapWidth + 0.5f) * idTex.width),
                0,
                idTex.width - 1
            );
            int py = Mathf.Clamp(
                Mathf.FloorToInt((point.z / WorldMap25D.MapHeight + 0.5f) * idTex.height),
                0,
                idTex.height - 1
            );
            Color32 id = idTex.GetPixel(px, py);
            return id.r != 0 || id.g != 0;
        }

        private static string Format(AuditStats stats)
        {
            var text = new StringBuilder();
            text.AppendLine("PLACEMENT_AUDIT instances=" + stats.Total);
            text.AppendLine("PLACEMENT_AUDIT sea_before=" + stats.SeaBefore + " sea_after=" + stats.SeaAfter);
            text.AppendLine(
                "PLACEMENT_AUDIT kept=" + stats.Kept + " dropped=" + stats.Dropped + " shifted=" + stats.Shifted
            );
            float mean = stats.Shifted > 0 ? stats.ShiftSum / stats.Shifted : 0f;
            text.AppendLine(
                "PLACEMENT_AUDIT shift_mean=" + mean.ToString("F3") + " shift_max=" + stats.ShiftMax.ToString("F3")
            );
            text.AppendLine("PLACEMENT_AUDIT height_delta_max=" + stats.HeightDeltaMax.ToString("F6"));
            return text.ToString();
        }

        private sealed class AuditContext
        {
            public WorldMap25D Map;
            public PropGrounding Grounding;
            public SurfaceProbe Probe;
            public AuditStats Stats = new AuditStats();
        }

        private sealed class AuditStats
        {
            public int Total;
            public int SeaBefore;
            public int SeaAfter;
            public int Kept;
            public int Dropped;
            public int Shifted;
            public float ShiftSum;
            public float ShiftMax;
            public float HeightDeltaMax;
        }
    }
}
