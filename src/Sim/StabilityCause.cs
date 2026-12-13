using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal static class StabilityCause
    {
        public static CauseReport Build(ModelSet models, Country country)
        {
            SocietyReading society = models.Society.ReadNow(country.CountryId);
            IEnumerable<Contribution> parts = society.Parts.OrderByDescending(entry => Math.Abs(entry.Delta));
            List<CauseFactor> factors = parts.Select(ToFactor).ToList();
            return new CauseReport(country.CountryId, "stabilitas", society.Stability, factors);
        }

        private static CauseFactor ToFactor(Contribution item) =>
            new CauseFactor(PartLabel(item), item.Delta, item.Delta, PartDetail(item));

        private static string PartLabel(Contribution item)
        {
            switch (item.NeedId)
            {
                case SocietyKeys.Base:
                    return "stabilitas akhir tahun lalu";
                case SocietyKeys.Adjustment:
                    return "modifier dan identitas";
                default:
                    return "kepuasan " + item.GroupId;
            }
        }

        private static string PartDetail(Contribution item)
        {
            switch (item.NeedId)
            {
                case SocietyKeys.Base:
                    return "dasar";
                case SocietyKeys.Adjustment:
                    return "kebijakan/krisis";
                default:
                    return "kelompok";
            }
        }
    }
}
