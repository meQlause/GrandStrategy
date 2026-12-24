namespace GS.Data
{
    public sealed class RevoltRules
    {
        public double MaxStability { get; internal set; }

        public double TroopsPerPerson { get; internal set; }

        public double MinSeparatism { get; internal set; }

        public int WarningMonths { get; internal set; }

        public int MaxFactions { get; internal set; }

        public int CooldownYears { get; internal set; }

        public int CrisisWeeks { get; internal set; }

        public double RecogniseBelow { get; internal set; }

        public double Defection { get; internal set; }

        public double MilitiaShare { get; internal set; }

        public double NewOrderTrust { get; internal set; }

        public double NewOrderStability { get; internal set; }
    }
}
