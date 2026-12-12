#if UNITY_EDITOR
using System.IO;
using GS.Unity.Map;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.Editor
{
    public static class PlacementAuditTool
    {
        private const string ReportPath = "../out/placement_audit.txt";

        public static void Run()
        {
            var go = new GameObject("AuditMap");
            var map = go.AddComponent<WorldMap25D>();
            map.Initialize();
            string report = PlacementAudit.Run(map, new GroundingSettings(), KitConfig.Load(), null);
            File.WriteAllText(ReportPath, report);
            Debug.Log(report);
            Object.DestroyImmediate(go);
            EditorApplication.Exit(0);
        }
    }
}
#endif
