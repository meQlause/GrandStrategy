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
        private readonly ViewCull _cull;
        private Rect _planned;
        private object _lastStamp;
        private int _lastLevel = -1;
        private int _lastSettled;

        public MapPropsLayer(CityLayerContext context, CityLayer cities)
        {
            MapAssetsConfig config = context.MapConfig;
            _cull = context.Cull;
            _dynamic = new PropBatch(context.Cull);
            var units = new UnitLibrary(context.Map.Colors, context.State);
            var materials = new PropMaterials(context.Assets, config.anim.propSnapKit, config.siteDecal);
            _plan = new PlanContext
            {
                Config = config,
                Profile = config.Profile(ProfileMode.IsMobile),
                State = context.State,
                Terrain = new PropTerrain(context.Map, context.Grounding, context.Settings),
                Meshes = new PropMeshes(new CivilLibrary(units.Style, materials), new ForgeWorkshop(units, materials)),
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

        public void SetCities(CityMeshLayer cities)
        {
            if (_plan.CityReach != cities.NearReach)
            {
                _plan.CityReach = cities.NearReach;
                _plan.Replaced = cities.Replaced;
                Reset();
            }
        }

        public void Refresh(float zoom)
        {
            int level = LevelOf(zoom);
            bool isStale =
                level != _lastLevel
                || _plan.State.Stamp != _lastStamp
                || _plan.Units.Forge.Settled != _lastSettled
                || !ViewCull.Covers(_planned, _cull.Ground);
            if (!isStale)
            {
                return;
            }

            _lastLevel = level;
            _lastStamp = _plan.State.Stamp;
            _lastSettled = _plan.Units.Forge.Settled;
            _planned = _cull.Padded;
            Rebuild(_planned, _cull.Ground, level);
        }

        public void Rebuild(Rect window, Rect visible, int level)
        {
            _plan.Level = level;
            _plan.Scale = _plan.Config.levels[level].scale;
            _plan.Window = window;
            _plan.Visible = visible;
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
