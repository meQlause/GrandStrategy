using System;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class TechNodeTile
    {
        public const string ActiveTone = "#4f93d6";

        private const string KnownFill = "#453a26";
        private const string ActiveFill = "#1f3144";
        private const string OpenFill = "#25282a";
        private const string LockedFill = "#1c1f21";
        private const string LockedEdge = "#4a4e51";
        private const string Unknown = "Belum terbayang";
        private const float Edge = 1.2f;
        private const float BarHeight = 3.5f;

        public static RectTransform Frame(Transform parent, Vector2 corner, TechStatus status)
        {
            RectTransform edge = UiFactory.Panel(parent, "Node", EdgeOf(status));
            var box = new Vector4(
                corner.x,
                -corner.y - TechLayout.NodeHeight,
                corner.x + TechLayout.NodeWidth,
                -corner.y
            );
            UiPlace.Set(edge, new Vector4(0f, 1f, 0f, 1f), box);
            RectTransform fill = UiFactory.Panel(edge, "Fill", HudStyle.Current.Of(FillOf(status)));
            fill.GetComponent<Image>().raycastTarget = false;
            UiPlace.Set(fill, new Vector4(0f, 0f, 1f, 1f), new Vector4(Edge, Edge, -Edge, -Edge));
            return edge;
        }

        public static void Fill(RectTransform tile, TechTree tree, TechNode node, TechStatus status)
        {
            bool isFogged = status == TechStatus.Fogged;
            bool isDim = isFogged || status == TechStatus.Locked || status == TechStatus.DeadEnd;
            Image medal = LeverArt.Piece(tile, "medali");
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(4f, -15f, 34f, 15f));
            medal.color = isDim ? new Color(1f, 1f, 1f, 0.6f) : Color.white;
            if (isFogged)
            {
                Text mark = LeverArt.Write(medal.transform, "?", 14f, Vector4.zero);
                mark.alignment = TextAnchor.MiddleCenter;
                mark.color = UiPalette.Muted;
            }
            else
            {
                Color tone = isDim ? UiPalette.Muted : TechText.Tone(status);
                TechIcons.Show(Logo(medal.transform, tone), tree, node);
            }

            Text name = LeverArt.Write(tile, isFogged ? Unknown : node.Name, 12.5f, new Vector4(39f, 2f, -4f, -2f));
            name.font = UiFactory.FontOf(UiFontRole.Label);
            name.color = isDim ? UiPalette.Muted : UiPalette.Text;
            name.lineSpacing = 0.86f;
            name.resizeTextForBestFit = true;
            name.resizeTextMaxSize = name.fontSize;
            name.resizeTextMinSize = UiMetrics.Font(12f) - 3;
            name.verticalOverflow = VerticalWrapMode.Truncate;
        }

        public static Image Bar(RectTransform tile)
        {
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            var box = new Vector4(1.5f, 1.5f, -1.5f, BarHeight + 1.5f);
            RectTransform groove = SectionKit.Area(tile, "Groove", bottom, box);
            groove.GetComponent<Image>().color = UiPalette.Edge;
            Image bar = UiFactory.Panel(groove, "Bar", HudStyle.Current.Of(ActiveTone)).GetComponent<Image>();
            bar.raycastTarget = false;
            Share(bar, 0f);
            return bar;
        }

        public static void Share(Image bar, float share)
        {
            UiPlace.Set(bar.rectTransform, new Vector4(0f, 0f, Mathf.Clamp01(share), 1f), Vector4.zero);
        }

        public static Image Logo(Transform medal, Color tone)
        {
            Image logo = UiFactory.Panel(medal, "Logo", Color.white).GetComponent<Image>();
            logo.color = tone;
            logo.raycastTarget = false;
            logo.preserveAspect = true;
            UiPlace.Set(logo.rectTransform, new Vector4(0.21f, 0.21f, 0.79f, 0.79f), Vector4.zero);
            return logo;
        }

        public static void Press(RectTransform tile, string name, Action pick)
        {
            Button hit = LeverArt.Hit(tile, name, pick);
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
        }

        private static Color EdgeOf(TechStatus status)
        {
            switch (status)
            {
                case TechStatus.Known:
                    return UiPalette.Bronze;
                case TechStatus.Active:
                    return HudStyle.Current.Of(ActiveTone);
                case TechStatus.Open:
                    return UiPalette.BronzeFill;
                default:
                    return HudStyle.Current.Of(LockedEdge);
            }
        }

        private static string FillOf(TechStatus status)
        {
            switch (status)
            {
                case TechStatus.Known:
                    return KnownFill;
                case TechStatus.Active:
                    return ActiveFill;
                case TechStatus.Open:
                    return OpenFill;
                default:
                    return LockedFill;
            }
        }
    }
}
