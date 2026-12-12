using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Economy;

namespace GS.Console
{
    internal sealed class FinanceColumns
    {
        private const string Tail =
            "debt,debt_to_output,lender_trust,interest_rate,debt_crisis,biaya_hidup,standar_hidup,unpaid,"
            + "dana_negara,dihapus";

        private readonly List<string> _categoryIds;

        public FinanceColumns(IEnumerable<string> categoryIds)
        {
            _categoryIds = categoryIds.ToList();
        }

        public string Header()
        {
            string spending = string.Join(",", _categoryIds.Select(id => "spend_" + id));
            return "output,revenue," + spending + ",interest_paid,deficit," + Tail;
        }

        public IEnumerable<string> Cells(FinanceReading finance)
        {
            yield return Format(finance.Output);
            yield return Format(finance.Revenue);
            foreach (string id in _categoryIds)
            {
                yield return Format(finance.Spending[id]);
            }

            yield return Format(finance.Interest);
            yield return Format(finance.Deficit);
            yield return Format(finance.Debt);
            yield return Format(finance.DebtToOutput);
            yield return Format(finance.Trust);
            yield return Format(finance.InterestRate);
            yield return finance.IsInCrisis ? "1" : "0";
            yield return Format(finance.CostOfLiving);
            yield return Format(finance.LivingStandard);
            yield return Format(finance.Unpaid);
            yield return Format(finance.Fund);
            yield return Format(finance.WrittenOff);
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
