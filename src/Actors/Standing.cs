using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Actors
{
    public sealed class Standing
    {
        public Standing(Amounts power, Leader leader, int year, double capitalFill)
        {
            Power = power;
            Leader = leader;
            Year = year;
            CapitalFill = capitalFill;
        }

        public Amounts Power { get; }

        public Leader Leader { get; }

        public int Year { get; }

        public double CapitalFill { get; }

        public AgendaGoal Agenda => Leader.Agenda;

        public Amounts Bias => Leader.Bias;
    }
}
