using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal sealed class CapitalFight : Forkable
    {
        private readonly double _captureAt;
        private StockLedger _rebels = new StockLedger();

        public CapitalFight(double captureAt)
        {
            _captureAt = captureAt;
        }

        public double Balance { get; private set; }

        public bool IsCrushed => Balance >= _captureAt;

        public bool IsLost => Balance <= -_captureAt;

        public double Tilt => Balance / _captureAt;

        public double Troops(WarRules rules) => _rebels.Get(rules.Stocks.TroopsId);

        public void Join(Country country, WarRules rules, double share)
        {
            Move(country.Ledger, _rebels, rules.Stocks.TroopsId, share);
            Move(country.Ledger, _rebels, rules.Stocks.EquipmentId, share);
        }

        public void Enlist(WarRules rules, double people)
        {
            _rebels.Add(rules.Stocks.TroopsId, people);
            _rebels.Add(rules.Stocks.EquipmentId, people);
        }

        public void Month(WarStep war, Country country)
        {
            WarRules rules = war.Rules;
            BattleRules battle = rules.Combat.Battle;
            double weeks = (double)TickScheduler.WeeksPerYear / TickScheduler.MonthsPerYear;
            double state = war.StrengthOf(country, country.Ledger, true);
            double rebels = war.StrengthOf(country, _rebels, false);
            BattleResult result = BattleRule.Resolve(new Clash(state, rebels, 0.0, 0.0), battle, weeks);
            country.Ledger.Remove(rules.Stocks.TroopsId, result.LossesA);
            _rebels.Remove(rules.Stocks.TroopsId, result.LossesB);
            Balance += result.BalanceShift;
        }

        public void Dissolve(Country country, WarRules rules)
        {
            Move(_rebels, country.Ledger, rules.Stocks.TroopsId, 1.0);
            Move(_rebels, country.Ledger, rules.Stocks.EquipmentId, 1.0);
        }

        protected override void Rewire(ForkMap map) => _rebels = map.Fork(_rebels);

        private static void Move(StockLedger source, StockLedger target, string stockId, double share) =>
            target.Add(stockId, source.Remove(stockId, source.Get(stockId) * share));
    }
}
