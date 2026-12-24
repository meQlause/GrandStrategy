using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class CrisisStageConfig
    {
        private const string ResourcePath = "Map/crisis_stage";

        public CrisisScaleConfig scale = new CrisisScaleConfig();
        public CrisisBudgetConfig budget = new CrisisBudgetConfig();
        public CrisisPaceConfig pace = new CrisisPaceConfig();
        public CrisisGroundConfig ground = new CrisisGroundConfig();
        public CrisisSceneConfig[] scenes = Array.Empty<CrisisSceneConfig>();

        private readonly Dictionary<string, CrisisSceneConfig> _byId = new Dictionary<string, CrisisSceneConfig>();

        public static CrisisStageConfig Load()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            CrisisStageConfig config =
                asset != null ? JsonUtility.FromJson<CrisisStageConfig>(asset.text) : new CrisisStageConfig();
            foreach (CrisisSceneConfig scene in config.scenes)
            {
                config._byId[scene.id] = scene;
            }

            return config;
        }

        public bool TryScene(string eventId, string label, out CrisisSceneConfig scene)
        {
            return _byId.TryGetValue(eventId + "/" + label, out scene) || _byId.TryGetValue(eventId, out scene);
        }
    }
}
