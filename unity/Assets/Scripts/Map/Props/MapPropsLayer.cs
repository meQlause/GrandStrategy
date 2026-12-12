using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapPropsLayer
    {
        private readonly PlanContext _plan;
        private readonly PropBatch _dynamic;
        private readonly SitePlanner _sites;
        private readonly NetworkPlanner _networks;
        private readonly ShipPlanner _ships;
        private readonly AirPlanner _air;
        private readonly MoverAnimator _movers;
        private readonly PlumeField _plumes;
        private readonly CityLayer _cities;
        private Vector3 _lastTarget;
        private object _lastStamp;
        private int _lastLevel = -1;

        public MapPropsLayer(CityLayerContext context, CityLayer cities)
        {
            MapAssetsConfig config = context.MapConfig;
            _dynamic = new PropBatch(context.Cull);
            var units = new UnitLibrary(context.Map.Colors, context.State);
            var materials = new PropMaterials(context.Assets, config.anim.propSnapKit, config.siteDecal);
            _plan = new PlanContext
            {
                Config = config,
                Profile = config.Profile(Application.isMobilePlatform),
                State = context.State,
                Terrain = new PropTerrain(context.Map, context.Grounding, context.Settings),
                Meshes = new PropMeshes(),
                Units = units,
                Materials = materials,
                Statics = new PropBatch(context.Cull),
                Registry = new PropRegistry(),
                Field = context.Field,
                DecalMesh = new PropMesh(context.DecalMesh, Matrix4x4.identity),
                Styles = new CityStyles(context.Assets.Config.city),
                Future = context.Future,
                Occupancy = new Occupancy(),
                TierRadius = context.Assets.Config.city.tierRadiusKit,
            };
            _cities = cities;
            _sites = new SitePlanner(_plan);
            _networks = new NetworkPlanner(_plan, new LinkGraph(cities.Cities, cities.Positions, config));
            _ships = new ShipPlanner(_plan);
            _air = new AirPlanner(_plan);
            _movers = new MoverAnimator(materials, _dynamic, config.anim, new UnitDrawer(units, _dynamic));
            _plumes = new PlumeField(materials, _dynamic);
        }

        public PlanContext Plan => _plan;

        public string Describe()
        {
            PropRegistry registry = _plan.Registry;
            return "PROPS sites="
                + _sites.Placed
                + " segments="
                + _networks.Segments
                + " movers="
                + registry.Movers.Count
                + " rotors="
                + registry.Rotors.Count
                + " cranes="
                + registry.Cranes.Count
                + " plumes="
                + registry.Emitters.Count
                + " ports="
                + registry.Ports.Count
                + " airports="
                + registry.Airports.Count
                + " triangles="
                + _plan.Statics.Triangles
                + " drawn_triangles="
                + (_plan.Statics.DrawnTriangles + _dynamic.DrawnTriangles);
        }

        public void Reset()
        {
            _lastLevel = -1;
        }

        public void Refresh(Vector3 target, float zoom)
        {
            int level = LevelOf(zoom);
            MapLevel config = _plan.Config.levels[level];
            float radius = config.radius * _plan.Profile.radiusScale;
            float moved = Vector2.Distance(new Vector2(target.x, target.z), new Vector2(_lastTarget.x, _lastTarget.z));
            bool isStale = level != _lastLevel || _plan.State.Stamp != _lastStamp;
            if (!isStale && moved < radius * _plan.Config.anim.refreshMove)
            {
                return;
            }

            _lastLevel = level;
            _lastTarget = target;
            _lastStamp = _plan.State.Stamp;
            Rebuild(target, level, radius);
        }

        public void Rebuild(Vector3 target, int level, float radius)
        {
            _plan.Level = level;
            _plan.Scale = _plan.Config.levels[level].scale;
            _plan.Radius = radius;
            _plan.Target = new Vector3(target.x, 0f, target.z);
            _plan.Materials.ApplyLevel(_plan.Scale);
            _plan.Statics.Clear();
            _plan.Registry.Clear();
            _sites.Plan(_cities);
            _ships.Plan();
            _air.Plan();
            _networks.Plan();
        }

        public void Animate(float time)
        {
            float margin = _plan.Config.camera.cullMargin * _plan.Scale;
            _dynamic.Margin = margin;
            _plan.Statics.Margin = margin;
            _dynamic.Clear();
            _movers.Animate(_plan.Registry, time);
            float plume = _plan.Config.levels[Mathf.Max(_lastLevel, 0)].plumeScale * _plan.Config.exaggeration.plume;
            _plumes.Animate(_plan.Registry.Emitters, time, plume);
            _plan.Statics.Draw();
            _dynamic.Draw();
        }

        public int LevelOf(float zoom)
        {
            MapLevel[] levels = _plan.Config.levels;
            for (int index = 0; index < levels.Length; index++)
            {
                if (zoom <= levels[index].maxZoom)
                {
                    return index;
                }
            }

            return levels.Length - 1;
        }
    }
}
