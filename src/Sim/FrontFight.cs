using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using Sides = System.ValueTuple<GS.Sim.FrontSide, GS.Sim.FrontSide>;

namespace GS.Sim
{
    internal static class FrontFight
    {
        public static void Run(WarField field, Front front, double weeks)
        {
            var sideA = new FrontSide(field, front.SideA, front.SideB, weeks);
            var sideB = new FrontSide(field, front.SideB, front.SideA, weeks);
            if (sideA.Border.Count > 0 && sideB.Border.Count > 0)
            {
                Fight(field, front, (sideA, sideB), weeks);
                MissileStrike.Run(field, front, weeks);
                return;
            }

            if (!AmphibiousFight.Run(field, front, (sideA, sideB), weeks))
            {
                sideA.Strain(weeks);
                sideB.Strain(weeks);
            }

            MissileStrike.Run(field, front, weeks);
        }

        internal static void Warn(WarField field, Front front, FrontSide side)
        {
            bool isStarved = side.Ratio < field.Rules.Combat.Supply.CollapseBelow;
            string key = side.CountryId + ">" + front.StartYear;
            if (isStarved && field.Starved.Add(key))
            {
                field.Events.Add(WarEvent.Starved(field.Year, side.CountryId, front.Other(side.CountryId)));
            }
        }

        internal static void Capture(WarField field, Front front, Sides pair, IReadOnlyList<string> targets)
        {
            (FrontSide winner, FrontSide loser) = pair;
            string? target = FrontLine.Target(field.Map, field.Rules.Combat.Battle, targets);
            front.Balance = 0.0;
            if (target == null)
            {
                return;
            }

            field.Map.Occupy(target, winner.CountryId);
            field.Damage.Capture(target, field.DamageScale(target));
            bool isStarved = loser.Ratio < field.Rules.Combat.Supply.CollapseBelow;
            var taken = new List<string> { target };
            var seized = WarEvent.Captured(field.Year, winner.CountryId, loser.CountryId, target);
            field.Events.Add(seized.WithGround(taken, isStarved));
            if (!field.Map.Holds(loser.CountryId))
            {
                Conquer(field, front, winner, loser);
            }
        }

        internal static void ClearSanctions(WarField field, string targetId)
        {
            string key = TradeKeys.Sanction + targetId;
            var clear = new Dictionary<string, int> { { key, 0 } };
            foreach (string id in field.Countries.Keys)
            {
                if (id == targetId || !field.Finance.Knows(id))
                {
                    continue;
                }

                FiscalPolicy policy = field.Finance.Policy(id);
                if (policy.Steps.TryGetValue(key, out int step) && step > 0)
                {
                    field.Finance.Adopt(id, policy.With(clear));
                }
            }
        }

        private static void Fight(WarField field, Front front, Sides sides, double weeks)
        {
            (FrontSide sideA, FrontSide sideB) = sides;
            BattleRules battle = field.Rules.Combat.Battle;
            var allySupport = AllySupport.Strength(field, front);
            Clash clash = Measure(field, front, sides, (allySupport.Total, weeks));
            BattleResult result = BattleRule.Resolve(clash, battle, weeks);
            Warn(field, front, sideA);
            Warn(field, front, sideB);
            sideA.Spend(result.LossesA, weeks);
            double defenderLoss = AllySupport.ApplyLossShare(field, result.LossesB, allySupport.Contributors);
            sideB.Spend(defenderLoss, weeks);
            front.Balance += result.BalanceShift;
            if (front.Balance >= battle.CaptureAt)
            {
                Capture(field, front, (sideA, sideB), sideB.Border);
            }
            else if (front.Balance <= -battle.CaptureAt)
            {
                Capture(field, front, (sideB, sideA), sideA.Border);
            }
        }

        private static Clash Measure(WarField field, Front front, Sides sides, (double Ally, double Weeks) span)
        {
            (FrontSide sideA, FrontSide sideB) = sides;
            double support = TheaterPressure.Resolve(field, front, (sideA.Border, sideB.Border), span.Weeks);
            double powerA = sideA.Strength * (1.0 + System.Math.Max(0.0, support));
            double powerB = (sideB.Strength + span.Ally) * (1.0 + System.Math.Max(0.0, -support));
            return new Clash(powerA, powerB, sideA.Defence, sideB.Defence);
        }

        private static void Conquer(WarField field, Front front, FrontSide winner, FrontSide loser)
        {
            string winnerId = winner.CountryId;
            string loserId = loser.CountryId;
            var deal = new PeaceSettlement(winnerId, loserId, PeaceTerms.KeepOccupied, field.Rules.Terms.Occupation);
            var changes = PeaceDeal.Settle(field.Map, field.Countries, deal);
            field.Book.Close(front);
            ClearSanctions(field, loserId);
            if (changes.Count > 0)
            {
                AnnexPenalty.Apply(field, changes);
            }

            var moved = changes.Select(change => change.ProvinceId).ToList();
            field.Events.Add(WarEvent.Conquest(field.Year, winner.CountryId, loser.CountryId).WithGround(moved, false));
        }
    }
}
