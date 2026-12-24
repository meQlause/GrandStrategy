using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontActor
    {
        private const float Gone = 0.02f;

        private readonly ArmyActor _army;
        private readonly ConvoyActor _convoy;
        private readonly AirActor _air;
        private readonly SeaActor _sea;
        private readonly MissileActor _missiles;
        private readonly RouteActor _routes;
        private readonly ArrowActor _arrows;
        private readonly LineFx _effects;
        private string _goal = string.Empty;

        public FrontActor(FrontTrack track, WorldMap25D map, WarTools tools)
        {
            Scene = new FrontScene(track, map);
            _army = new ArmyActor(Scene, tools);
            _convoy = new ConvoyActor(Scene, tools);
            _routes = new RouteActor(Scene, tools);
            _air = new AirActor(Scene, tools, _army.Guns, _routes);
            _sea = new SeaActor(Scene, tools, _army.Guns, _routes);
            _missiles = new MissileActor(Scene, tools);
            _arrows = new ArrowActor(Scene, _routes);
            _effects = new LineFx(Scene, tools);
        }

        public FrontScene Scene { get; }
        public bool IsGone => Scene.Track.IsOver && Scene.Fade < Gone;

        public float Gap(Vector2 target)
        {
            if (Scene.Track.Field == null)
            {
                return float.MaxValue;
            }

            return Vector2.Distance(Scene.HasCenter ? Scene.Center : Scene.Track.Field.Entry, target);
        }

        public void Refresh(ContourTracer tracer, bool isRebuilt)
        {
            Scene.Retrace(tracer, isRebuilt);
            if (!isRebuilt || Scene.Track.Field == null)
            {
                return;
            }

            _routes.Rebase();
            if (_goal != Scene.Track.Field.GoalId)
            {
                _goal = Scene.Track.Field.GoalId;
                _sea.Restart();
                _arrows.Restart();
            }
        }

        public void Step(WarView view, WarArrows arrows, bool isLive)
        {
            Scene.Update(view);
            if (Scene.Track.Field == null)
            {
                return;
            }

            _routes.Step(view);
            _arrows.Step(view, arrows);
            _effects.Signal(view);
            if (!isLive)
            {
                return;
            }

            _effects.Step(view);
            _missiles.Step(view);
            if (view.Models > 0.02f)
            {
                _army.Step(view);
                _convoy.Step(view);
                _air.Step(view);
                _sea.Step(view);
            }
        }
    }
}
