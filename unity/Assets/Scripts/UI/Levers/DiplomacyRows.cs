using System;
using System.Linq;
using GS.Core;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class DiplomacyRows
    {
        public static void Add(RectTransform column, SectionContext context)
        {
            Offers(column, context);
            string target = context.Country != context.Player ? context.Country : context.Target;
            if (target == context.Player)
            {
                return;
            }

            SectionKit.Heading(column, context.NameOf(target));
            var diplomacy = context.Session.ReadCountry(context.Player)?.Diplomacy;
            bool isAlly = diplomacy != null && diplomacy.Allies.Contains(target);
            bool isPartner = diplomacy != null && diplomacy.TradePartners.Contains(target);
            Move(column, context, Alliance(target, isAlly), Text("pertahanan", isAlly, "Aliansi"));
            Move(column, context, Pact(target, isPartner), Text("pakta_dagang", isPartner, "Pakta dagang"));
            NotchRow.Add(column, context, "sanction:" + target);
            foreach (WarOption aid in context.Sim.Choices.WarOptions(context.Player).Where(item => IsAid(item, target)))
            {
                WarRows.Offers(column, context, aid);
            }

            WarRows.Declare(column, context, target);
        }

        public static void Move(RectTransform column, SectionContext context, DiplomacyMove move, ActionSpec spec)
        {
            string key = $"diplomacy:{move.Kind}:{move.TargetId}:{move.ExtraId}";
            spec.Run = () =>
            {
                bool isSent = context.Sim.ProposeDiplomacy(context.Player, move);
                context.Say(isSent ? key : string.Empty);
            };
            if (context.Confirm == key)
            {
                spec.Lock = "Sudah dikirim";
            }

            ActionRow.Add(column, spec);
        }

        private static bool IsAid(WarOption option, string target) =>
            option.Move.Kind == WarMoveKind.SendAid && option.Move.TargetId == target;

        private static DiplomacyMove Alliance(string target, bool isAlly) =>
            new DiplomacyMove(
                isAlly ? DiplomacyMoveKind.BreakAlliance : DiplomacyMoveKind.ProposeAlliance,
                target,
                null
            );

        private static DiplomacyMove Pact(string target, bool isPartner) =>
            new DiplomacyMove(
                isPartner ? DiplomacyMoveKind.BreakTradePact : DiplomacyMoveKind.ProposeTradePact,
                target,
                null
            );

        private static ActionSpec Text(string icon, bool isActive, string name) =>
            isActive
                ? new ActionSpec(icon, "Akhiri " + name.ToLowerInvariant(), "Sedang berlaku")
                : new ActionSpec(icon, "Ajukan " + name.ToLowerInvariant(), "Menunggu jawaban mereka");

        private static void Offers(RectTransform column, SectionContext context)
        {
            foreach (PactOffer offer in context.Sim.PendingDiplomacyOffers(context.Player))
            {
                string from = context.NameOf(offer.ProposerId);
                Answer(column, context, (offer.OfferId, true), new ActionSpec("pakta_dagang", "Terima", from));
                Answer(column, context, (offer.OfferId, false), new ActionSpec("tutup", "Tolak", from));
            }
        }

        private static void Answer(
            RectTransform column,
            SectionContext context,
            (string OfferId, bool IsAccepted) reply,
            ActionSpec spec
        )
        {
            spec.Run = () =>
            {
                context.Sim.RespondDiplomacyOffer(reply.OfferId, reply.IsAccepted);
                context.Refresh();
            };
            ActionRow.Add(column, spec);
        }
    }
}
