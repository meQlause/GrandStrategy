using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Sim
{
    internal static class FrontReader
    {
        public static IReadOnlyList<FrontReading> Read(WarStep war) =>
            war.Book.Fronts.Where(front => IsBound(war, front)).Select(front => Read(war, front)).ToList();

        public static IReadOnlyList<GroundReading> Moved(WarStep war)
        {
            TerritoryMap map = war.Map;
            PostwarBook postwar = war.Book.Postwar;
            var occupied = postwar.All.SelectMany(item => Held(map, item));
            return map
                .Moved.Where(id => !postwar.IsOccupied(map.Controller(id)))
                .Select(id => new GroundReading(id, map.Home(id), map.Owner(id), map.Controller(id)))
                .Concat(occupied)
                .ToList();
        }

        private static IEnumerable<GroundReading> Held(TerritoryMap map, PostwarOccupation item) =>
            map.HeldBy(item.OccupiedId)
                .Select(id => new GroundReading(id, map.Home(id), item.OccupiedId, item.OccupierId));

        private static bool IsBound(WarStep war, Front front) =>
            war.FindCountry(front.SideA) != null && war.FindCountry(front.SideB) != null;

        private static FrontReading Read(WarStep war, Front front)
        {
            Ids borderA = FrontLine.Border(war.Map, front.SideA, front.SideB);
            Ids borderB = FrontLine.Border(war.Map, front.SideB, front.SideA);
            bool isSea = borderA.Count == 0 || borderB.Count == 0;
            Ids openA = isSea ? Landings(war, front.SideA, front.SideB) : borderB;
            Ids openB = isSea ? Counter(war, front, openA) : borderA;
            FrontForce sideA = Force(war, front.SideA, openA);
            FrontForce sideB = Force(war, front.SideB, openB);
            return new FrontReading(sideA, sideB, front.StartYear)
            {
                IsSea = isSea,
                Balance = front.Balance,
                CaptureAt = war.Rules.Combat.Battle.CaptureAt,
            };
        }

        private static List<string> Counter(WarStep war, Front front, Ids openA) =>
            openA.Count > 0 ? new List<string>() : Landings(war, front.SideB, front.SideA);

        private static List<string> Landings(WarStep war, string invaderId, string defenderId)
        {
            NavalRules naval = war.Rules.Combat.Field.Naval;
            double attack = FleetRule.Readiness(war.FindCountry(invaderId)!.Ledger, war.Rules);
            double shield = FleetRule.Readiness(war.FindCountry(defenderId)!.Ledger, war.Rules);
            return FleetRule.CanInvade(attack, shield, naval.Amphibious)
                ? SeaRoutes.Between(war.Map, naval, invaderId, defenderId).SelectMany(item => item.TargetPorts).ToList()
                : new List<string>();
        }

        private static FrontForce Force(WarStep war, string countryId, Ids open)
        {
            WarRules rules = war.Rules;
            BattlefieldRules field = rules.Combat.Field;
            StockLedger ledger = war.FindCountry(countryId)!.Ledger;
            string goal = FrontLine.Target(war.Map, rules.Combat.Battle, open) ?? string.Empty;
            return new FrontForce(countryId, war.Map.HeldBy(countryId).ToList(), goal)
            {
                Troops = ledger.Get(rules.Stocks.TroopsId),
                Fleet = Stock(ledger, field.Naval.Fleet.StockId),
                Aircraft = field.Theaters.Sum(rule => Stock(ledger, rule.StockId)),
                Missiles = Stock(ledger, field.Missiles.StockId),
            };
        }

        private static double Stock(StockLedger ledger, string stockId) =>
            string.IsNullOrEmpty(stockId) ? 0.0 : ledger.Get(stockId);
    }
}
