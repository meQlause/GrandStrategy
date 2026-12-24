using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Actors;
using GS.Sim;

namespace GS.Console
{
    internal static class WarKronik
    {
        public static IEnumerable<string> Lines(YearSnapshotEventArgs snapshot)
        {
            string year = snapshot.Year.ToString(CultureInfo.InvariantCulture);
            return snapshot.WarEvents.Select(item => year + " perang: " + Describe(item));
        }

        private static string Describe(WarEvent item) =>
            item.Kind >= WarEventKind.OccupationStarted ? OccupationText(item) : Text(item);

        private static string OccupationText(WarEvent item)
        {
            string verb = item.Kind == WarEventKind.OccupationStarted ? " menduduki " : " mengakhiri pendudukan ";
            return item.CountryId + verb + item.OtherId;
        }

        private static string Text(WarEvent item)
        {
            if (item.Kind >= WarEventKind.NuclearThreat)
            {
                return NuclearText(item);
            }

            if (item.Kind >= WarEventKind.AidSent)
            {
                return SupportText(item);
            }

            switch (item.Kind)
            {
                case WarEventKind.Declared:
                    return item.CountryId + " menyatakan perang ke " + item.OtherId + "; motif: " + Motives(item);
                case WarEventKind.Captured:
                    string starved = item.IsStarved ? " (front lawan kehabisan suplai)" : string.Empty;
                    return item.CountryId + " merebut " + item.ProvinceId + " dari " + item.OtherId + starved;
                case WarEventKind.FrontStarved:
                    return $"front {item.CountryId} runtuh karena amunisi/bahan bakar menipis lawan {item.OtherId}";
                case WarEventKind.Offered:
                    return item.CountryId + " menawarkan damai ke " + item.OtherId + " (" + item.Terms + ")";
                case WarEventKind.Conquest:
                    string provinces = string.Join(",", item.Provinces);
                    return item.CountryId + " menaklukkan " + item.OtherId + "; wilayah: " + provinces;
                default:
                    return Peace(item);
            }
        }

        private static string SupportText(WarEvent item)
        {
            switch (item.Kind)
            {
                case WarEventKind.AidSent:
                    return item.CountryId + " mengirim bantuan rekonstruksi ke " + item.OtherId;
                case WarEventKind.ProxySent:
                    return item.CountryId + " mengirim pasokan proksi ke " + item.OtherId;
                default:
                    return "perang saudara pecah di " + item.CountryId + " melawan faksi " + item.OtherId;
            }
        }

        private static string NuclearText(WarEvent item)
        {
            switch (item.Kind)
            {
                case WarEventKind.NuclearThreat:
                    return item.CountryId + " mengancam serangan nuklir ke " + item.OtherId;
                case WarEventKind.NuclearTactical:
                    return StrikeText(item, "taktis");
                case WarEventKind.NuclearStrategic:
                    return StrikeText(item, "strategis");
                default:
                    return item.CountryId
                        + " membalas nuklir (second strike) ke "
                        + item.ProvinceId
                        + " ("
                        + item.OtherId
                        + ")";
            }
        }

        private static string StrikeText(WarEvent item, string level)
        {
            return item.CountryId
                + " melancarkan serangan nuklir "
                + level
                + " ke "
                + item.ProvinceId
                + " ("
                + item.OtherId
                + ")";
        }

        private static string Peace(WarEvent item)
        {
            string moved =
                item.Provinces.Count == 0 ? "tanpa perubahan wilayah" : "pindah: " + string.Join(",", item.Provinces);
            string score = item.Score.ToString("+0.00;-0.00", CultureInfo.InvariantCulture);
            return "damai "
                + item.CountryId
                + "-"
                + item.OtherId
                + " syarat "
                + item.Terms
                + ", "
                + moved
                + ", skor "
                + score;
        }

        private static string Motives(WarEvent item)
        {
            if (item.Motives.Count == 0)
            {
                return "tidak tercatat";
            }

            return string.Join(", ", item.Motives.Select(Motive));
        }

        private static string Motive(ScoreTerm term)
        {
            return term.Name + " " + term.Value.ToString("+0.00", CultureInfo.InvariantCulture);
        }
    }
}
