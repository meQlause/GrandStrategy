using System.Globalization;
using System.Linq;
using GS.Actors;
using GS.Sim;

namespace GS.Console
{
    internal static class ActorKronik
    {
        private const string NoChange = "tidak ada perubahan yang cukup berharga";

        public static string Line(ActorEvent item)
        {
            switch (item.Kind)
            {
                case ActorEventKind.LeaderStarted:
                    return NewLeader(item);
                case ActorEventKind.AgendaMet:
                    string bonus = item.Amount.ToString("F1", CultureInfo.InvariantCulture);
                    return Agenda(item) + "tercapai (modal politik +" + bonus + ")";
                case ActorEventKind.AgendaMissed:
                    return Agenda(item) + "gagal";
                default:
                    return Adopted(item);
            }
        }

        private static string NewLeader(ActorEvent item)
        {
            string traits = string.Join(", ", item.Traits.Select(Title));
            return "pemimpin baru (" + traits + "), agenda: " + Words(item.Subject);
        }

        private static string Agenda(ActorEvent item)
        {
            return "agenda '" + Words(item.Subject) + "' ";
        }

        private static string Adopted(ActorEvent item)
        {
            bool isCrisis = item.Kind == ActorEventKind.CrisisOptionAdopted;
            string head = isCrisis ? "krisis utang, memilih " + Words(item.Subject) : Change(item);
            string reason = item.Reasons.Count > 0 ? string.Join(", ", item.Reasons.Select(Describe)) : NoChange;
            string months = item.DelayMonths.ToString(CultureInfo.InvariantCulture);
            string delay = item.DelayMonths > 0 ? " (berlaku dalam " + months + " bulan)" : string.Empty;
            return head + ": " + reason + delay;
        }

        private static string Change(ActorEvent item)
        {
            if (item.Moves.Count == 0)
            {
                return Words(item.Subject);
            }

            string text = string.Join(" + ", item.Moves.Select(Move));
            return item.Moves.Count > 1 ? "paket " + text : text;
        }

        private static string Move(LeverMove move)
        {
            return Words(move.LeverId) + " " + Words(move.From) + " → " + Words(move.Target);
        }

        private static string Describe(ScoreTerm term)
        {
            return Words(term.Name) + " " + term.Delta.ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
        }

        private static string Words(string id)
        {
            return id.Replace('_', ' ');
        }

        private static string Title(string id)
        {
            return char.ToUpperInvariant(id[0]) + id.Substring(1);
        }
    }
}
