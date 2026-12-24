using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ArrowActor
    {
        private readonly FrontScene _scene;
        private readonly RouteActor _routes;
        private readonly float[] _alphas = new float[4];
        private float _flow;
        private float _push;
        private float _growth;

        public ArrowActor(FrontScene scene, RouteActor routes)
        {
            _scene = scene;
            _routes = routes;
        }

        public void Restart() => _growth = 0f;

        public void Step(WarView view, WarArrows arrows)
        {
            FrontTrack track = _scene.Track;
            Animate(track, view);
            if (view.Arrows < 0.01f)
            {
                return;
            }

            float width = Width(view);
            int second = _scene.GroupCount >= 3 ? _scene.GroupCount - 1 : 1;
            for (int index = 0; index < _scene.Groups.Length; index++)
            {
                bool isMain = (index == 0 || index == second) && index < _scene.GroupCount;
                bool isOn = isMain && HasGround(track);
                _alphas[index] = Mathf.Lerp(_alphas[index], isOn ? 1f : 0f, WarView.Damp(3f, view.Delta));
                AddLand(index, width, view, arrows);
            }

            AddSea(width, view, arrows);
        }

        private void Animate(FrontTrack track, WarView view)
        {
            float goal = track.IsOver ? 0f : track.IsStalled ? 0.35f : view.IsMoving ? 1f : 0.75f;
            _push = Mathf.Lerp(_push, goal, WarView.Damp(2f, view.Delta));
            _flow += view.Delta * (track.IsStalled ? 0f : view.IsMoving ? 0.9f : 0.35f);
            _growth = Mathf.Min(1f, _growth + view.Delta * 0.8f);
        }

        private static bool HasGround(FrontTrack track) =>
            !track.IsOver && (!track.Field.IsLanding || track.Progress > 0.06f);

        private float Width(WarView view)
        {
            float attack = _scene.Track.Amount(force => force.Troops, true);
            float defend = _scene.Track.Amount(force => force.Troops, false);
            WarArrowConfig arrow = view.Config.arrow;
            float share = attack / Mathf.Max(attack + defend, 0.001f);
            float width = view.Unit * (arrow.widthBase + arrow.widthTroops * share);
            float low = arrow.widthMinPoints * view.UnitsPerPoint;
            float high = arrow.widthMaxPoints * view.UnitsPerPoint;
            return Mathf.Clamp(width, low, high) * (0.85f + 0.15f * _push);
        }

        private void AddLand(int index, float width, WarView view, WarArrows arrows)
        {
            WarLine route = _scene.Groups[index].Route;
            float alpha = _alphas[index] * view.Arrows * (0.55f + 0.45f * _push);
            if (route.Count < 2 || alpha < 0.01f)
            {
                return;
            }

            WarArrowConfig arrow = view.Config.arrow;
            float reach = Mathf.Max(view.Unit * arrow.lengthUnits, arrow.lengthMinPoints * view.UnitsPerPoint);
            float shown = Mathf.Min(route.Length, Mathf.Max(reach, width * 4f));
            float bob = view.IsMoving ? 0f : (0.5f + 0.5f * Mathf.Sin(view.Time * 1.8f)) * width * 0.25f;
            Vector4 color = _scene.PusherColor;
            color.w = alpha;
            var spec = new ArrowSpec
            {
                Path = route,
                From = route.Length - shown,
                Until = route.Length - shown + shown * Mathf.Lerp(0.3f, 1f, _growth) - bob,
                Width = Mathf.Min(width, shown * 0.3f),
                Lift = view.Unit * arrow.liftUnits,
                Flow = _flow,
                Color = color,
            };
            arrows.Add(spec, view.UnitsPerPoint);
        }

        private void AddSea(float width, WarView view, WarArrows arrows)
        {
            FrontTrack track = _scene.Track;
            if (!track.Field.IsLanding || _routes.SeaLane.Count < 2 || track.IsOver)
            {
                return;
            }

            float length = _routes.SeaLane.Length;
            Vector4 color = _scene.PusherColor;
            color.w = view.Arrows * _scene.Fade * (track.IsStalled ? 0.4f : 0.95f);
            var spec = new ArrowSpec
            {
                Path = _routes.SeaLane,
                From = length * 0.04f,
                Until = length * Mathf.Lerp(0.35f, 1f, _growth),
                Width = Mathf.Min(width * 0.75f, length * 0.2f),
                Lift = _routes.IsFar ? length * 0.16f : view.Unit * 0.4f,
                Flow = _flow,
                Color = color,
                IsDashed = true,
                IsSea = !_routes.IsFar,
            };
            arrows.Add(spec, view.UnitsPerPoint);
        }
    }
}
