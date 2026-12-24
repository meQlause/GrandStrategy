using System;
using System.Collections.Generic;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class CrisisStage : MonoBehaviour
    {
        private const float MaxStep = 0.05f;
        private const float RankSeconds = 0.25f;

        private readonly ViewCull _cull = new ViewCull();
        private readonly List<Vector3> _pads = new List<Vector3>();
        private WorldMap25D _map;
        private MapCamera25D _camera;
        private GameSession _session;
        private LivingWorld3D _living;
        private CrisisStageConfig _config;
        private CrisisBook _book;
        private CrisisDirector _director;
        private CrisisTools _tools;
        private CrisisLens _lens;
        private CrisisPaths _paths;
        private CrisisPulse _pulse;
        private CrisisPace _pace;
        private WarView _view;
        private FxPool _pool;
        private float _rankTimer;
        private float _placedHead;

        public bool IsReady => _director != null;

        public void Initialize(WorldMap25D map, MapCamera25D camera, GameSession session, LivingWorld3D living)
        {
            WarTools war = TryGetComponent(out WarStage stage) ? stage.Tools : null;
            if (war == null)
            {
                enabled = false;
                return;
            }

            _map = map;
            _camera = camera;
            _session = session;
            _living = living;
            _config = CrisisStageConfig.Load();
            _view = new WarView(war.Config, camera.View);
            _lens = new CrisisLens(_config.scale);
            _pace = new CrisisPace(session, _config.pace);
            BuildTools(war);
            _paths = new CrisisPaths(_tools.Places);
            _pulse = new CrisisPulse(_tools);
            _book = new CrisisBook(session, _config);
            _director = new CrisisDirector(_book, _tools, () => _session.PlayerCountryId);
            session.WeekPassed += OnWeek;
            session.StateChanged += _book.Read;
        }

        private void OnDestroy()
        {
            if (_book != null)
            {
                _session.WeekPassed -= OnWeek;
                _session.StateChanged -= _book.Read;
                CrisisZones.Clear();
            }
        }

        private void BuildTools(WarTools war)
        {
            var budget = new CrisisBudget(_config.budget, ProfileMode.IsMobile);
            _pool = new FxPool(budget.Particles);
            _tools = new CrisisTools
            {
                Config = _config,
                Budget = budget,
                Places = new CrisisPlaces(_map, war),
                Draw = new CrisisDraw(_cull, _living.Units.Materials.Shadow),
                Zones = new CrisisZones(_config.ground, _config.budget.zones),
                Effects = new FxRecipes(_pool, _config.pace.particleDensity),
                Units = new WarUnits(_living.Units, _session, war.Config, _cull),
                Routes = war.Routes,
                Registry = _living.Registry,
            };
        }

        private void OnWeek()
        {
            _pace.Tick();
            _book.Read();
        }

        private void LateUpdate()
        {
            float delta = Mathf.Min(Time.unscaledDeltaTime, MaxStep);
            _view.Update(_camera.Target, delta, _living.LowGraphicsMode);
            _lens.Update(_view, _pace.Step(delta), _living.LowGraphicsMode);
            _cull.Update(_camera.View, new Rect());
            _director.Sync();
            _rankTimer -= delta;
            if (_rankTimer <= 0f)
            {
                _rankTimer = RankSeconds;
                _director.Rank(_lens, _pace.Week);
                Place();
            }

            StepScenes(delta);
            _pool.Step(_lens.Delta);
            Present();
        }

        private void Place()
        {
            CityStreetFinder finder = _living.Streets();
            bool isResized = !Mathf.Approximately(_placedHead, _lens.SquareHead);
            _placedHead = _lens.SquareHead;
            _pads.Clear();
            foreach (CrisisScene scene in _director.Live)
            {
                scene.Square = Mathf.Max(1f, scene.Case.Scene.square) * _lens.SquareHead;
                scene.CampSpan = scene.Case.Scene.camp * _lens.SquareHead;
                bool isWaiting = finder != null && !scene.HasStreets && scene.Case.Scene.square > 0f;
                if (isResized || isWaiting || !scene.IsPlaced)
                {
                    _paths.Settle(scene, isWaiting || scene.HasStreets ? finder : null, _director.Live);
                    scene.IsPlaced = true;
                }

                foreach (CrisisPart part in scene.Parts)
                {
                    part.Reserve(_lens, _pads);
                }
            }

            _living.Registry.Keep(_pads);
        }

        private void StepScenes(float delta)
        {
            _tools.Draw.Begin(_lens);
            _tools.Units.Begin(_view);
            _tools.Zones.Begin();
            _tools.Budget.Begin();
            _tools.Registry.Hushed.Clear();
            foreach (CrisisScene scene in _director.Live)
            {
                scene.Update(delta, _pace.Week);
                Hush(scene);
                foreach (CrisisPart part in scene.Parts)
                {
                    part.Update(_lens);
                }
            }

            _pulse.Step(_director.Entries, _lens);
        }

        private void Hush(CrisisScene scene)
        {
            float kept = Mathf.Lerp(1f, scene.Case.Scene.traffic, scene.Power * (1f - scene.Progress));
            if (kept < 1f)
            {
                _tools.Registry.Hushed.Add(new Vector4(scene.Spot.x, scene.Spot.y, scene.Reach, kept));
            }
        }

        private void Present()
        {
            _tools.Zones.Push(_lens);
            _tools.Draw.Draw();
            _tools.Units.Draw();
            _pool.Draw(_camera.View.transform);
        }
    }
}
