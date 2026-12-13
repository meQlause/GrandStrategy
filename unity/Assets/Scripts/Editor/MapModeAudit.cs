#if UNITY_EDITOR
using System.IO;
using System.Text;
using GS.Unity.Map;
using GS.Unity.Sim;
using GS.Unity.UI;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public static class MapModeAudit
    {
        private const string ReportPath = "../out/map_mode_audit.txt";
        private const string Scenario = "data_world2000";
        private static readonly string[] Ids = { "sgp", "brn", "mys", "tha", "phl", "idn", "vnm", "khm", "lao", "mmr" };

        public static void Run()
        {
            var session = new GameSession();
            session.StartNew(Scenario, 1, "idn");
            MapModeCatalog catalog = MapModeCatalog.Load();
            var colors = new MapModeColors(session, catalog);
            var report = new StringBuilder();
            AppendMode(report, colors, session, MapOverlayMode.Ekonomi);
            AppendMode(report, colors, session, MapOverlayMode.Stabilitas);
            session.AdvanceWeeks(60);
            report.AppendLine("after 60 weeks");
            AppendMode(report, colors, session, MapOverlayMode.Ekonomi);
            AppendMode(report, colors, session, MapOverlayMode.Stabilitas);
            File.WriteAllText(ReportPath, report.ToString());
            Debug.Log(report);
            EditorApplication.Exit(0);
        }

        private static void AppendMode(
            StringBuilder report,
            MapModeColors colors,
            GameSession session,
            MapOverlayMode mode
        )
        {
            colors.Prepare(mode, AllIds(session));
            report.AppendLine(mode.ToString());
            foreach (string id in Ids)
            {
                report.AppendLine(
                    $"{id}\t{colors.Value(mode, id):F6}\tclass {colors.ClassOf(mode, id)}\t{colors.For(mode, id)}"
                );
            }
        }

        private static string[] AllIds(GameSession session)
        {
            var ids = new System.Collections.Generic.List<string>();
            foreach (var country in session.Sim.Countries)
            {
                ids.Add(country.CountryId);
            }

            return ids.ToArray();
        }
    }
}
#endif
