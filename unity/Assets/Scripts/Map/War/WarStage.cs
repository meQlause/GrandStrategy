using System;
using System.Collections.Generic;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class WarStage : MonoBehaviour
    {
        private const float MaxStep = 0.05f;

        private WarStageConfig _config;
        private WorldMap25D _map;
        private MapCamera25D _camera;
        private GameSession _session;
        private LivingWorld3D _living;
        private ProvinceLayout _layout;
        private WarReplay _replay;
        private WarDirector _director;
        private WarView _view;
        private WarTools _tools;
        private FxPool _pool;
        private WarArrows _arrows;
        private FrontRibbon _ribbon;
        private WarBanners _banners;
        private WarUniforms _uniforms;
        private readonly ViewCull _cull = new ViewCull();
        private readonly List<FrontActor> _near = new List<FrontActor>();

        public event Action<WarMoment> Reached;

        public Func<bool> IsSoundOn { get; set; } = () => true;
        public bool IsReady => _director != null;

        internal WarTools Tools => _tools;

        public void Initialize(WorldMap25D map, MapCamera25D camera, GameSession session, LivingWorld3D living)
        {
            _map = map;
            _camera = camera;
            _session = session;
            _living = living;
            WarGrid grid = WarGrid.FromTexture(map.IdTexture);
            if (grid == null || session.Sim == null)
            {
                enabled = false;
                return;
            }

            _config = WarStageConfig.Load();
            BuildDrawers();
            _layout = new ProvinceLayout(grid, map.Table, session.Sim.Countries);
            _tools = BuildTools(grid);
            _replay = new WarReplay(session, _config.replay);
            _director = new WarDirector(_replay, map, _tools);
            _replay.Reached += OnReached;
            _replay.Restarted += OnRestarted;
            session.WeekPassed += _replay.Record;
            session.StateChanged += _replay.Commit;
        }

        private void OnDestroy()
        {
            if (_replay != null)
            {
                _session.WeekPassed -= _replay.Record;
                _session.StateChanged -= _replay.Commit;
                WarUniforms.Clear();
            }
        }

        private void BuildDrawers()
        {
            WarFxConfig effects = _config.effects;
            _view = new WarView(_config, _camera.View);
            _pool = new FxPool(ProfileMode.IsMobile ? effects.particlesMobile : effects.particlesDesktop);
            _arrows = new WarArrows(_map.Surface);
            _ribbon = new FrontRibbon(_map.Surface);
            _banners = new WarBanners();
            _uniforms = new WarUniforms(_config.ground);
        }

        private WarTools BuildTools(WarGrid grid)
        {
            return new WarTools
            {
                Config = _config,
                Units = new WarUnits(_living.Units, _session, _config, _cull),
                Effects = new FxRecipes(_pool, _config.effects.density),
                Sounds = new WarSounds(gameObject, _config.sounds),
                Routes = new RoutePlanner(grid),
                Grid = grid,
                Layout = _layout,
                PlayerId = () => _session.PlayerCountryId,
                Cities = new WarCities(_map.Table),
                Sea = new SeaSpots(_map.Land),
            };
        }

        private void LateUpdate()
        {
            float delta = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            _replay.Advance(Time.unscaledDeltaTime);
            _view.Update(_camera.Target, delta, _living.LowGraphicsMode);
            _view.Follow(_replay);
            _director.Sync();
            _cull.Update(_camera.View, new Rect());
            _tools.Sounds.IsOn = IsSoundOn();
            StepActors();
            _pool.Step(delta);
            Present();
        }

        private void StepActors()
        {
            RankNear();
            _arrows.Begin();
            _ribbon.Begin();
            _tools.Units.Begin(_view);
            WarScaleConfig scale = _config.scale;
            int live = ProfileMode.IsMobile ? scale.liveFrontsMobile : scale.liveFrontsDesktop;
            float heat = 0f;
            for (int index = 0; index < _near.Count; index++)
            {
                FrontActor actor = _near[index];
                bool isLive = index < live && _view.Models > 0f && actor.Gap(_view.Target) < _view.Distance * 1.6f;
                actor.Step(_view, _arrows, isLive);
                heat = isLive ? Mathf.Max(heat, actor.Scene.Heat) : heat;
                if (actor.Scene.Track.Field != null)
                {
                    _ribbon.Add(actor.Scene, _view);
                }
            }

            _tools.Sounds.Update(_view, heat);
            _arrows.Finish();
            _ribbon.Finish();
        }

        private void RankNear()
        {
            _near.Clear();
            _near.AddRange(_director.Actors);
            _near.AddRange(_director.Ending);
            _near.Sort((first, second) => first.Gap(_view.Target).CompareTo(second.Gap(_view.Target)));
        }

        private void Present()
        {
            _uniforms.Push(_director.Actors, _view, _director.HasGround);
            _ribbon.Draw();
            _tools.Units.Draw();
            _arrows.Draw();
            _banners.Draw(_view);
            _pool.Draw(_camera.View.transform);
        }

        private void OnReached(WarMoment moment)
        {
            _director.MarkDirty();
            if (moment.Kind == WarMomentKind.Captured)
            {
                Celebrate(moment);
            }

            Reached?.Invoke(moment);
        }

        private void Celebrate(WarMoment moment)
        {
            int[] cells = _layout.CellsOf(moment.ProvinceId);
            if (cells.Length == 0)
            {
                return;
            }

            Vector2 spot = _layout.MiddleOf(moment.ProvinceId);
            float height = Mathf.Max(0f, _map.Surface.HeightAt(spot.x, spot.y));
            Color color = _map.Colors.Of(moment.ActorId);
            _banners.Raise(new Vector3(spot.x, height, spot.y), new Vector4(color.r, color.g, color.b, 1f));
            _uniforms.Sweep(spot, Mathf.Sqrt(cells.Length) * _tools.Grid.CellSize);
            if (Vector2.Distance(spot, _view.Target) < _view.Distance * 1.6f)
            {
                _tools.Sounds.Play("capture");
            }
        }

        private void OnRestarted()
        {
            _director.Reset();
            _pool.Clear();
            _banners.Clear();
        }
    }
}
