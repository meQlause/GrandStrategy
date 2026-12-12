using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using Ports = System.Collections.Generic.IReadOnlyList<string>;
using SideInfo = System.ValueTuple<System.ValueTuple<GS.Sim.FrontSide, GS.Sim.FrontSide>, double>;
using Sides = System.ValueTuple<GS.Sim.FrontSide, GS.Sim.FrontSide>;

namespace GS.Sim
{
    internal static class AmphibiousFight
    {
        public static bool Run(WarField field, Front front, Sides sides, double weeks)
        {
            (FrontSide sideA, FrontSide sideB) = sides;
            NavalRules naval = field.Rules.Combat.Field.Naval;
            double readyA = FleetRule.Readiness(field.Countries[front.SideA].Ledger, field.Rules);
            double readyB = FleetRule.Readiness(field.Countries[front.SideB].Ledger, field.Rules);
            bool invadesA = FleetRule.CanInvade(readyA, readyB, naval.Amphibious);
            bool invadesB = !invadesA && FleetRule.CanInvade(readyB, readyA, naval.Amphibious);
            if (!invadesA && !invadesB)
            {
                return false;
            }

            FrontSide invader = invadesA ? sideA : sideB;
            FrontSide defender = invadesA ? sideB : sideA;
            if (invader.Strength <= 0.0)
            {
                return false;
            }

            var routes = SeaRoutes.Between(field.Map, naval, invader.CountryId, defender.CountryId);
            if (routes.Count == 0)
            {
                return false;
            }

            Engage(field, front, sides, BuildLanding(routes, invadesA, weeks));
            return true;
        }

        private static Landing BuildLanding(IReadOnlyList<SeaRoute> routes, bool invadesA, double weeks)
        {
            var originPorts = routes.SelectMany(route => route.OriginPorts).Distinct().ToList();
            var targetPorts = routes.SelectMany(route => route.TargetPorts).Distinct().ToList();
            return new Landing(originPorts, targetPorts, invadesA, weeks);
        }

        private static void Engage(WarField field, Front front, Sides sides, Landing landing)
        {
            (FrontSide sideA, FrontSide sideB) = sides;
            BattleRules battle = field.Rules.Combat.Battle;
            var allySupport = AllySupport.Strength(field, front);
            Clash clash = BuildClash(field, front, (sides, allySupport.Total), landing);
            BattleResult result = BattleRule.Resolve(clash, battle, landing.Weeks);
            FrontFight.Warn(field, front, sideA);
            FrontFight.Warn(field, front, sideB);
            sideA.Spend(result.LossesA, landing.Weeks);
            double defenderLoss = AllySupport.ApplyLossShare(field, result.LossesB, allySupport.Contributors);
            sideB.Spend(defenderLoss, landing.Weeks);
            FrontSide invader = landing.InvadesA ? sideA : sideB;
            FleetRule.ConsumeAmphibious(field.Countries[invader.CountryId].Ledger, field.Rules, landing.Weeks);
            double shifted = front.Balance + result.BalanceShift;
            front.Balance = landing.InvadesA ? Math.Max(0.0, shifted) : Math.Min(0.0, shifted);
            CaptureIfReady(field, front, sides, landing);
        }

        private static Clash BuildClash(WarField field, Front front, SideInfo sideInfo, Landing landing)
        {
            (FrontSide sideA, FrontSide sideB) = sideInfo.Item1;
            Ports portsA = landing.InvadesA ? landing.OriginPorts : landing.TargetPorts;
            Ports portsB = landing.InvadesA ? landing.TargetPorts : landing.OriginPorts;
            var ports = (portsA, portsB);
            double support = TheaterPressure.Resolve(field, front, ports, landing.Weeks);
            AmphibiousRules rules = field.Rules.Combat.Field.Naval.Amphibious;
            double penalty = Math.Max(0.0, 1.0 - rules.AttackPenalty);
            double powerA = sideA.Strength * (landing.InvadesA ? penalty : 1.0) * (1.0 + Math.Max(0.0, support));
            double baseB = sideB.Strength + (landing.InvadesA ? sideInfo.Item2 : 0.0);
            double powerB = baseB * (landing.InvadesA ? 1.0 : penalty) * (1.0 + Math.Max(0.0, -support));
            double shore = FrontLine.Defence(field.Map, field.Rules.Combat.Battle, landing.TargetPorts);
            double defence = shore + rules.ShoreDefence;
            return new Clash(powerA, powerB, landing.InvadesA ? 0.0 : defence, landing.InvadesA ? defence : 0.0);
        }

        private static void CaptureIfReady(WarField field, Front front, Sides sides, Landing landing)
        {
            (FrontSide sideA, FrontSide sideB) = sides;
            double captureAt = field.Rules.Combat.Battle.CaptureAt;
            if (landing.InvadesA && front.Balance >= captureAt)
            {
                FrontFight.Capture(field, front, (sideA, sideB), landing.TargetPorts);
            }
            else if (!landing.InvadesA && front.Balance <= -captureAt)
            {
                FrontFight.Capture(field, front, (sideB, sideA), landing.TargetPorts);
            }
        }

        private readonly struct Landing
        {
            public Landing(Ports originPorts, Ports targetPorts, bool invadesA, double weeks)
            {
                OriginPorts = originPorts;
                TargetPorts = targetPorts;
                InvadesA = invadesA;
                Weeks = weeks;
            }

            public Ports OriginPorts { get; }

            public Ports TargetPorts { get; }

            public bool InvadesA { get; }

            public double Weeks { get; }
        }
    }
}
