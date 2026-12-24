using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ConvoyActor
    {
        private static readonly Vector4 Dust = new Vector4(0.64f, 0.56f, 0.42f, 0.32f);

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private float _travel;

        public ConvoyActor(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
        }

        public void Step(WarView view)
        {
            FrontTrack track = _scene.Track;
            float speed =
                track.IsStalled ? 0f
                : view.IsMoving ? 2.6f
                : 1.1f;
            _travel += view.Delta * view.Unit * speed;
            WarForceConfig force = _tools.Config.force;
            float troops = track.Amount(side => side.Troops, true);
            int trucks = Mathf.Clamp(Mathf.RoundToInt(troops / force.troopsPerTruck), force.trucksMin, force.trucksMax);
            int groups = Mathf.Min(_scene.GroupCount, 3);
            for (int index = 0; index < groups; index++)
            {
                UnitGroup group = _scene.Groups[index];
                if (group.Presence > 0.3f && group.Route.Count > 1)
                {
                    Drive(group.Route, index, trucks / Mathf.Min(groups, 2), view);
                }
            }
        }

        private void Drive(WarLine route, int lane, int trucks, WarView view)
        {
            float length = view.Unit;
            float road = route.Length - length * 5.4f;
            if (road < length * 2f)
            {
                return;
            }

            float gap = length * 1.75f;
            int count = Mathf.Min(trucks, Mathf.FloorToInt(road / gap));
            for (int index = 0; index < count; index++)
            {
                float place = Mathf.Repeat(_travel + lane * length * 0.8f + index * gap, road);
                Vector2 spot = route.Point(place);
                if (!_scene.IsLand(spot))
                {
                    continue;
                }

                float ends = Mathf.Clamp01(place / (length * 1.2f)) * Mathf.Clamp01((road - place) / (length * 1.2f));
                var pose = new UnitPose
                {
                    Position = _scene.Ground(spot, 0f),
                    Heading = route.Heading(place, length * 0.5f),
                    Length = length * 0.82f * ends * view.Models,
                };
                string unit = index % 4 == 3 ? "ifv" : "truck_logistics";
                _tools.Units.Add(unit, _scene.Track.Pusher.CountryId, pose);
                Trail(pose, view);
            }
        }

        private void Trail(UnitPose pose, WarView view)
        {
            if (Random.value < view.Traffic * 2.2f)
            {
                float length = view.Unit;
                var back = new Vector3(pose.Heading.x, 0f, pose.Heading.y) * (length * 0.5f);
                var form = (Dust, new Vector3(1.2f, length * 0.1f, length * 0.5f));
                Vector3 spot = pose.Position - back + Vector3.up * (length * 0.05f);
                _tools.Effects.Drift(FxKind.Dust, spot, Vector3.up * (length * 0.1f), form);
            }
        }
    }
}
