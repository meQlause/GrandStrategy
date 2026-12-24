using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LandingCraft
    {
        private const float LaunchGap = 0.8f;
        private const float TripRate = 0.3f;

        private static readonly Vector4 Foam = new Vector4(1f, 1f, 1f, 0.6f);

        private readonly WarTools _tools;
        private readonly List<(float Share, float Side)> _trips = new List<(float Share, float Side)>();
        private float _timer;

        public LandingCraft(WarTools tools)
        {
            _tools = tools;
        }

        public void Clear() => _trips.Clear();

        public void Step((WarShip Ship, Vector2 Beach) lane, string country, bool isLanding, WarView view)
        {
            _timer -= view.Delta;
            if (isLanding && _timer <= 0f && _trips.Count < _tools.Config.force.craftMax)
            {
                _timer = LaunchGap;
                _trips.Add((0f, Random.Range(-1.5f, 1.5f)));
            }

            for (int index = _trips.Count - 1; index >= 0; index--)
            {
                (float share, float side) = _trips[index];
                share += view.Delta * TripRate;
                _trips[index] = (share, side);
                if (share >= 1f)
                {
                    _trips.RemoveAt(index);
                    continue;
                }

                Sail(lane, country, (share, side), view);
            }
        }

        private void Sail(
            (WarShip Ship, Vector2 Beach) lane,
            string country,
            (float Share, float Side) trip,
            WarView view
        )
        {
            float length = view.Unit;
            Vector2 way = (lane.Beach - lane.Ship.Spot).normalized;
            Vector2 beach = lane.Beach + new Vector2(way.y, -way.x) * (trip.Side * length);
            float place = trip.Share < 0.5f ? trip.Share * 2f : 2f - trip.Share * 2f;
            Vector2 spot = Vector2.Lerp(lane.Ship.Spot, beach, place);
            float presence = Mathf.Clamp01(Mathf.Min(trip.Share, 1f - trip.Share) * 9f);
            var pose = new UnitPose
            {
                Position = new Vector3(spot.x, 0.004f, spot.y),
                Heading = trip.Share < 0.5f ? way : -way,
                Length = length * 0.85f * presence * view.Models,
                IsFree = true,
            };
            _tools.Units.Add("landing_craft", country, pose);
            if (Random.value < view.Traffic * 20f)
            {
                var tail = new Vector3(spot.x - pose.Heading.x * length * 0.4f, 0.006f, spot.y);
                tail.z -= pose.Heading.y * length * 0.4f;
                _tools.Effects.Emit(FxKind.Foam, tail, Foam, new Vector3(1.5f, length * 0.07f, length * 0.25f));
            }
        }
    }
}
