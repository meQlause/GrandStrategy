using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisDraw
    {
        private static readonly int TeamId = Shader.PropertyToID("_TeamColor");
        private static readonly int ClockId = Shader.PropertyToID("_CrisisClock");
        private static readonly Vector3 ShadowDrop = new Vector3(0.16f, 0.004f, -0.1f);

        private readonly CrisisModels _models = new CrisisModels();
        private readonly PropBatch _batch;
        private readonly PropBatch _shades;
        private readonly Material _shadow;
        private readonly PropMesh _quad = UnitQuads.Shadow();
        private readonly Material _plain;
        private readonly Dictionary<Color, Material> _teams = new Dictionary<Color, Material>();

        public CrisisDraw(ViewCull cull, Material shadow)
        {
            _batch = new PropBatch(cull);
            _shades = new PropBatch(cull);
            _shadow = shadow;
            _plain = new Material(Resources.Load<Shader>("Map/AtlasCrisisLit")) { enableInstancing = true };
        }

        public int Triangles => _batch.DrawnTriangles + _shades.DrawnTriangles;

        public void Begin(CrisisLens lens)
        {
            _batch.Clear();
            _shades.Clear();
            _batch.Margin = lens.Head * 6f;
            _shades.Margin = lens.Head * 6f;
            Shader.SetGlobalFloat(ClockId, lens.Time);
        }

        public bool IsSeen(Vector3 spot) => _batch.IsSeen(spot);

        public void Add(string model, CrisisPose pose, Color? team = null) => Add(_models.Get(model), pose, team);

        public void Add(PropMesh mesh, CrisisPose pose, Color? team = null)
        {
            if (mesh == null || pose.Size <= 0f || !_batch.IsSeen(pose.Spot))
            {
                return;
            }

            var world = Matrix4x4.TRS(pose.Spot, pose.Rotation, Vector3.one * pose.Size);
            _batch.Add(mesh, team.HasValue ? TeamOf(team.Value) : _plain, world);
            if (pose.IsShaded)
            {
                Shade(mesh, pose);
            }
        }

        public void Draw()
        {
            _batch.Draw();
            _shades.Draw();
        }

        private void Shade(PropMesh mesh, CrisisPose pose)
        {
            Vector3 extents = mesh.Bounds.size;
            float wide = pose.Size * (extents.x + 0.2f) * 1.1f;
            float deep = pose.Size * (extents.z + 0.2f) * 1.1f;
            Vector3 spot = pose.Spot + ShadowDrop * (pose.Size * Mathf.Min(1f, mesh.Height));
            spot.y = pose.Spot.y - pose.Hop + pose.Size * ShadowDrop.y;
            Quaternion facing = Quaternion.Euler(0f, pose.Yaw, 0f);
            _shades.Add(_quad, _shadow, Matrix4x4.TRS(spot, facing, new Vector3(wide, 1f, deep)));
        }

        private Material TeamOf(Color color)
        {
            if (!_teams.TryGetValue(color, out Material material))
            {
                material = new Material(_plain) { enableInstancing = true };
                material.SetColor(TeamId, color);
                _teams[color] = material;
            }

            return material;
        }
    }
}
