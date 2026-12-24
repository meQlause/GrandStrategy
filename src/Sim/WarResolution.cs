using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class WarResolution
    {
        public static void Apply(WarField field, WarMove move, string actorId, IReadOnlyList<ScoreTerm> motives)
        {
            switch (move.Kind)
            {
                case WarMoveKind.Declare:
                    Declare(field, move, actorId, motives);
                    break;
                case WarMoveKind.SendAid:
                    AidAction.Execute(field, move, actorId);
                    break;
                case WarMoveKind.ProxySupply:
                    ProxyAction.Execute(field, move, actorId);
                    break;
                case WarMoveKind.AnnexOccupied:
                case WarMoveKind.LeaveOccupied:
                    Release(field, move, actorId);
                    break;
                case WarMoveKind.NuclearThreat:
                case WarMoveKind.NuclearTactical:
                case WarMoveKind.NuclearStrategic:
                    NuclearStrike.Execute(field, move, actorId);
                    break;
                default:
                    Settle(field, move, actorId);
                    break;
            }
        }

        private static void Declare(WarField field, WarMove move, string actorId, IReadOnlyList<ScoreTerm> motives)
        {
            bool hasTerritory = field.Map.Holds(actorId) && field.Map.Holds(move.TargetId);
            bool hasConflict = field.Book.IsAtWar(actorId) || field.Book.IsAtWar(move.TargetId);
            bool hasTruce = field.Book.HasTruce(actorId, move.TargetId, field.Year);
            bool isBarred = field.Book.Postwar.IsOccupied(actorId) || field.Book.Postwar.IsOccupied(move.TargetId);
            if (!hasTerritory || hasConflict || hasTruce || isBarred)
            {
                return;
            }

            field.Diplomacy?.HandleWarDeclaration(field, actorId, move.TargetId);
            field.Book.Open(actorId, move.TargetId, field.Year);
            double shock = field.Rules.Terms.Relations.Declare;
            field.Relations.Nudge(move.TargetId, actorId, new RelationCause(RelationKinds.War, actorId, shock));
            field.Events.Add(WarEvent.Declared(field.Year, move, actorId, motives));
        }

        private static void Release(WarField field, WarMove move, string actorId)
        {
            PostwarOccupation? occupation = field.Book.Postwar.Find(move.TargetId);
            if (occupation == null || occupation.OccupierId != actorId)
            {
                return;
            }

            if (move.Kind == WarMoveKind.AnnexOccupied)
            {
                Victory.Annex(field, occupation);
            }
            else
            {
                PostwarStep.End(field, occupation);
            }
        }

        private static void Settle(WarField field, WarMove move, string actorId)
        {
            Front? front = field.Book.FrontOf(actorId);
            if (front == null || !front.Involves(move.TargetId))
            {
                return;
            }

            double score = field.Map.Score(actorId, move.TargetId);
            var deal = new PeaceSettlement(actorId, move.TargetId, move.Terms, field.Rules.Terms.Occupation);
            var changes = PeaceDeal.Settle(field.Map, field.Countries, deal);
            field.Book.Close(front);
            if (!field.Map.Holds(move.TargetId))
            {
                FrontFight.ClearSanctions(field, move.TargetId);
            }

            if (changes.Count > 0)
            {
                AnnexPenalty.Apply(field, changes);
            }

            var moved = changes.Select(change => change.ProvinceId).ToList();
            field.Events.Add(WarEvent.Peace(field.Year, move, actorId, score).WithGround(moved, false));
        }
    }
}
