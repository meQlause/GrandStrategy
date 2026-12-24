using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using Pair = System.ValueTuple<string, string>;

namespace GS.Sim
{
    internal static class Victory
    {
        public static void Claim(WarField field, Front front, string winnerId, string loserId)
        {
            field.Book.Close(front);
            if (Annexes(field, winnerId, loserId))
            {
                Conquer(field, winnerId, loserId);
                CloseRest(field, loserId);
            }
            else
            {
                Occupy(field, winnerId, loserId);
            }
        }

        public static void Annex(WarField field, PostwarOccupation occupation)
        {
            field.Book.Postwar.Close(occupation);
            foreach (string id in field.Map.OwnedBy(occupation.OccupiedId).ToList())
            {
                field.Map.Occupy(id, occupation.OccupierId);
            }

            Conquer(field, occupation.OccupierId, occupation.OccupiedId);
        }

        private static bool Annexes(WarField field, string winnerId, string loserId)
        {
            SettlementRules rules = field.Rules.Settlement;
            bool isPlayer = winnerId == field.Diplomacy?.PlayerCountryId;
            bool isLast = field.Book.DefeatsBy(winnerId, loserId) + 1 >= rules.DefeatsToAnnex;
            return !rules.IsActive || (isLast && !isPlayer) || SharesOrigin(field, winnerId, loserId);
        }

        private static bool SharesOrigin(WarField field, string winnerId, string loserId)
        {
            var origins = field.Map.OwnedBy(winnerId).Select(field.Map.Home).ToHashSet(StringComparer.Ordinal);
            return field.Map.OwnedBy(loserId).Select(field.Map.Home).Any(origins.Contains);
        }

        private static void Conquer(WarField field, string winnerId, string loserId)
        {
            IReadOnlyList<ProvinceChange> changes = Settle(field, (winnerId, loserId), PeaceTerms.KeepOccupied);
            FrontFight.ClearSanctions(field, loserId);
            if (changes.Count > 0)
            {
                AnnexPenalty.Apply(field, changes);
            }

            var moved = changes.Select(change => change.ProvinceId).ToList();
            field.Events.Add(WarEvent.Conquest(field.Year, winnerId, loserId).WithGround(moved, false));
        }

        private static void CloseRest(WarField field, string loserId)
        {
            foreach (Front front in field.Book.FrontsOf(loserId))
            {
                field.Book.Close(front);
                Settle(field, (front.Other(loserId), loserId), PeaceTerms.KeepOccupied);
            }
        }

        private static void Occupy(WarField field, string winnerId, string loserId)
        {
            double score = field.Map.Score(winnerId, loserId);
            Settle(field, (winnerId, loserId), PeaceTerms.StatusQuo);
            SettlementRules rules = field.Rules.Settlement;
            field.Book.MarkVictory(winnerId, loserId, field.Year + rules.TruceYears);
            var move = new WarMove(WarMoveKind.Propose, loserId, PeaceTerms.StatusQuo);
            field.Events.Add(WarEvent.Peace(field.Year, move, winnerId, score));
            int endYear = field.Year + rules.Occupation.Years;
            var occupation = new PostwarOccupation(winnerId, loserId, field.Year, endYear);
            field.Book.Postwar.Open(occupation);
            field.Events.Add(WarEvent.Occupied(field.Year, occupation));
        }

        private static IReadOnlyList<ProvinceChange> Settle(WarField field, Pair sides, PeaceTerms terms)
        {
            (string winnerId, string loserId) = sides;
            var deal = new PeaceSettlement(winnerId, loserId, terms, field.Rules.Terms.Occupation);
            return PeaceDeal.Settle(field.Map, field.Countries, deal);
        }
    }
}
