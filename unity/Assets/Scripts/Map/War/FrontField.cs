using System;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FrontField
    {
        private const int Steps = 32;

        private readonly float[] _levels = new float[Steps + 1];

        public FrontField(string goalId, FrontWindow window, float[] depths, Vector2 entry)
        {
            GoalId = goalId;
            Window = window;
            Entry = entry;
            var sorted = (float[])depths.Clone();
            Array.Sort(sorted);
            for (int step = 0; step <= Steps; step++)
            {
                _levels[step] = sorted[(sorted.Length - 1) * step / Steps];
            }
        }

        public string GoalId { get; }
        public FrontWindow Window { get; }
        public Vector2 Entry { get; }
        public bool IsLanding { get; set; }

        public float LevelAt(float progress)
        {
            float place = Mathf.Clamp01(progress) * Steps;
            int step = Mathf.Min((int)place, Steps - 1);
            return Mathf.Lerp(_levels[step], _levels[step + 1], place - step);
        }
    }
}
