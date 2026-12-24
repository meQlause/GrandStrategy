using System;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Sim
{
    [Serializable]
    public sealed class ClockConfig
    {
        private const string ResourcePath = "UI/ui_clock";

        public SpeedStep[] speeds = { new SpeedStep() };
        public float stepsPerSecond = 4f;
        public int stepsAhead = 2;
        public int yearsAhead = 2;
        public float leadFactor = 1.5f;
        public float leadSeconds = 0.5f;
        public float slowestShare = 0.02f;
        public float longestFrameSeconds = 0.1f;
        public float windowSeconds = 1f;
        public float mapSeconds = 3f;
        public string[] pauseOn = Array.Empty<string>();

        public static ClockConfig Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<ClockConfig>(asset.text) : new ClockConfig();
        }

        public ClockRules Rules() =>
            new ClockRules
            {
                StepsPerSecond = stepsPerSecond,
                StepsAhead = stepsAhead,
                YearsAhead = yearsAhead,
                LeadFactor = leadFactor,
                LeadSeconds = leadSeconds,
                SlowestShare = slowestShare,
                PauseOn = pauseOn,
            };
    }
}
