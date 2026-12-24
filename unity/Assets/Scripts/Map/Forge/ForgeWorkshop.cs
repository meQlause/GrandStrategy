using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeWorkshop
    {
        private static readonly Color Accent = new Color(0.16f, 0.45f, 0.62f, 1f);

        private readonly ForgeLibrary _library;
        private readonly PropMaterials _kit;
        private readonly UnitLibrary _units;

        public ForgeWorkshop(UnitLibrary units, PropMaterials kit)
        {
            _units = units;
            _library = units.Forge;
            _kit = kit;
        }

        public UnitLodConfig LodRule => _units.Style.lod;

        public ForgeModel Find(string model, CountrySnapshot snapshot) => _library.Find(model, snapshot);

        public ForgeModel FindAt(string model, float age) => _library.FindAt(model, age);

        public Material Civil(ForgeModel model, Material kit) =>
            _units.Materials.Forge.Of(model.Paint, Accent, CivilMaterials.GroundOf(kit, _kit));
    }
}
