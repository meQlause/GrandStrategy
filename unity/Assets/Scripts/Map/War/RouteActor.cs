using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class RouteActor
    {
        private const int Blend = 44;
        private const float SeaClearance = 0.05f;

        private readonly FrontScene _scene;
        private readonly WarTools _tools;
        private readonly WarLine _fresh = new WarLine();
        private readonly WarLine _merged = new WarLine();
        private float _timer;
        private int _next;
        private string _pusher = string.Empty;

        public RouteActor(FrontScene scene, WarTools tools)
        {
            _scene = scene;
            _tools = tools;
        }

        public Vector2 Staging { get; private set; }
        public WarLine SeaLane { get; } = new WarLine();
        public bool HasSeaLane { get; private set; }
        public bool IsFar { get; private set; }

        public void Rebase()
        {
            FrontTrack track = _scene.Track;
            FrontField field = track.Field;
            HasSeaLane = false;
            if (field == null)
            {
                return;
            }

            Vector2 port = _tools.Cities.Staging(track.Pusher.CountryId, field.Entry, _tools.Config.arrow);
            Staging = field.IsLanding ? field.Entry : port;
            IsFar = false;
            if (field.IsLanding)
            {
                Embark(port, field.Entry);
            }

            if (_pusher != track.Pusher.CountryId)
            {
                _pusher = track.Pusher.CountryId;
                foreach (UnitGroup group in _scene.Groups)
                {
                    group.Route.Clear();
                }
            }
        }

        private void Embark(Vector2 port, Vector2 beach)
        {
            bool isNear = Vector2.Distance(port, beach) <= _tools.Config.arrow.farReach;
            HasSeaLane = isNear && FindLane(port, beach);
            IsFar = !HasSeaLane;
            if (IsFar)
            {
                SeaLane.Clear();
                SeaLane.Add(port);
                SeaLane.Add(Vector2.Lerp(port, beach, 0.5f));
                SeaLane.Add(beach);
                SeaLane.Finish(0);
            }
        }

        public void Step(WarView view)
        {
            _timer -= view.Delta;
            if (_timer > 0f || _scene.GroupCount == 0)
            {
                return;
            }

            _timer = view.IsMoving ? 0.5f : 1.5f;
            _next = (_next + 1) % _scene.GroupCount;
            UnitGroup group = _scene.Groups[_next];
            if (group.IsReady)
            {
                Plan(group, view.Unit);
            }
        }

        private void Plan(UnitGroup group, float unit)
        {
            Vector2 end = group.Spot - group.Normal * (unit * 0.35f);
            if (!_tools.Routes.Find((Staging, end), IsOurs, false, _fresh))
            {
                return;
            }

            Vector2 tip = group.Spot + group.Normal * (unit * 1.25f);
            for (int step = 1; step <= 6; step++)
            {
                _fresh.Add(Vector2.Lerp(end, tip, step / 6f));
            }

            _fresh.Finish(4);
            Merge(group.Route);
        }

        private void Merge(WarLine route)
        {
            _merged.Clear();
            bool isNew = route.Count < 2;
            for (int step = 0; step <= Blend; step++)
            {
                float share = step / (float)Blend;
                Vector2 point = _fresh.Point(_fresh.Length * share);
                _merged.Add(isNew ? point : Vector2.Lerp(route.Point(route.Length * share), point, 0.45f));
            }

            route.Clear();
            for (int step = 0; step < _merged.Count; step++)
            {
                route.Add(_merged.Point(step));
            }

            route.Finish(0);
        }

        private bool IsOurs(int cell)
        {
            Vector2 point = _tools.Grid.Center(cell);
            FrontField field = _scene.Track.Field;
            return field != null && field.Window.Sample(point) <= _scene.Track.Level;
        }

        private bool FindLane(Vector2 port, Vector2 beach)
        {
            float reach = Mathf.Max(1.2f, Vector2.Distance(port, beach) * 0.6f);
            Vector2 way = (beach - port).normalized;
            return _tools.Sea.Near(port, way, reach, out Vector2 start)
                && _tools.Sea.Near(beach, -way, 1.2f, out Vector2 end)
                && _tools.Sea.IsOpen(end, SeaClearance * 0.5f)
                && _tools.Routes.Find((start, end), IsOurs, true, SeaLane);
        }
    }
}
