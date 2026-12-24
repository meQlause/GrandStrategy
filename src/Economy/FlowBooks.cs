using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal sealed class FlowBooks : Forkable
    {
        public double Output { get; set; }

        public double ConstantOutput { get; set; }

        public double IncomeTax { get; set; }

        public double Corporate { get; set; }

        public double Customs { get; set; }

        public double Consumption { get; set; }

        public double Interest { get; set; }

        public double Bureaucracy { get; set; }

        public double AiProgram { get; set; }

        public double Ubi { get; set; }

        public double AgingBurden { get; set; }

        public double Programs { get; set; }

        public double PriceSupport { get; set; }

        public double Dividend { get; set; }

        public double Projects { get; set; }

        public double Unpaid { get; set; }

        public double Disposable { get; set; }

        public double PrimaryCost { get; set; }

        public double Basket { get; set; }

        public double Consumed { get; set; }

        public double WrittenOff { get; set; }

        public Dictionary<string, double> Spending { get; set; } = new Dictionary<string, double>();

        public Dictionary<string, double> OutputParts { get; set; } = new Dictionary<string, double>();

        public double Revenue => IncomeTax + Corporate + Consumption + Customs + Dividend;

        public double Deficit =>
            SpendingSum() + Interest + Bureaucracy + AiProgram + Ubi + AgingBurden + Programs + PriceSupport - Revenue;

        public static FlowBooks Empty(SpendingPlan plan)
        {
            var books = new FlowBooks();
            foreach (SpendingCategory category in plan.Categories)
            {
                books.Spending[category.CategoryId] = 0.0;
            }

            return books;
        }

        public FlowBooks Clone()
        {
            var copy = (FlowBooks)MemberwiseClone();
            copy.Spending = new Dictionary<string, double>(Spending);
            copy.OutputParts = new Dictionary<string, double>();
            return copy;
        }

        public void Add(FlowBooks other)
        {
            Output += other.Output;
            ConstantOutput += other.ConstantOutput;
            IncomeTax += other.IncomeTax;
            Corporate += other.Corporate;
            Customs += other.Customs;
            Consumption += other.Consumption;
            Interest += other.Interest;
            Bureaucracy += other.Bureaucracy;
            AiProgram += other.AiProgram;
            Ubi += other.Ubi;
            AgingBurden += other.AgingBurden;
            Programs += other.Programs;
            PriceSupport += other.PriceSupport;
            Dividend += other.Dividend;
            Unpaid += other.Unpaid;
            Disposable += other.Disposable;
            PrimaryCost += other.PrimaryCost;
            Basket += other.Basket;
            Consumed += other.Consumed;
            WrittenOff += other.WrittenOff;
            foreach (KeyValuePair<string, double> item in other.Spending)
            {
                Spending[item.Key] = (Spending.TryGetValue(item.Key, out double total) ? total : 0.0) + item.Value;
            }

            foreach (KeyValuePair<string, double> part in other.OutputParts)
            {
                double known = OutputParts.TryGetValue(part.Key, out double total) ? total : 0.0;
                OutputParts[part.Key] = known + part.Value;
            }
        }

        protected override void Rewire(ForkMap map)
        {
            Spending = map.Copy(Spending);
            OutputParts = map.Copy(OutputParts);
        }

        private double SpendingSum()
        {
            double total = 0.0;
            foreach (double value in Spending.Values)
            {
                total += value;
            }

            return total;
        }
    }
}
