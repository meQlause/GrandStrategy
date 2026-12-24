using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class HudWatchList
    {
        private const float RowHeight = 29f;
        private const float HeadHeight = 30f;
        private const float TopTier = 5f;

        public static void Fill(RectTransform column, SectionContext context, HudWatchEvents events)
        {
            Provinces(column, context, events.Provinces);
            Forces(column, context, events.Army);
            Research(column, context, events.Research);
            Treaties(column, context, events.Treaties);
        }

        private static void Provinces(RectTransform column, SectionContext context, Action open)
        {
            Head(column, "Provinsi");
            InsightBook book = context.Session.Insight;
            var cards = book.ProvincesOf(context.Player)
                .Select(book.Province)
                .Where(item => item != null)
                .OrderByDescending(item => item.Separatism)
                .ThenBy(ProgressScale.Level)
                .Take(6);
            foreach (ProvinceCard card in cards)
            {
                string id = card.ProvinceId;
                double level = ProgressScale.Level(card);
                Action show = context.OpenProvince == null ? open : () => context.OpenProvince(id);
                bool isRestless = card.Separatism >= card.SeparatismAlarm;
                var row = new HudWatchRow(isRestless ? "peringatan" : "provinsi", ProvinceNames.Label(id), show)
                {
                    Share = (float)level,
                    Value = Math.Floor(level * 100.0).ToString("0"),
                };
                Row(column, row);
            }
        }

        private static void Forces(RectTransform column, SectionContext context, Action open)
        {
            Head(column, "Pasukan");
            var stocks = context.Session.ReadCountry(context.Player)?.Stocks;
            foreach (
                var force in new[]
                {
                    ("darat", "Darat", "pasukan"),
                    ("armada", "Laut", "armada"),
                    ("pesawat", "Udara", "pesawat"),
                }
            )
            {
                double count = stocks?.GetValueOrDefault(force.Item3) ?? 0.0;
                var row = new HudWatchRow(force.Item1, force.Item2, open) { Value = Math.Round(count).ToString("0") };
                Row(column, row);
            }
        }

        private static void Research(RectTransform column, SectionContext context, Action open)
        {
            Head(column, "Riset berjalan");
            if (context.Sim?.Tech != null)
            {
                Running(column, context, open);
                return;
            }

            var tiers = context.Session.ReadCountry(context.Player)?.TechTiers;
            if (tiers == null)
            {
                return;
            }

            var running = tiers.Where(item => item.Value > 0).OrderByDescending(item => item.Value).Take(3).ToList();
            if (running.Count == 0)
            {
                Empty(column, "Belum ada cabang naik tingkat.");
            }

            foreach (var branch in running)
            {
                var row = new HudWatchRow("riset", ChartData.Name(branch.Key), open);
                row.Share = branch.Value / TopTier;
                row.Value = "T" + branch.Value;
                Row(column, row);
            }
        }

        private static void Running(RectTransform column, SectionContext context, Action open)
        {
            TechBoard board = context.Sim.Tech;
            foreach (int index in TechRows.Running(board, context.Player).Take(3))
            {
                double share = board.Progress(context.Player, index);
                var row = new HudWatchRow("riset", board.Tree.Nodes[index].Name, open)
                {
                    Share = (float)share,
                    Value = Math.Floor(share * 100.0).ToString("0") + "%",
                };
                Row(column, row);
            }
        }

        private static void Treaties(RectTransform column, SectionContext context, Action open)
        {
            Head(column, "Perjanjian");
            var pacts = context.Session.ReadCountry(context.Player)?.Diplomacy;
            if (pacts == null)
            {
                return;
            }

            var lines = pacts
                .Allies.Select(id => (Id: id, Kind: "Sekutu"))
                .Concat(pacts.TradePartners.Select(id => (Id: id, Kind: "Pakta dagang")))
                .Take(4)
                .ToList();
            if (lines.Count == 0)
            {
                Empty(column, "Belum ada perjanjian.");
            }

            foreach (var line in lines)
            {
                var row = new HudWatchRow("pakta_dagang", context.NameOf(line.Id), open) { Value = line.Kind };
                Row(column, row);
            }
        }

        private static void Empty(RectTransform column, string message)
        {
            RectTransform block = SectionKit.Block(column, "Empty", RowHeight);
            LeverArt.Write(block, message, 12f, new Vector4(4f, 0f, 0f, 0f)).color = UiPalette.Muted;
        }

        private static void Head(RectTransform column, string caption)
        {
            RectTransform block = SectionKit.Block(column, "Head_" + caption, HeadHeight);
            Text title = LeverArt.Write(block, caption, 13f, new Vector4(4f, 0f, 0f, 0f));
            title.font = UiFactory.FontOf(UiFontRole.Heading);
            title.color = UiPalette.BronzeLight;
            UiFrame.AddRule(block, new Vector4(0f, 0f, 1f, 0f), new Vector4(0f, 0f, 0f, 1f), UiPalette.BronzeFill);
        }

        private static void Row(RectTransform column, HudWatchRow row)
        {
            RectTransform block = SectionKit.Block(column, "Watch_" + row.Name, RowHeight);
            Button hit = LeverArt.Hit(block, "Open_" + row.Name, row.Open);
            UiFactory.Stretch(hit.GetComponent<RectTransform>());
            Image icon = LeverArt.Icon(hit.transform, row.Icon, UiPalette.Bronze);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(icon.rectTransform, left, new Vector4(4f, -7f, 18f, 7f));
            LeverArt.Write(hit.transform, row.Name, 12f, new Vector4(26f, 0f, -90f, 0f));
            if (row.Share >= 0f)
            {
                Bar(hit.transform, row.Share);
            }

            Text number = LeverArt.Write(hit.transform, row.Value, 12f, new Vector4(0f, 0f, -4f, 0f));
            number.alignment = TextAnchor.MiddleRight;
            number.font = UiFactory.FontOf(UiFontRole.Strong);
            SectionKit.Divider(block);
        }

        private static void Bar(Transform parent, float share)
        {
            var right = new Vector4(1f, 0.5f, 1f, 0.5f);
            RectTransform well = SectionKit.Well(parent, right, new Vector4(-88f, -3f, -36f, 3f));
            var part = new Vector4(0f, 0f, Mathf.Clamp01(share), 1f);
            RectTransform fill = SectionKit.Area(well, "Fill", part, Vector4.zero);
            fill.GetComponent<Image>().color = ChartColors.Pick(0);
        }
    }
}
