using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Sim;
using GS.Trade;
using Levers = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Console
{
    internal sealed class TradeKronik
    {
        private const double Active = 0.5;
        private const double ShortCover = 1.0;

        private static readonly Dictionary<string, string> Phrases = new Dictionary<string, string>
        {
            { RelationKinds.Ban, "larangan ekspor" },
            { RelationKinds.Tariff, "tarif tinggi" },
            { RelationKinds.Trade, "perdagangan" },
            { RelationKinds.Nuclear, "serangan nuklir" },
            { RelationKinds.Aid, "bantuan rekonstruksi" },
            { RelationKinds.Annexation, "aneksasi wilayah" },
        };

        private readonly double _spike;

        public TradeKronik(double spike)
        {
            _spike = spike;
        }

        public IEnumerable<string> Notable(CountrySnapshot before, CountrySnapshot latest)
        {
            foreach (string id in latest.Trade.Stocks.Keys)
            {
                StockView was = before.Trade.Stocks[id];
                StockView now = latest.Trade.Stocks[id];
                if ((now.Parts.Domestic / was.Parts.Domestic) - 1.0 >= _spike)
                {
                    yield return Spike(id, was.Parts, now.Parts);
                }

                if (was.Reserve.Cover >= ShortCover && now.Reserve.Cover < ShortCover)
                {
                    yield return "cadangan " + Words(id) + " menipis (" + Format(now.Reserve.Cover, "F2") + " bulan)";
                }
            }

            foreach (string line in RelationLines(before, latest))
            {
                yield return line;
            }

            foreach (string line in Switches(before.Actors.Levers, latest.Actors.Levers))
            {
                yield return line;
            }
        }

        private static IEnumerable<string> RelationLines(CountrySnapshot before, CountrySnapshot latest)
        {
            var past = before.Trade.Relations;
            foreach (KeyValuePair<string, RelationReading> item in latest.Trade.Relations)
            {
                if (past.TryGetValue(item.Key, out RelationReading? was) && was.Band != item.Value.Band)
                {
                    yield return RelationText(latest.CountryId, item.Key, was, item.Value);
                }
            }
        }

        private static string RelationText(string holder, string target, RelationReading was, RelationReading now)
        {
            string trend = now.Value < was.Value ? "memburuk" : "membaik";
            string head = "hubungan " + holder + "→" + target + " " + trend + " ke '" + now.Band + "'";
            return head + "; penyebab: " + CauseText(now.Cause);
        }

        private static string CauseText(RelationCause? cause)
        {
            if (cause == null)
            {
                return "belum tercatat";
            }

            string actor = cause.ActorId.Length > 0 ? " " + cause.ActorId : string.Empty;
            return (Phrases.TryGetValue(cause.Kind, out string? phrase) ? phrase : cause.Kind) + actor;
        }

        private static string Words(string id)
        {
            return id.Replace('_', ' ');
        }

        private static string Format(double value, string pattern)
        {
            return value.ToString(pattern, CultureInfo.InvariantCulture);
        }

        private static string Spike(string id, PriceParts was, PriceParts now)
        {
            var terms = new Dictionary<string, double>
            {
                { "harga dunia", Math.Log(now.World / was.World) },
                { "tarif", Math.Log(now.Tariff / was.Tariff) },
                { "kelangkaan dalam negeri", Math.Log(now.Scarcity / was.Scarcity) },
                { "tingkat harga umum", Math.Log(now.Level / was.Level) },
            };
            string cause = terms.OrderByDescending(term => term.Value).First().Key;
            string rise = Format(((now.Domestic / was.Domestic) - 1.0) * 100.0, "F0");
            return "lonjakan harga " + Words(id) + " +" + rise + "%; penyebab utama: " + cause;
        }

        private static bool IsSwitch(string key)
        {
            return key.StartsWith(TradeKeys.Ban, StringComparison.Ordinal)
                || key.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal);
        }

        private static IEnumerable<string> Switches(Levers before, Levers now)
        {
            foreach (KeyValuePair<string, double> item in now.Where(item => IsSwitch(item.Key)))
            {
                bool wasOn = before.TryGetValue(item.Key, out double old) && old > Active;
                if (wasOn != item.Value > Active)
                {
                    yield return Switch(item.Key, item.Value > Active);
                }
            }
        }

        private static string Switch(string key, bool isOn)
        {
            string subject = Words(key.Substring(key.IndexOf(':', StringComparison.Ordinal) + 1));
            if (key.StartsWith(TradeKeys.Ban, StringComparison.Ordinal))
            {
                return "larangan ekspor " + subject + (isOn ? " berlaku" : " dicabut");
            }

            return "sanksi dagang terhadap " + subject + (isOn ? " berlaku; tautan dagang terputus" : " dicabut");
        }
    }
}
