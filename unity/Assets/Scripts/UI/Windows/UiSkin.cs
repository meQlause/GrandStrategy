using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class UiSkin
    {
        private const string Folder = "UI/Baja/";
        private const float ImagePixelsPerUnit = 3.75f;

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();

        public static Sprite Load(string name)
        {
            if (!Sprites.TryGetValue(name, out Sprite sprite) || sprite == null)
            {
                sprite = Resources.Load<Sprite>(Folder + name);
                Sprites[name] = sprite;
            }

            return sprite;
        }

        public static void Simple(Image image, string name) => Set(image, name, Image.Type.Simple);

        public static void Sliced(Image image, string name) => Set(image, name, Image.Type.Sliced);

        public static void Fill(Image image, Color color)
        {
            if (color == UiPalette.Panel)
            {
                Set(image, "bahan_baja", Image.Type.Tiled);
            }
            else if (color == UiPalette.Well)
            {
                Sliced(image, "ceruk");
            }
            else
            {
                image.color = color;
            }
        }

        private static void Set(Image image, string name, Image.Type type)
        {
            image.sprite = Load(name);
            image.type = type;
            image.color = Color.white;
            image.pixelsPerUnitMultiplier = ImagePixelsPerUnit / UiMetrics.Scale;
        }
    }
}
