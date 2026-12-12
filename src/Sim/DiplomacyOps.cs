using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal static class DiplomacyOps
    {
        public static bool Apply(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            return move.Kind switch
            {
                DiplomacyMoveKind.ProposeAlliance => Propose(step, actorId, move.TargetId, PactKind.Alliance),
                DiplomacyMoveKind.ProposeTradePact => Propose(step, actorId, move.TargetId, PactKind.TradePact),
                DiplomacyMoveKind.BreakAlliance => BreakPact(step, move, actorId, models),
                DiplomacyMoveKind.BreakTradePact => BreakPact(step, move, actorId, models),
                DiplomacyMoveKind.CreateOrganization => CreateOrg(step, move, actorId, models),
                DiplomacyMoveKind.JoinOrganization => JoinOrg(step, move, actorId, models),
                DiplomacyMoveKind.LeaveOrganization => LeaveOrg(step, move, actorId, models),
                _ => false,
            };
        }

        private static bool Propose(DiplomacyStep step, string actorId, string targetId, PactKind kind)
        {
            if (step.IsForecast)
            {
                if (kind == PactKind.Alliance)
                {
                    step.Book.AddAlliance(actorId, targetId);
                }
                else
                {
                    step.Book.AddTradePact(actorId, targetId);
                }

                return true;
            }

            int expires = step.Year + step.Rules.Bilateral.OfferExpiryYears;
            step.Book.AddOffer(new PactOffer(actorId, targetId, kind, expires));
            step.Book.MarkCooldown(actorId, targetId, step.Year);
            step.Record(new DiplomacyRecord(step.Year, actorId, targetId, "tawaran") { Detail = kind.ToString() });
            return true;
        }

        private static bool BreakPact(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            bool isAlly = move.Kind == DiplomacyMoveKind.BreakAlliance;
            string targetId = move.TargetId;
            bool removed = isAlly
                ? step.Book.RemoveAlliance(actorId, targetId)
                : step.Book.RemoveTradePact(actorId, targetId);
            if (!removed)
            {
                return false;
            }

            double penalty = step.Rules.Bilateral.BreakPactRelationPenalty;
            if (penalty > 0.0)
            {
                string relationKind = isAlly ? RelationKinds.Alliance : RelationKinds.TradePact;
                models.Trade.Relations.Nudge(targetId, actorId, new RelationCause(relationKind, actorId, -penalty));
            }

            step.Book.MarkCooldown(actorId, targetId, step.Year);
            string eventKind = isAlly ? "putus_aliansi" : "putus_pakta_dagang";
            step.Record(new DiplomacyRecord(step.Year, actorId, targetId, eventKind) { Detail = targetId });
            return true;
        }

        private static bool CreateOrg(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            if (move.ExtraId == null)
            {
                return false;
            }

            Organization? created = step.Book.Organizations.Create(actorId, move.TargetId, move.ExtraId, step.Year);
            if (created == null)
            {
                return false;
            }

            step.Book.Organizations.MarkCooldown(actorId, step.Year);
            DiplomacyWorldOps.SyncCountry(step, models, actorId);
            DiplomacyWorldOps.SyncCountry(step, models, move.TargetId);
            RecordDetail(step, actorId, move.TargetId, ("organisasi_dibentuk", created.Name));
            return true;
        }

        private static bool JoinOrg(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            Organization? org = step.Book.Organizations.Find(move.TargetId);
            if (org == null || !step.Book.Organizations.Join(move.TargetId, actorId))
            {
                return false;
            }

            step.Book.Organizations.MarkCooldown(actorId, step.Year);
            DiplomacyWorldOps.SyncCountry(step, models, actorId);
            RecordDetail(step, actorId, move.TargetId, ("organisasi_gabung", org.Name));
            return true;
        }

        private static bool LeaveOrg(DiplomacyStep step, DiplomacyMove move, string actorId, ModelSet models)
        {
            Organization? org = step.Book.Organizations.Find(move.TargetId);
            if (org == null)
            {
                return false;
            }

            var members = new List<string>(org.Members);
            if (!step.Book.Organizations.Leave(move.TargetId, actorId))
            {
                return false;
            }

            step.Book.Organizations.MarkCooldown(actorId, step.Year);
            foreach (string memberId in members)
            {
                DiplomacyWorldOps.SyncCountry(step, models, memberId);
            }

            RecordDetail(step, actorId, move.TargetId, ("organisasi_keluar", org.Name));
            return true;
        }

        private static void RecordDetail(DiplomacyStep step, string actorId, string targetId, (string K, string D) info)
        {
            step.Record(new DiplomacyRecord(step.Year, actorId, targetId, info.K) { Detail = info.D });
        }
    }
}
