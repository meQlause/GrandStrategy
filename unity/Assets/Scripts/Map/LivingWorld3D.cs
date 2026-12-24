using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class LivingWorld3D : MonoBehaviour
    {
        private const float ZoomRevealThreshold = 0.48f;
        private const float RefreshSeconds = 0.22f;

        [SerializeField]
        private GroundingSettings _settings = new GroundingSettings();

        private WorldMap25D _map;
        private MapCamera25D _camera;
        private CityLayer _cities;
        private MapPropsLayer _props;
        private PropLocator _locator;
        private ForestLayer _forests;
        private LandGrowth _land;
        private CityMeshLayer _towns;
        private KitConfig _kit;
        private ForestField _field;
        private MapCameraConfig _limits;
        private readonly ViewCull _cull = new ViewCull();
        private float _refreshTimer;

        public bool LowGraphicsMode { get; set; }

        internal UnitLibrary Units => _props.Plan.Units;

        internal PropRegistry Registry => _props.Plan.Registry;

        internal CityStreetFinder Streets() => _towns?.Streets();

        public string Describe()
        {
            int tiles = _forests != null ? _forests.TileCount : 0;
            int triangles = _forests != null ? _forests.TriangleCount() : 0;
            string props = _props != null ? _props.Describe() : "PROPS none";
            return "KIT_STATS forest_tiles=" + tiles + " forest_triangles=" + triangles + " " + props;
        }

        public string RunAudit()
        {
            string props = PropAudit.Run(_props, _cities, _map);
            return PlacementAudit.Run(_map, _settings, _kit, _field) + props;
        }

        public bool Locate(string name, Vector3 origin, float zoom, out Vector3 found)
        {
            _locator ??= new PropLocator(_props, _cities);
            return _locator.Find(name, origin, zoom, out found);
        }

        public void BeginTrace()
        {
            _locator ??= new PropLocator(_props, _cities);
            _locator.Begin();
        }

        public bool FinishTrace(string name, out Vector3 found)
        {
            return _locator.Finish(name, _camera.Target, out found);
        }

        public void Initialize(WorldMap25D map, MapCamera25D camera, GameSession session)
        {
            _map = map;
            _camera = camera;
            var grounding = new PropGrounding(map.Surface, map.Land, _settings);
            _kit = KitConfig.Load();
            var assets = new KitAssets(_kit);
            new PropHeightField(map.Surface).Bind();
            MapAssetsConfig mapConfig = MapAssetsConfig.Load();
            camera.Configure(mapConfig.camera);
            _limits = mapConfig.camera;
            _cull.Prefetch = _limits.prefetch;
            var state = new MapState(session);
            _field = ForestField.Build(_kit.forest);
            var context = new CityLayerContext
            {
                Map = map,
                Session = session,
                Assets = assets,
                Grounding = grounding,
                Settings = _settings,
                Parent = transform,
                DecalMesh = DecalGrid.Create(1f, _kit.city.decal.grid),
                Future = new FutureStyleRule(state, mapConfig.futureStyle),
                State = state,
                MapConfig = mapConfig,
                Field = _field,
                Cull = _cull,
            };
            _cities = new CityLayer(context);
            _props = new MapPropsLayer(context, _cities);
            StartLand(context);
        }

        private void StartLand(CityLayerContext context)
        {
            _land = LandGrowth.Start(context.Map, context.Session);
            _towns = CityMeshLayer.Start(_land, context, _props);
            if (_field != null)
            {
                _forests = new ForestLayer(context.Assets, _field, context.Grounding, transform) { Land = _land };
            }
        }

        private void OnDestroy()
        {
            _land?.Close();
        }

        private void RefreshTowns()
        {
            if (_towns != null)
            {
                _towns.Refresh(_camera.View.transform.position, _camera.Zoom);
                _cities.IsGroundOnly = _towns.IsShown;
                _props.SetCities(_towns);
            }
        }

        private void RefreshForests()
        {
            bool isReplaced = _towns != null && _towns.HasTrees;
            if (isReplaced)
            {
                _forests?.Clear();
                return;
            }

            _forests?.Refresh(_cull, _camera.Target, _camera.Zoom);
        }

        private void Update()
        {
            if (_map == null || _camera == null)
            {
                return;
            }

            _land?.Tick();
            _cull.Update(_camera.View, GroundRect());
            if (LowGraphicsMode || _camera.Zoom > ZoomRevealThreshold)
            {
                _cities.HideAll();
                _forests?.Clear();
                _towns?.Hide();
                _props.Reset();
                return;
            }

            _refreshTimer -= Time.unscaledDeltaTime;
            if (_refreshTimer <= 0f)
            {
                _refreshTimer = RefreshSeconds;
                RefreshTowns();
                _cities.Refresh(_camera.Zoom);
                _props.Refresh(_camera.Zoom);
                RefreshForests();
            }

            _towns?.Tick();
            _props.Animate(Time.unscaledTime);
        }

        private Rect GroundRect()
        {
            Rect local = MapCameraPose.Footprint(_limits, _camera.Zoom, _camera.View);
            Vector3 target = _camera.Target;
            return new Rect(local.x + target.x, local.y + target.z, local.width, local.height);
        }
    }
}
