using System.Collections.Generic;
using GS.Shapes;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeMaterials
    {
        private const float EmitRange = 4f;

        private readonly Dictionary<(ForgePaint, Color, CivilGround, bool), Material> _cache =
            new Dictionary<(ForgePaint, Color, CivilGround, bool), Material>();
        private readonly Dictionary<ForgePaint, Texture2D> _palettes = new Dictionary<ForgePaint, Texture2D>();
        private readonly Shader _lit = Resources.Load<Shader>("Map/AtlasForgeLit");
        private readonly UnitStyleConfig _style;

        public ForgeMaterials(UnitStyleConfig style)
        {
            _style = style;
        }

        public Material Of(ForgePaint paint, Color team, CivilGround ground, bool isBurnt = false)
        {
            var key = (paint, team, ground, isBurnt);
            if (!_cache.TryGetValue(key, out Material material))
            {
                material = Create(paint, team);
                material.SetFloat("_Ground", (float)ground);
                material.SetFloat("_Burn", isBurnt ? 1f : 0f);
                _cache[key] = material;
            }

            return material;
        }

        private static Color ColorOf(ShapeColor color) => new Color(color.Red, color.Green, color.Blue, 1f);

        private static Texture2D Palette(ForgePalette palette)
        {
            var texture = new Texture2D(ForgePalette.Slots, 2, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "forge_palette",
            };
            for (int slot = 0; slot < ForgePalette.Slots; slot++)
            {
                float emit = slot == ShapeSkin.Glow ? palette.Emit / EmitRange : 0f;
                texture.SetPixel(slot, 0, ColorOf(palette.Colors[slot]));
                texture.SetPixel(slot, 1, new Color(palette.Rough[slot], palette.Metal[slot], emit, 1f));
            }

            texture.Apply(false, true);
            return texture;
        }

        private Material Create(ForgePaint paint, Color team)
        {
            if (!_palettes.TryGetValue(paint, out Texture2D palette))
            {
                palette = Palette(paint.Palette);
                _palettes[paint] = palette;
            }

            ColorUtility.TryParseHtmlString(_style.rim.color, out Color rim);
            var material = new Material(_lit) { enableInstancing = true };
            material.SetTexture("_EraTex", palette);
            material.SetColor("_Team", team);
            material.SetColor("_CamoA", ColorOf(paint.Second));
            material.SetColor("_CamoB", ColorOf(paint.Third));
            material.SetVector(
                "_Camo",
                new Vector4((float)paint.Pattern, paint.PatternSize, paint.PatternStrength, paint.PatternSeed)
            );
            material.SetColor("_RimColor", rim);
            material.SetVector(
                "_Look",
                new Vector4(paint.Palette.Edge, _style.aoStrength, _style.rim.strength, _style.rim.power)
            );
            return material;
        }
    }
}
