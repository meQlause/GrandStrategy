using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CivilMaterials
    {
        private const int Slots = 7;

        private readonly CivilCatalog _catalog;
        private readonly UnitStyleConfig _style;
        private readonly PropMaterials _kit;
        private readonly Shader _lit = Resources.Load<Shader>("Map/AtlasUnitLit");

        public CivilMaterials(CivilCatalog catalog, UnitStyleConfig style, PropMaterials kit)
        {
            _catalog = catalog;
            _style = style;
            _kit = kit;
        }

        public UnitLodConfig LodRule => _style.lod;

        public CivilGround GroundOf(Material kit) => GroundOf(kit, _kit);

        public static CivilGround GroundOf(Material kit, PropMaterials known)
        {
            if (kit == known.Net)
            {
                return CivilGround.Drape;
            }

            return kit == known.Site ? CivilGround.Origin : CivilGround.Fixed;
        }

        public Material Create(CivilEntry entry, (int lod, CivilGround ground) variant)
        {
            var material = new Material(_lit) { enableInstancing = true, name = entry.id };
            SetMaps(material, entry.id + "_lod" + variant.lod);
            material.SetTexture("_EraTex", Palette(entry));
            material.SetColor("_Team", Parse(_catalog.accent));
            material.SetColor("_Dust", Parse(_style.dust));
            material.SetColor("_RimColor", Parse(_style.rim.color));
            var look = new Vector4(_style.teamPrimary, 0f, _style.aoStrength, _style.edgeHighlight);
            material.SetVector("_Look", look);
            var wear = new Vector4(_catalog.wear, _catalog.dirt, _catalog.macroVar, _style.rim.power);
            material.SetVector("_Wear", wear);
            material.SetFloat("_RimStrength", _style.rim.strength);
            material.SetFloat("_Ground", (float)variant.ground);
            return material;
        }

        private static void SetMaps(Material material, string stem)
        {
            string path = CivilCatalog.Folder + stem;
            material.SetTexture("_MaskTex", Resources.Load<Texture2D>(path + "_mask"));
            material.SetTexture("_NormalTex", Resources.Load<Texture2D>(path + "_normal"));
            material.SetTexture("_AoTex", Resources.Load<Texture2D>(path + "_ao"));
            material.SetTexture("_MatIdTex", Resources.Load<Texture2D>(path + "_matid"));
        }

        private Texture2D Palette(CivilEntry entry)
        {
            var colors = new UnitEraConfig
            {
                id = entry.id,
                colors = entry.colors,
                roughness = _catalog.roughness,
                metallic = _catalog.metallic,
                emit = new float[Slots],
            };
            return UnitEraPalette.Build(colors);
        }

        private static Color Parse(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
