using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityMeshLayer
    {
        private const float ForgetSeconds = 20f;
        private const float LeaveSlack = 1.1f;

        private static readonly int ClockId = Shader.PropertyToID("_CityClock");
        private static readonly int LookId = Shader.PropertyToID("_CityLook");
        private static readonly int NearId = Shader.PropertyToID("_CityNear");

        private readonly CityLayerContext _context;
        private readonly LandGrowth _land;
        private readonly PropRegistry _registry;
        private readonly CityFormConfig _config;
        private readonly Material _material;
        private readonly CityTraffic _traffic;
        private Task<CityAtlas> _start;
        private CityAtlas _atlas;
        private CityChunkPlan _plan;
        private CityWorks _works;
        private CitySceneBook _scenes;
        private bool _isIdle;

        private CityMeshLayer(LandGrowth land, CityLayerContext context, MapPropsLayer props, CityFormConfig config)
        {
            _land = land;
            _context = context;
            _config = config;
            _registry = props.Plan.Registry;
            _traffic = new CityTraffic(props.Plan, config);
            _material = new Material(Resources.Load<Shader>("Map/AtlasCityLit"));
            var look = new Vector4(config.view.growSeconds, config.view.windowSize, 0f, 0f);
            Shader.SetGlobalVector(LookId, look);
        }

        public bool IsShown { get; private set; }

        private bool IsNear { get; set; }

        public bool HasTrees => IsShown && _plan.Shown.Any(chunk => chunk.Metro == null);

        public float NearReach => IsNear ? _config.view.reachScale : 0f;

        public IReadOnlyCollection<string> Replaced => _config.view.replaced;

        public CityStreetFinder Streets() => IsShown ? new CityStreetFinder(_plan, _works, _scenes.Now) : null;

        public static CityMeshLayer Start(LandGrowth land, CityLayerContext context, MapPropsLayer props)
        {
            CityFormConfig config = CityFormConfig.Load();
            bool canRun = land != null && context.Field != null && config != null;
            return canRun ? new CityMeshLayer(land, context, props, config) : null;
        }

        public void Refresh(Vector3 eye, float zoom)
        {
            float limit = _config.view.zoomMax * (IsShown ? LeaveSlack : 1f);
            if (zoom > limit || !IsReady())
            {
                Hide();
                return;
            }

            IsNear = true;
            _isIdle = false;
            _scenes.Refresh();
            _plan.Refresh(_context.Cull, eye);
            _plan.Forget(Time.unscaledTime - ForgetSeconds);
            IsShown = IsShown || _plan.Shown.All(chunk => chunk.IsBuilt);
            Shader.SetGlobalFloat(NearId, IsShown ? _config.view.groundFade : 0f);
            _traffic.Refresh(_plan.Shown, _works, NewJob(default, _scenes.Now));
        }

        public void Tick()
        {
            Shader.SetGlobalFloat(ClockId, Time.unscaledTime);
            if (_plan == null)
            {
                return;
            }

            for (int count = 0; count < _config.view.uploads && _works.TryTake(out CityWork work); count++)
            {
                work.Chunk.Finish(work, _context.Parent, _material);
                work.Chunk.View.SetVisible(_plan.Shown.Contains(work.Chunk));
            }

            foreach (CityChunk chunk in _plan.Shown)
            {
                if (_isIdle || _works.IsFull)
                {
                    return;
                }

                Order(chunk);
            }

            _isIdle = true;
        }

        public void Hide()
        {
            if (IsNear)
            {
                IsShown = false;
                IsNear = false;
                _plan.HideAll();
                _registry.Traffic.Clear();
                Shader.SetGlobalFloat(NearId, 0f);
            }
        }

        private bool IsReady()
        {
            if (_plan != null || !_land.IsReady)
            {
                return _plan != null;
            }

            if (_start == null)
            {
                var ground = new WorldCityGround(_context.Map, _context.Field, _land);
                var towns = new CityTowns(_land);
                _start = Task.Run(() => CityAtlas.Build(ground, _config, towns));
            }

            if (_start.IsCompleted)
            {
                _atlas = _start.GetAwaiter().GetResult();
                _works = new CityWorks(_atlas, ProfileMode.IsMobile);
                _scenes = new CitySceneBook(_land, _context, _config.view);
                _plan = new CityChunkPlan(_atlas, ProfileMode.IsMobile);
            }

            return _plan != null;
        }

        private void Order(CityChunk chunk)
        {
            List<Vector3> keeps = _registry.Kept.Where(keep => Touches(keep, chunk.Window)).ToList();
            int sign = SignOf(keeps);
            float rested = Time.unscaledTime - _config.view.restSeconds;
            if (chunk.IsBusy || !chunk.IsStale(_scenes.Now, sign, rested))
            {
                return;
            }

            CityLayout layout = null;
            if (chunk.Metro != null && !_works.TryLayout(chunk.Metro, out layout))
            {
                return;
            }

            CityJob job = NewJob(chunk.Window, _scenes.Now, keeps);
            job.Detail = chunk.Wanted;
            job.Stamp = Time.unscaledTime;
            job.Before = chunk.IsBuilt && chunk.Shown == chunk.Wanted ? chunk.Signs : null;
            var work = new CityWork
            {
                Chunk = chunk,
                Layout = layout,
                Job = job,
                Scenes = _scenes.Now,
            };
            work.KeepSign = sign;
            _works.Start(work);
        }

        private CityJob NewJob(Rect window, CityScene[] scenes, List<Vector3> keeps = null)
        {
            return new CityJob(scenes, keeps ?? new List<Vector3>(), _atlas.Palettes) { Window = window };
        }

        private static bool Touches(Vector3 keep, Rect window)
        {
            var box = new Rect(keep.x - keep.z, keep.y - keep.z, keep.z * 2f, keep.z * 2f);
            return box.Overlaps(window);
        }

        private static int SignOf(List<Vector3> keeps)
        {
            int sign = keeps.Count;
            foreach (Vector3 keep in keeps)
            {
                sign = unchecked((sign * 31) + keep.GetHashCode());
            }

            return sign;
        }
    }
}
