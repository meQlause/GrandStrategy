using Groups = System.Collections.Generic.IReadOnlyList<GS.Core.GroupDefinition>;

namespace GS.Core
{
    public sealed class SocietyRules
    {
        public SocietyRules(Groups groups, SocietyTuning tuning, ConsequenceRules effects, SocietyReporting reporting)
        {
            Groups = groups;
            Tuning = tuning;
            Consequences = effects;
            Reporting = reporting;
        }

        public Groups Groups { get; }

        public SocietyTuning Tuning { get; }

        public ConsequenceRules Consequences { get; }

        public SocietyReporting Reporting { get; }

        public CorruptionRules Corruption { get; private set; } = CorruptionRules.None;

        public DirectionDriftRules DirectionDrift { get; private set; } = DirectionDriftRules.None;

        public SocietyRules WithGovernance(CorruptionRules corruption, DirectionDriftRules drift)
        {
            return new SocietyRules(Groups, Tuning, Consequences, Reporting)
            {
                Corruption = corruption ?? CorruptionRules.None,
                DirectionDrift = drift ?? DirectionDriftRules.None,
            };
        }
    }
}
