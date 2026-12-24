using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SiteSpawner
    {
        private const float StationaryReach = 0.0001f;

        private readonly PlanContext _context;
        private readonly SiteExtras _extras;
        private readonly TurbineSpawner _turbines;
        private readonly QuayAlign _quay;

        public SiteSpawner(PlanContext context)
        {
            _context = context;
            _extras = new SiteExtras(context);
            _turbines = new TurbineSpawner(context);
            _quay = new QuayAlign(context);
        }

        public bool Spawn(MapSite site, SitePlacement place, SpawnInfo info)
        {
            float scale = _context.Scale * site.scale * Mathf.Lerp(site.sizeLow, site.sizeHigh, info.Fraction);
            bool isSea = site.kind == "sea";
            SitePlacement aligned = site.kind == "coast" ? _quay.Align(site, place, scale) : place;
            bool placed =
                aligned.IsValid
                && (
                    site.rotor != ""
                        ? _turbines.Spawn(site, aligned, scale, isSea)
                        : SpawnModel(site, aligned, info, scale)
                );
            if (placed)
            {
                _context.Occupancy.Add(aligned.Position.x, aligned.Position.z, site.footprint * scale);
                _context.Audit?.Record(aligned.Position, isSea, site.id);
                KeepGround(aligned.Position, isSea ? 0f : site.footprint * scale);
            }

            return placed;
        }

        private void KeepGround(Vector3 position, float radius)
        {
            if (radius > 0f)
            {
                _context.Registry.Grounds.Add(new Vector3(position.x, position.z, radius));
            }
        }

        public void Emit(MapSite site, SitePlacement place)
        {
            _extras.EmitGround(site, place, _context.Scale * site.scale);
        }

        private bool SpawnModel(MapSite site, SitePlacement place, SpawnInfo info, float scale)
        {
            UnitLook look = site.unit != "" ? _context.Units.Look(site.unit, info.Snap, info.CountryId) : null;
            PropMesh mesh = look != null ? look.Model.Lod(0) : ResolveMesh(site, info);
            if (mesh == null)
            {
                return false;
            }

            bool isSea = site.kind == "sea";
            SitePlacement placed = site.padRelief > 0f && !isSea ? WithPad(site, place, scale) : place;
            float lift = isSea ? _context.Config.anim.waterLift : placed.PadHeight;
            Vector3 spot = new Vector3(place.Position.x, lift, place.Position.z);
            AddBody(look, mesh, SiteMaterial(isSea, placed.HasPad), new SpawnSpot(spot, place.Yaw, scale));
            if (site.decal > 0f)
            {
                Matrix4x4 patch = Footprint(mesh, spot, place.Yaw, scale * site.decal);
                _context.Statics.Add(_context.DecalMesh, _context.Materials.Decal, patch);
            }

            _extras.Attach(site, mesh, placed, scale);
            _extras.Register(site, placed, info, scale);
            return true;
        }

        private void AddBody(UnitLook look, PropMesh mesh, Material material, SpawnSpot spot)
        {
            if (look != null)
            {
                _context.Registry.Movers.Add(Stationary(look, spot));
                return;
            }

            Matrix4x4 world = Matrix4x4.TRS(
                spot.Position,
                Quaternion.Euler(0f, spot.Yaw, 0f),
                Vector3.one * spot.Scale
            );
            _context.Statics.Add(mesh, material, world);
        }

        private static PropMover Stationary(UnitLook look, SpawnSpot spot)
        {
            float radians = spot.Yaw * Mathf.Deg2Rad;
            Vector3 heading = new Vector3(Mathf.Cos(radians), 0f, -Mathf.Sin(radians));
            return new PropMover
            {
                From = new Vector3(spot.Position.x, 0f, spot.Position.z),
                End = new Vector3(spot.Position.x, 0f, spot.Position.z) + heading * StationaryReach,
                Scale = spot.Scale,
                Base = spot.Position.y,
                Look = look,
                Mesh = look.Model.Lod(0),
            };
        }

        private SitePlacement WithPad(MapSite site, SitePlacement place, float scale)
        {
            float radius = site.footprint * scale;
            float ground = _context.Terrain.PadHeight(place.Position.x, place.Position.z, radius);
            return place.WithPad(Mathf.Max(ground, _context.Config.anim.waterLift));
        }

        private Material SiteMaterial(bool isSea, bool hasPad)
        {
            if (isSea)
            {
                return _context.Materials.Free;
            }

            return hasPad ? _context.Materials.Pad : _context.Materials.Site;
        }

        private static Matrix4x4 Footprint(PropMesh mesh, Vector3 spot, float yaw, float scale)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 middle = new Vector3(mesh.Bounds.center.x, 0f, mesh.Bounds.center.z) * scale;
            Vector3 half = new Vector3(mesh.Bounds.extents.x * scale, 1f, mesh.Bounds.extents.z * scale);
            return Matrix4x4.TRS(spot + turn * middle, turn, half);
        }

        private PropMesh ResolveMesh(MapSite site, SpawnInfo info)
        {
            string style = _context.Future.Applies(info.Snap) ? "future" : _context.Styles.StyleOf(info.CountryId);
            PropMesh mesh = _context.Meshes.Get(site.model.Replace("{style}", style));
            return mesh ?? _context.Meshes.Get(site.model.Replace("{style}", _context.Styles.StyleOf(info.CountryId)));
        }
    }
}
