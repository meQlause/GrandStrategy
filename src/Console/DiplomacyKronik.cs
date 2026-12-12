using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class DiplomacyKronik
    {
        public static IEnumerable<string> Lines(IEnumerable<DiplomacyRecord> records)
        {
            foreach (DiplomacyRecord record in records)
            {
                yield return record.Year.ToString(CultureInfo.InvariantCulture) + " diplomasi: " + Text(record);
            }
        }

        private static string Text(DiplomacyRecord record)
        {
            return Bilateral(record) ?? Organization(record) ?? Other(record);
        }

        private static string? Bilateral(DiplomacyRecord record)
        {
            switch (record.Kind)
            {
                case "tawaran":
                    return record.ActorId + " menawarkan " + Pact(record.Detail) + " kepada " + record.TargetId;
                case "tolak_tawaran":
                    return record.ActorId + " menolak tawaran " + Pact(record.Detail) + " dari " + record.TargetId;
                case "aliansi":
                    return record.ActorId + " dan " + record.TargetId + " bersekutu";
                case "pakta_dagang":
                    return record.ActorId + " dan " + record.TargetId + " menandatangani pakta dagang";
                case "putus_aliansi":
                    return record.ActorId + " mengakhiri aliansi dengan " + record.TargetId;
                case "putus_pakta_dagang":
                    return record.ActorId + " mengakhiri pakta dagang dengan " + record.TargetId;
                default:
                    return null;
            }
        }

        private static string? Organization(DiplomacyRecord record)
        {
            switch (record.Kind)
            {
                case "organisasi_dibentuk":
                    return record.ActorId + " membentuk organisasi " + record.Detail + " bersama " + record.TargetId;
                case "organisasi_gabung":
                    return record.ActorId + " bergabung dengan organisasi " + record.Detail;
                case "organisasi_keluar":
                    return record.ActorId + " keluar dari organisasi " + record.Detail;
                case "organisasi_bubar":
                    string organization = record.Detail.Length > 0 ? record.Detail : record.TargetId;
                    return "organisasi "
                        + organization
                        + (organization.Length == 0 ? string.Empty : " ")
                        + "dibubarkan";
                default:
                    return null;
            }
        }

        private static string Other(DiplomacyRecord record)
        {
            switch (record.Kind)
            {
                case "spionase":
                    return Espionage(record);
                case "pengkhianatan":
                    return record.ActorId + " mengkhianati perjanjian dengan " + record.TargetId;
                case "balancing":
                    return record.ActorId + " menyeimbangkan pengaruh " + record.TargetId;
                default:
                    return record.ActorId + " " + record.Kind + " " + record.TargetId + Detail(record.Detail);
            }
        }

        private static string Espionage(DiplomacyRecord record)
        {
            string detail = record.Detail.Replace(':', ' ').Replace('_', ' ');
            return record.ActorId + " menjalankan spionase terhadap " + record.TargetId + " (" + detail + ")";
        }

        private static string Pact(string detail)
        {
            return detail == "Alliance" ? "aliansi" : "pakta dagang";
        }

        private static string Detail(string detail)
        {
            return detail.Length == 0 ? string.Empty : " (" + detail + ")";
        }
    }
}
