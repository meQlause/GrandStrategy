using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitMaterials
    {
        private readonly UnitStyleConfig _style;
        private readonly Texture2D[] _eras;
        private readonly Shader _lit = Resources.Load<Shader>("Map/AtlasUnitLit");
        private readonly Material _shadow;
        private readonly Texture2D _tokenTexture = Resources.Load<Texture2D>("Models/Units/token_mbt");
        private readonly Dictionary<(UnitModel, int, int, Color), Material> _units =
            new Dictionary<(UnitModel, int, int, Color), Material>();
        private readonly Dictionary<Color, Material> _tokens = new Dictionary<Color, Material>();

        public UnitMaterials(UnitStyleConfig style)
        {
            _style = style;
            Forge = new ForgeMaterials(style);
            _eras = new Texture2D[style.eras.Length];
            for (int index = 0; index < _eras.Length; index++)
            {
                _eras[index] = UnitEraPalette.Build(style.eras[index]);
            }

            _shadow = new Material(Resources.Load<Shader>("Map/AtlasUnitShadow")) { enableInstancing = true };
            _shadow.SetFloat("_Alpha", style.shadow.alpha);
            _shadow.SetFloat("_Lift", style.shadow.lift);
        }

        public Material Shadow => _shadow;

        public ForgeMaterials Forge { get; }

        public Material Unit(UnitModel model, int lod, UnitLook look)
        {
            var key = (model, lod, look.Era, look.Team);
            if (!_units.TryGetValue(key, out Material material))
            {
                material = CreateUnit(model, lod, look);
                _units[key] = material;
            }

            return material;
        }

        public Material Token(Color team)
        {
            if (!_tokens.TryGetValue(team, out Material material))
            {
                material = new Material(Resources.Load<Shader>("Map/AtlasUnitToken")) { enableInstancing = true };
                material.SetTexture("_TokenTex", _tokenTexture);
                material.SetColor("_Team", team);
                material.SetColor("_Stroke", Parse(_style.token.stroke));
                material.SetColor("_Symbol", Parse(_style.token.symbol));
                material.SetFloat("_Lift", _style.token.lift);
                _tokens[team] = material;
            }

            return material;
        }

        private Material CreateUnit(UnitModel model, int lod, UnitLook look)
        {
            UnitEraConfig era = _style.eras[look.Era];
            var material = new Material(_lit) { enableInstancing = true };
            material.SetTexture("_MaskTex", model.Map(lod, UnitMap.Mask));
            material.SetTexture("_NormalTex", model.Map(lod, UnitMap.Normal));
            material.SetTexture("_AoTex", model.Map(lod, UnitMap.Ao));
            material.SetTexture("_MatIdTex", model.Map(lod, UnitMap.MatId));
            material.SetTexture("_EraTex", _eras[look.Era]);
            material.SetColor("_Team", look.Team);
            material.SetColor("_Dust", Parse(_style.dust));
            material.SetColor("_RimColor", Parse(_style.rim.color));
            material.SetVector(
                "_Look",
                new Vector4(_style.teamPrimary, _style.teamTint, _style.aoStrength, _style.edgeHighlight)
            );
            material.SetVector("_Wear", new Vector4(_style.wear, _style.dirt, era.macroVar, _style.rim.power));
            material.SetFloat("_RimStrength", _style.rim.strength);
            return material;
        }

        private static Color Parse(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
