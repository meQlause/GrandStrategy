using System.Linq;
using GS.Core;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class WarRows
    {
        public static void Front(RectTransform column, SectionContext context)
        {
            if (context.Country != context.Player)
            {
                return;
            }

            Moves(column, context, WarMoveKind.SendAid);
            Moves(column, context, WarMoveKind.ProxySupply);
            SectionKit.Heading(column, "Tangga nuklir");
            Moves(column, context, WarMoveKind.NuclearThreat);
            Moves(column, context, WarMoveKind.NuclearTactical);
            Moves(column, context, WarMoveKind.NuclearStrategic);
        }

        public static void Peace(RectTransform column, SectionContext context)
        {
            if (context.Country != context.Player)
            {
                return;
            }

            Incoming(column, context);
            SectionKit.Heading(column, "Tawarkan damai");
            Moves(column, context, WarMoveKind.Propose);
            Occupation(column, context);
        }

        public static void Declare(RectTransform column, SectionContext context, string target)
        {
            bool isArmed = context.Confirm == "war:" + target;
            var spec = new ActionSpec(
                "front",
                isArmed ? "Tekan sekali lagi untuk perang" : "Nyatakan perang",
                $"Membuka front melawan {context.NameOf(target)}"
            )
            {
                Run = () => context.Ask("war:" + target, () => context.Sim.Player.DeclareWar(context.Player, target)),
            };
            ActionRow.Add(column, spec);
        }

        public static void Offers(RectTransform column, SectionContext context, WarOption option)
        {
            WarMove move = option.Move;
            WarMoveText text = WarMoveText.From(move);
            string key = $"move:{move.Kind}:{move.TargetId}:{move.Terms}";
            string line = option.Money > 0.0 ? MoneyText.Cost(context, option.Money) + " · " + text.Line : text.Line;
            var spec = new ActionSpec(text.Icon, $"{text.Title} · {context.NameOf(move.TargetId)}", line)
            {
                Cost = option.Cost.ToString("0.0#", ChartFormat.Culture) + " MP",
                Lock = option.CanAfford ? string.Empty : "Modal politik kurang",
                Run = () => context.Ask(key, () => context.Sim.Choices.TakeWarMove(context.Player, move)),
            };
            if (context.Confirm == key)
            {
                spec = WarMoveText.Armed(spec);
            }

            ActionRow.Add(column, spec);
        }

        private static void Occupation(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Pendudukan");
            var mine = context.Sim.ReadOccupations().Where(item => Involves(item, context)).ToList();
            foreach (OccupationReading item in mine)
            {
                string unrest = item.Resistance.ToString("P0", ChartFormat.Culture);
                string names = $"{context.NameOf(item.OccupierId)} menduduki {context.NameOf(item.OccupiedId)}";
                SectionKit.Note(column, $"{names} sampai {item.EndYear}. Perlawanan {unrest}.");
            }

            Moves(column, context, WarMoveKind.LeaveOccupied);
            Moves(column, context, WarMoveKind.AnnexOccupied);
        }

        private static bool Involves(OccupationReading item, SectionContext context) =>
            item.OccupierId == context.Player || item.OccupiedId == context.Player;

        private static void Moves(RectTransform column, SectionContext context, WarMoveKind kind)
        {
            var found = context.Sim.Choices.WarOptions(context.Player).Where(item => item.Move.Kind == kind).ToList();
            foreach (WarOption option in found.Take(3))
            {
                Offers(column, context, option);
            }

            if (found.Count == 0)
            {
                WarMoveText text = WarMoveText.From(new WarMove(kind, string.Empty, PeaceTerms.StatusQuo));
                ActionRow.Add(column, new ActionSpec(text.Icon, text.Title, text.Line) { Lock = text.Need });
            }
        }

        private static void Incoming(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Tawaran masuk");
            var offers = context.Sim.Choices.PeaceOffers(context.Player);
            if (offers.Count == 0)
            {
                SectionKit.Note(column, "Belum ada tawaran damai.");
            }

            foreach (PeaceOffer offer in offers)
            {
                string terms = offer.Terms == PeaceTerms.KeepOccupied ? "wilayah direbut tetap" : "batas semula";
                Answer(column, context, (offer, true), new ActionSpec("damai", "Terima damai", terms));
                Answer(column, context, (offer, false), new ActionSpec("tutup", "Tolak tawaran", terms));
            }
        }

        private static void Answer(
            RectTransform column,
            SectionContext context,
            (PeaceOffer Offer, bool IsAccepted) reply,
            ActionSpec spec
        )
        {
            spec.Run = () =>
            {
                context.Sim.Choices.AnswerPeace(context.Player, reply.Offer.ProposerId, reply.IsAccepted);
                context.Refresh();
            };
            ActionRow.Add(column, spec);
        }
    }
}
