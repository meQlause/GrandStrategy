using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Economy;

namespace GS.Console
{
    internal sealed class FinanceKronik
    {
        private readonly double _notable;

        public FinanceKronik(double notable)
        {
            _notable = notable;
        }

        public IEnumerable<string> Notable(FinanceReading before, FinanceReading now)
        {
            if (before.IsInCrisis != now.IsInCrisis)
            {
                yield return CrisisLine(before, now);
            }

            if (before.Unpaid <= 0.0 && now.Unpaid > 0.0)
            {
                yield return UnpaidLine(now);
            }

            if (now.WrittenOff > 0.0)
            {
                yield return WrittenOffLine(now);
            }

            if (before.Unpaid > 0.0 && now.Unpaid <= 0.0)
            {
                yield return "gagal bayar sebagian berakhir";
            }

            if (before.Contagion < 0.25 && now.Contagion >= 0.25)
            {
                yield return "penularan krisis dagang (" + Percent(now.Contagion) + " mitra dalam krisis utang)";
            }

            double change = Ratio(now) - Ratio(before);
            if (Math.Abs(change) >= _notable)
            {
                yield return DeficitLine(before, now, change);
            }
        }

        private static double Ratio(FinanceReading reading)
        {
            return reading.Output > 0.0 ? reading.Deficit / reading.Output : 0.0;
        }

        private static string Percent(double value)
        {
            return (value * 100.0).ToString("F1", CultureInfo.InvariantCulture) + "%";
        }

        private static string Cause(IEnumerable<KeyValuePair<string, double>> terms, double direction)
        {
            var ordered = terms.OrderByDescending(term => Math.Abs(term.Value)).ToList();
            KeyValuePair<string, double> top = ordered.FirstOrDefault(term => term.Value * direction > 0.0);
            top = top.Key == null && ordered.Count > 0 ? ordered[0] : top;
            string delta = top.Value.ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
            return top.Key == null ? "penyebab belum tercatat" : "penyebab utama: " + top.Key + " (" + delta + ")";
        }

        private static string WrittenOffLine(FinanceReading now)
        {
            double scale = now.Output > 0.0 ? now.Output : 1.0;
            string amount = now.WrittenOff.ToString("F1", CultureInfo.InvariantCulture);
            return "utang dihapus: " + amount + " (" + Percent(now.WrittenOff / scale) + " output)";
        }

        private static string UnpaidLine(FinanceReading now)
        {
            double scale = now.Output > 0.0 ? now.Output : 1.0;
            string amount = now.Unpaid.ToString("F1", CultureInfo.InvariantCulture);
            return "gagal bayar sebagian: " + amount + " (" + Percent(now.Unpaid / scale) + " output) tidak terbayar";
        }

        private static string CrisisLine(FinanceReading before, FinanceReading now)
        {
            var terms = new Dictionary<string, double>
            {
                { "rasio utang terhadap output", now.DebtTerm - before.DebtTerm },
                { "stabilitas", now.StabilityTerm - before.StabilityTerm },
            };
            string state = now.IsInCrisis ? "krisis utang dimulai" : "krisis utang berakhir";
            string trust = now.Trust.ToString("F2", CultureInfo.InvariantCulture);
            return state
                + " (kepercayaan "
                + trust
                + ", bunga "
                + Percent(now.InterestRate)
                + "); "
                + Cause(terms, now.IsInCrisis ? -1.0 : 1.0);
        }

        private static string DeficitLine(FinanceReading before, FinanceReading now, double change)
        {
            double scale = now.Output > 0.0 ? now.Output : 1.0;
            var terms = new Dictionary<string, double>
            {
                { "pendapatan negara", (before.Revenue - now.Revenue) / scale },
                { "bunga utang", (now.Interest - before.Interest) / scale },
            };
            foreach (KeyValuePair<string, double> item in now.Spending)
            {
                terms["belanja " + item.Key] = (item.Value - before.Spending[item.Key]) / scale;
            }

            string direction = change > 0.0 ? "membesar" : "mengecil";
            return "defisit " + direction + " ke " + Percent(Ratio(now)) + " output; " + Cause(terms, change);
        }
    }
}
