using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeSkin : IPropSkin
    {
        private readonly PropMesh _plain;
        private readonly ForgeWorkshop _workshop;

        public ForgeSkin(ForgeModel model, PropMesh plain, ForgeWorkshop workshop)
        {
            Model = model;
            _plain = plain;
            _workshop = workshop;
        }

        public ForgeModel Model { get; }

        public bool HasCranes => _plain.Skin != null && _plain.Skin.HasCranes;

        public int LodAt(Matrix4x4 world, LodView view)
        {
            UnitLodConfig rule = _workshop.LodRule;
            var position = new Vector3(world.m03, world.m13, world.m23);
            float length = Model.Order.Kind.Length * new Vector3(world.m00, world.m10, world.m20).magnitude;
            return Mathf.Min(rule.IndexFor(length / view.WorldPerPixel(rule, position)), UnitModel.LodCount - 1);
        }

        public PropBody Body(int lod, Material kit)
        {
            PropMesh forged = Model.Lod(lod);
            if (forged != null)
            {
                return new PropBody(forged, _workshop.Civil(Model, kit));
            }

            return _plain.Skin != null ? _plain.Skin.Body(lod, kit) : new PropBody(_plain, kit);
        }
    }
}
