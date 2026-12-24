using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontScene
    {
        private const float LevelStep = 0.0015f;
        private const float NormalSpan = 0.12f;
        private const float Tolerance = 1.15f;

        private readonly TerrainSurface _surface;
        private readonly LandMask _land;
        private readonly CountryColors _colors;
        private readonly List<WarLine> _lines = new List<WarLine>();
        private float _tracedLevel = -1f;
        private float _anchorCount;

        public FrontScene(FrontTrack track, WorldMap25D map)
        {
            Track = track;
            _surface = map.Surface;
            _land = map.Land;
            _colors = map.Colors;
            for (int index = 0; index < Groups.Length; index++)
            {
                Groups[index] = new UnitGroup();
            }
        }

        public FrontTrack Track { get; }
        public UnitGroup[] Groups { get; } = new UnitGroup[4];
        public int GroupCount { get; private set; }
        public IReadOnlyList<WarLine> Lines => _lines;
        public Vector2 Center { get; private set; }
        public bool HasCenter { get; private set; }
        public float Heat { get; private set; }
        public float Fade { get; private set; }
        public Vector4 PusherColor { get; private set; }
        public Vector4 HolderColor { get; private set; }

        public void Retrace(ContourTracer tracer, bool isRebuilt)
        {
            if (isRebuilt)
            {
                _tracedLevel = -1f;
                PusherColor = Bright(_colors.Of(Track.Pusher.CountryId));
                HolderColor = Bright(_colors.Of(Track.Holder.CountryId));
            }

            if (Track.Field == null)
            {
                tracer.Recycle(_lines);
                return;
            }

            if (Mathf.Abs(Track.Level - _tracedLevel) > LevelStep)
            {
                _tracedLevel = Track.Level;
                tracer.Trace(Track.Field.Window, Mathf.Clamp(Track.Level, 0.012f, 0.988f), _lines);
            }
        }

        public void Update(WarView view)
        {
            float goal =
                Track.IsOver ? 0f
                : Track.IsStalled ? 0.28f
                : view.IsMoving ? 1f
                : 0.42f;
            Heat = Mathf.Lerp(Heat, goal, WarView.Damp(2.5f, view.Delta));
            Fade = Mathf.Lerp(Fade, Track.IsOver ? 0f : 1f, WarView.Damp(1.6f, view.Delta));
            PlaceGroups(view);
            MoveCenter(view);
        }

        public Vector2 NormalAt(WarLine line, float distance)
        {
            Vector2 heading = line.Heading(distance, NormalSpan);
            var normal = new Vector2(-heading.y, heading.x);
            Vector2 spot = line.Point(distance);
            FrontWindow window = Track.Field.Window;
            float ahead = window.Sample(spot + normal * NormalSpan);
            return ahead < window.Sample(spot - normal * NormalSpan) ? -normal : normal;
        }

        public Vector3 Ground(Vector2 spot, float lift)
        {
            float height = Mathf.Max(TerrainSurface.WaterLevel, _surface.HeightAt(spot.x, spot.y));
            return new Vector3(spot.x, height + lift, spot.y);
        }

        public bool IsLand(Vector2 spot) => _land.CoastDistance(spot.x, spot.y) > 0f;

        public float Shore(Vector2 spot) => -_land.CoastDistance(spot.x, spot.y);

        public bool PickSpot(float share, out Vector2 spot, out Vector2 normal)
        {
            float total = Total();
            float place = share * total;
            foreach (WarLine line in _lines)
            {
                if (place <= line.Length)
                {
                    spot = line.Point(place);
                    normal = NormalAt(line, place);
                    return true;
                }

                place -= line.Length;
            }

            spot = Center;
            normal = Vector2.up;
            return false;
        }

        private void PlaceGroups(WarView view)
        {
            float wanted = Total() / (view.Unit * 4.6f);
            if (GroupCount == 0 || Mathf.Abs(wanted - _anchorCount) > Tolerance)
            {
                _anchorCount = Mathf.Clamp(Mathf.Floor(wanted), 1f, Groups.Length);
            }

            GroupCount = _lines.Count > 0 ? (int)Mathf.Clamp(_anchorCount, 1f, Groups.Length) : 0;
            for (int index = 0; index < Groups.Length; index++)
            {
                UnitGroup group = Groups[index];
                bool isActive = index < GroupCount && !Track.IsOver;
                group.Presence = Mathf.Lerp(group.Presence, isActive ? 1f : 0f, WarView.Damp(4f, view.Delta));
                if (index < GroupCount && PickSpot((index + 0.5f) / GroupCount, out Vector2 spot, out Vector2 normal))
                {
                    Settle(group, spot, normal, view);
                }
            }
        }

        private static void Settle(UnitGroup group, Vector2 spot, Vector2 normal, WarView view)
        {
            float gap = Vector2.Distance(group.Spot, spot);
            if (!group.IsReady || gap > view.Unit * 40f)
            {
                group.Spot = spot;
                group.Normal = normal;
                group.IsReady = true;
                return;
            }

            group.Spot = Vector2.Lerp(group.Spot, spot, WarView.Damp(gap > view.Unit * 5f ? 5f : 2.4f, view.Delta));
            bool isFlipped = Vector2.Dot(group.Normal, normal) < -0.2f;
            float turn = isFlipped ? 1f : WarView.Damp(2f, view.Delta);
            group.Normal = Vector2.Lerp(group.Normal, normal, turn).normalized;
        }

        private void MoveCenter(WarView view)
        {
            Vector2 sum = Vector2.zero;
            for (int index = 0; index < GroupCount; index++)
            {
                sum += Groups[index].Spot / GroupCount;
            }

            if (GroupCount > 0)
            {
                Center = HasCenter ? Vector2.Lerp(Center, sum, WarView.Damp(2f, view.Delta)) : sum;
                HasCenter = true;
            }
        }

        private float Total()
        {
            float total = 0f;
            foreach (WarLine line in _lines)
            {
                total += line.Length;
            }

            return total;
        }

        private static Vector4 Bright(Color color)
        {
            float luma = color.r * 0.3f + color.g * 0.59f + color.b * 0.11f;
            return new Vector4(Lift(color.r, luma), Lift(color.g, luma), Lift(color.b, luma), 1f);
        }

        private static float Lift(float channel, float luma) =>
            Mathf.Clamp01((luma + (channel - luma) * 1.6f) * 1.1f + 0.03f);
    }
}
