using System;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class MapTagArt
    {
        private const float Height = 20f;

        public static MapTag Country(Transform root, string name, Vector3 world)
        {
            RectTransform box = Box(root, "Country", 420f, 40f);
            string spaced = string.Join(" ", name.ToUpperInvariant().ToCharArray());
            Text text = SectionKit.Write(box, spaced, 22f, TextAnchor.MiddleCenter);
            text.font = UiFactory.FontOf(UiFontRole.Title);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.gameObject.AddComponent<Shadow>().effectColor = Color.black;
            return new MapTag { Rect = box, World = world };
        }

        public static MapTag City(Transform root, WorldCityEntry city, Vector3 world)
        {
            float width = 26f + (city.name.Length * 6.6f);
            RectTransform box = Box(root, "City_" + city.name, width, Height);
            if (city.capital)
            {
                Image plate = box.GetComponent<Image>();
                plate.color = Color.white;
                UiSkin.Sliced(plate, "label_kota");
            }

            Image gem = LeverArt.Piece(box, "permata_isi");
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(gem.rectTransform, left, new Vector4(6f, -5f, 16f, 5f));
            Text text = LeverArt.Write(box, city.name, 12f, new Vector4(20f, 0f, 0f, 0f));
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.gameObject.AddComponent<Shadow>().effectColor = Color.black;
            var shift = new Vector2(UiMetrics.Units(width / 2f - 11f), 0f);
            return new MapTag
            {
                Rect = box,
                World = world,
                Shift = shift,
            };
        }

        public static MapTag Unit(Transform root, (string Icon, double Count) force, Action open)
        {
            RectTransform box = Box(root, "Unit_" + force.Icon, 58f, 28f);
            Button hit = LeverArt.Hit(box, "Open", open);
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
            UiSkin.Sliced(hit.GetComponent<Image>(), "satuan");
            hit.GetComponent<Image>().color = Color.white;
            Image icon = LeverArt.Icon(hit.transform, force.Icon, Color.white);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(8f, -8f, 24f, 8f));
            Text text = LeverArt.Write(
                hit.transform,
                Math.Round(force.Count).ToString("0"),
                13f,
                new Vector4(29f, 0f, 0f, 0f)
            );
            text.font = UiFactory.FontOf(UiFontRole.Strong);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return new MapTag { Rect = box };
        }

        private static RectTransform Box(Transform root, string name, float width, float height)
        {
            var box = new Vector4(-width / 2f, -height / 2f, width / 2f, height / 2f);
            return SectionKit.Area(root, name, new Vector4(0f, 0f, 0f, 0f), box);
        }
    }
}
