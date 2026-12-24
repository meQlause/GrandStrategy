using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class SheetList
    {
        public static void Action(SheetWindow window, (string Name, string Icon, string Title) row, Action run)
        {
            var spec = new ActionSpec(row.Icon, row.Title, string.Empty) { Run = run };
            ActionRow.Add(window.Body, spec, row.Name);
        }

        public static void Line(SheetWindow window, string value, string right = "")
        {
            RectTransform block = SectionKit.Block(window.Body, "Line", 26f);
            Text text = SectionKit.Write(block, value, 12.5f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            text.resizeTextForBestFit = true;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            if (right.Length > 0)
            {
                text.rectTransform.offsetMax = new Vector2(-UiMetrics.Units(90f), 0f);
                Text number = SectionKit.Write(block, right, 12.5f, TextAnchor.MiddleRight);
                number.font = UiFactory.FontOf(UiFontRole.Strong);
                number.color = UiPalette.BronzeLight;
            }

            SectionKit.Divider(block);
        }

        public static InputField Search(SheetWindow window, Action<string> onChange)
        {
            RectTransform block = SectionKit.Block(window.Body, "SearchBox", 40f);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 2f, 0f, -2f));
            InputField input = well.gameObject.AddComponent<InputField>();
            Text text = LeverArt.Write(well, string.Empty, 13f, new Vector4(10f, 0f, -10f, 0f));
            text.supportRichText = false;
            input.textComponent = text;
            Text hint = LeverArt.Write(well, "Ketik nama atau kode negara", 13f, new Vector4(10f, 0f, -10f, 0f));
            hint.color = UiPalette.Muted;
            input.placeholder = hint;
            input.onValueChanged.AddListener(value => onChange(value));
            return input;
        }
    }
}
