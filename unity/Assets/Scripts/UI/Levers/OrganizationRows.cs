using System.Linq;
using GS.Core;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class OrganizationRows
    {
        public static void Members(RectTransform column, SectionContext context)
        {
            if (context.Country != context.Player)
            {
                return;
            }

            var all = context.Sim.Organizations;
            SectionKit.Heading(column, "Organisasi kita");
            foreach (Organization organization in all.Where(item => item.Contains(context.Player)))
            {
                Row(column, context, organization, DiplomacyMoveKind.LeaveOrganization);
            }

            if (!all.Any(item => item.Contains(context.Player)))
            {
                SectionKit.Note(column, "Belum ikut organisasi apa pun.");
            }

            SectionKit.Heading(column, "Bisa diikuti");
            if (all.All(item => item.Contains(context.Player)))
            {
                SectionKit.Note(column, "Belum ada organisasi yang bisa diikuti.");
            }

            foreach (Organization organization in all.Where(item => !item.Contains(context.Player)).Take(5))
            {
                Row(column, context, organization, DiplomacyMoveKind.JoinOrganization);
            }
        }

        public static void Founding(RectTransform column, SectionContext context)
        {
            if (context.Country != context.Player)
            {
                return;
            }

            SectionKit.Heading(column, "Dirikan");
            string partner = context.Target;
            foreach (OrganizationTypeRule type in context.Sim.OrganizationRules.Types)
            {
                var move = new DiplomacyMove(DiplomacyMoveKind.CreateOrganization, partner, type.TypeId);
                string line = $"Bersama {context.NameOf(partner)}";
                var spec = new ActionSpec("organisasi", ChartData.Name(type.TypeId), line);
                DiplomacyRows.Move(column, context, move, spec);
            }
        }

        private static void Row(
            RectTransform column,
            SectionContext context,
            Organization organization,
            DiplomacyMoveKind kind
        )
        {
            bool isLeaving = kind == DiplomacyMoveKind.LeaveOrganization;
            string title = (isLeaving ? "Keluar dari " : "Gabung ") + organization.Name;
            string line = $"{ChartData.Name(organization.TypeId)} · {organization.Members.Count} anggota";
            var move = new DiplomacyMove(kind, organization.OrganizationId, null);
            DiplomacyRows.Move(column, context, move, new ActionSpec("organisasi", title, line));
        }
    }
}
