namespace GS.Research
{
    public sealed class BudgetLevel
    {
        public BudgetLevel(string name, double gdpShare)
        {
            Name = name;
            GdpShare = gdpShare;
        }

        public string Name { get; }

        public double GdpShare { get; }
    }
}
