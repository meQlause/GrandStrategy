using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class EraBand
    {
        private const float Height = 62f;
        private const float NameFrom = 0.07f;
        private const float LastSpot = 0.97f;
        private const int FirstYear = 2000;
        private const int LongSpan = 200;
        private const int LongStep = 100;
        private const int ShortStep = 10;

        public static void Add(RectTransform column, SectionContext context, int lastYear)
        {
            SectionKit.Heading(column, $"Masa dominasi, {FirstYear} sampai {lastYear}");
            RectTransform block = SectionKit.Block(column, "Eras", Height);
            RectTransform track = UiFactory.Panel(block, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            UiPlace.Set(track, new Vector4(0f, 1f, 1f, 1f), new Vector4(0f, -36f, 0f, -4f));
            float span = Mathf.Max(1, lastYear - FirstYear + 1);
            foreach (DominanceEra era in context.Sim.DominanceEras)
            {
                Piece(track, context, era, span);
            }

            int step = span > LongSpan ? LongStep : ShortStep;
            for (int year = FirstYear; year <= lastYear; year += step)
            {
                Tick(block, year, (year - FirstYear) / span);
            }
        }

        public static IReadOnlyList<TableLine> Lines(SectionContext context) =>
            context
                .Sim.DominanceEras.GroupBy(era => era.CountryId)
                .Select(group => (Id: group.Key, Years: group.Sum(era => era.Years), Count: group.Count()))
                .OrderByDescending(item => item.Years)
                .Take(5)
                .Select(item => new TableLine(
                    context.NameOf(item.Id),
                    new TableCell(item.Count + " kali"),
                    new TableCell(item.Years + " tahun")
                )
                {
                    Flag = context.Map.Colors.Of(item.Id),
                    IsMine = item.Id == context.Player,
                })
                .ToList();

        private static void Piece(RectTransform track, SectionContext context, DominanceEra era, float span)
        {
            float from = Mathf.Clamp01((era.StartYear - FirstYear) / span);
            float upTo = Mathf.Clamp01((era.EndYear + 1 - FirstYear) / span);
            RectTransform piece = UiFactory.Panel(track, "Era", Color.white);
            UiSkin.Sliced(piece.GetComponent<Image>(), "batang_isi");
            piece.GetComponent<Image>().color = context.Map.Colors.Of(era.CountryId);
            UiPlace.Set(piece, new Vector4(from, 0f, upTo, 1f), new Vector4(0.5f, 2f, -0.5f, -2f));
            if (upTo - from >= NameFrom)
            {
                Text name = LeverArt.Write(piece, context.NameOf(era.CountryId), 12f, new Vector4(4f, 0f, -4f, 0f));
                name.alignment = TextAnchor.MiddleCenter;
                name.font = UiFactory.FontOf(UiFontRole.Strong);
                name.verticalOverflow = VerticalWrapMode.Truncate;
                name.gameObject.AddComponent<Shadow>();
            }
        }

        private static void Tick(RectTransform block, int year, float spot)
        {
            var slot = new Vector4(spot, 0f, spot, 0f);
            UiFrame.AddRule(block, slot, new Vector4(-0.5f, 20f, 0.5f, 26f), UiPalette.BronzeFill);
            bool isFirst = year == FirstYear;
            bool isLast = spot > LastSpot;
            var box = new Vector4(
                isFirst ? 0f
                    : isLast ? -60f
                    : -30f,
                2f,
                isFirst ? 60f
                    : isLast ? 0f
                    : 30f,
                20f
            );
            RectTransform area = SectionKit.Area(block, "Year", slot, box);
            TextAnchor align =
                isFirst ? TextAnchor.MiddleLeft
                : isLast ? TextAnchor.MiddleRight
                : TextAnchor.MiddleCenter;
            Text text = SectionKit.Write(area, year.ToString(), 12f, align);
            text.color = UiPalette.Muted;
        }
    }
}
