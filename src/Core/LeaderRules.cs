using Agendas = System.Collections.Generic.IReadOnlyList<GS.Core.AgendaGoal>;
using Traits = System.Collections.Generic.IReadOnlyList<GS.Core.LeaderTrait>;

namespace GS.Core
{
    public sealed class LeaderRules
    {
        public LeaderRules(Traits traits, Agendas agendas, YearSpan term, double bonus)
        {
            Traits = traits;
            Agendas = agendas;
            Term = term;
            AgendaBonus = bonus;
        }

        public Traits Traits { get; }

        public Agendas Agendas { get; }

        public YearSpan Term { get; }

        public double AgendaBonus { get; }
    }
}
