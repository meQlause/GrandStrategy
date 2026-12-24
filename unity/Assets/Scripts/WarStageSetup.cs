using GS.Unity.Map;
using GS.Unity.Sim;
using GS.Unity.UI;
using UnityEngine;

namespace GS.Unity
{
    internal static class WarStageSetup
    {
        public static void Attach(GameObject host, WorldMap25D map, MapCamera25D camera, GameSession session)
        {
            WarStage stage = host.AddComponent<WarStage>();
            stage.Initialize(map, camera, session, host.GetComponent<LivingWorld3D>());
            if (!stage.IsReady)
            {
                return;
            }

            host.GetComponent<LiveMapMarkers>().HideWarBeacons();
            EraThemeAndAudio theme = host.GetComponent<EraThemeAndAudio>();
            stage.IsSoundOn = () => theme == null || theme.SoundEnabled;
            host.AddComponent<WarToast>().Initialize(stage, session, map.Table);
        }
    }
}
