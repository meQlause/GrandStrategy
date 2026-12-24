using System;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal static class Recognition
    {
        public static void Answer(WarStep war, CollapseState state, RevoltRules rules, int year)
        {
            foreach (string rebelId in state.Rebels)
            {
                Front? front = war.Book.FrontBetween(state.CountryId, rebelId);
                if (front == null || !IsAsked(war.Book, state.CountryId, rebelId))
                {
                    continue;
                }

                double push = front.SideA == rebelId ? front.Balance : -front.Balance;
                if (push < rules.RecogniseBelow * war.Rules.Combat.Battle.CaptureAt)
                {
                    var accept = new WarMove(WarMoveKind.Accept, state.CountryId, PeaceTerms.StatusQuo);
                    war.Apply(accept, rebelId, Array.Empty<ScoreTerm>());
                    war.Book.MarkTruce(state.CountryId, rebelId, year + rules.CooldownYears);
                }
            }
        }

        private static bool IsAsked(WarBook book, string parentId, string rebelId) =>
            book.Offers.Any(offer => offer.ProposerId == parentId && offer.TargetId == rebelId);
    }
}
