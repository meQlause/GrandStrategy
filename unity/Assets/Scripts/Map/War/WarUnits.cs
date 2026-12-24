using System.Collections.Generic;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarUnits
    {
        private const string FreeKeyword = "_UNIT_FREE";
        private const string WreckKey = "wreck";

        private static readonly HashSet<string> Ships = new HashSet<string>
        {
            "frigate",
            "destroyer",
            "carrier",
            "corvette_patrol",
            "amphibious_ship",
            "landing_craft",
        };

        private static readonly Color Charred = new Color(0.07f, 0.06f, 0.05f, 1f);

        private readonly UnitLibrary _library;
        private readonly GameSession _session;
        private readonly PropBatch _batch;
        private readonly Texture2D _navalPaint;
        private readonly PropMesh _shadow = UnitQuads.Shadow();
        private readonly Dictionary<(string Unit, string Country), UnitLook> _looks =
            new Dictionary<(string Unit, string Country), UnitLook>();
        private readonly Dictionary<Material, Material> _free = new Dictionary<Material, Material>();
        private object _stamp;
        private float _worldPerPixel;

        public WarUnits(UnitLibrary library, GameSession session, WarStageConfig config, ViewCull cull)
        {
            _library = library;
            _session = session;
            _batch = new PropBatch(cull);
            _navalPaint = UnitEraPalette.Build(config.navalPaint);
        }

        public void Begin(WarView view)
        {
            _batch.Clear();
            _batch.Margin = view.Unit * 4f;
            UnitLodConfig lod = _library.Style.lod;
            float half = Mathf.Tan(view.Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            _worldPerPixel = 2f * view.Distance * half / lod.referenceHeight;
            if (!ReferenceEquals(_stamp, _session.LatestYear))
            {
                _stamp = _session.LatestYear;
                _looks.Clear();
            }
        }

        public void Draw() => _batch.Draw();

        public void Add(string unit, string countryId, UnitPose pose)
        {
            Place(Look(unit, countryId), Ships.Contains(unit), pose);
        }

        public void AddWreck(string unit, string countryId, UnitPose pose)
        {
            var key = (unit, WreckKey);
            if (!_looks.TryGetValue(key, out UnitLook burnt))
            {
                UnitLook look = Look(unit, countryId);
                burnt = look?.Burnt(Charred);
                _looks[key] = burnt;
            }

            Place(burnt, false, pose);
        }

        private UnitLook Look(string unit, string countryId)
        {
            var key = (unit, countryId);
            if (!_looks.TryGetValue(key, out UnitLook look))
            {
                look = _library.Look(unit, _session.ReadCountry(countryId), countryId);
                _looks[key] = look;
            }

            return look;
        }

        private void Place(UnitLook look, bool isShip, UnitPose pose)
        {
            if (look == null || pose.Length <= 0.002f || !_batch.IsSeen(pose.Position))
            {
                return;
            }

            int level = LevelOf(pose.Length / _worldPerPixel);
            PropBody body = _library.Body(look, level);
            if (!body.IsReady)
            {
                return;
            }

            bool isRepainted = isShip && (look.Forged == null || look.Forged.IsFailed);
            Material material = pose.IsFree ? Free(body.Material, isRepainted) : body.Material;
            Vector3 size = Vector3.one * (pose.Length / look.Model.Length);
            _batch.Add(body.Mesh, material, Matrix4x4.TRS(pose.Position, pose.Rotation, size));
            if (!isShip)
            {
                AddShadow(pose);
            }
        }

        private void AddShadow(UnitPose pose)
        {
            UnitShadowConfig shadow = _library.Style.shadow;
            float yaw = Mathf.Atan2(-pose.Heading.y, pose.Heading.x) * Mathf.Rad2Deg;
            var drop = new Vector3(shadow.offsetX * pose.Length * 0.3f, 0f, shadow.offsetZ * pose.Length * 0.3f);
            drop += new Vector3(-0.5f, -1f, 0.45f) * pose.Altitude;
            var size = new Vector3(
                pose.Length * shadow.scaleX,
                1f,
                pose.Length * shadow.widthRatio * shadow.scaleZ
            );
            Matrix4x4 world = Matrix4x4.TRS(pose.Position + drop, Quaternion.Euler(0f, yaw, 0f), size);
            _batch.Add(_shadow, _library.Materials.Shadow, world);
        }

        private int LevelOf(float pixels)
        {
            UnitLodConfig lod = _library.Style.lod;
            return pixels >= lod.lod0Pixels ? 0 : pixels >= lod.lod1Pixels ? 1 : 2;
        }

        private Material Free(Material source, bool isRepainted)
        {
            if (!_free.TryGetValue(source, out Material material))
            {
                material = new Material(source);
                material.EnableKeyword(FreeKeyword);
                if (isRepainted)
                {
                    material.SetTexture("_EraTex", _navalPaint);
                }

                _free[source] = material;
            }

            return material;
        }
    }
}
