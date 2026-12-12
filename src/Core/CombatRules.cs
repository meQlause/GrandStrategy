namespace GS.Core
{
    public sealed class CombatRules
    {
        public CombatRules(SupplyRules supply, ForceRules force, BattleRules battle, BattlefieldRules? field = null)
        {
            Supply = supply;
            Force = force;
            Battle = battle;
            Field = field ?? BattlefieldRules.None;
        }

        public SupplyRules Supply { get; }

        public ForceRules Force { get; }

        public BattleRules Battle { get; }

        public BattlefieldRules Field { get; }
    }
}
