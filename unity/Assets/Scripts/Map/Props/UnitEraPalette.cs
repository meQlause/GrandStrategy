using UnityEngine;

namespace GS.Unity.Map
{
    internal static class UnitEraPalette
    {
        private const int Slots = 8;
        private const float EmitRange = 4f;

        public static Texture2D Build(UnitEraConfig era)
        {
            var texture = new Texture2D(Slots, 2, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = era.id,
            };
            for (int slot = 0; slot < Slots; slot++)
            {
                int index = Mathf.Min(slot, era.colors.Length - 1);
                ColorUtility.TryParseHtmlString(era.colors[index], out Color color);
                texture.SetPixel(slot, 0, color);
                texture.SetPixel(
                    slot,
                    1,
                    new Color(era.roughness[index], era.metallic[index], era.emit[index] / EmitRange, 1f)
                );
            }

            texture.Apply(false, true);
            return texture;
        }
    }
}
