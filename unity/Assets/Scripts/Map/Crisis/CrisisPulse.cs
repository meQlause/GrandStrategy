using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisPulse
    {
        private const float Life = 1.6f;

        private readonly CrisisTools _tools;

        public CrisisPulse(CrisisTools tools)
        {
            _tools = tools;
        }

        public void Step(IReadOnlyList<CrisisEntry> entries, CrisisLens lens)
        {
            CrisisScaleConfig scale = _tools.Config.scale;
            if (lens.Distance < scale.pulseFrom)
            {
                return;
            }

            int left = _tools.Config.budget.pulses;
            float size = scale.pulsePoints * lens.UnitsPerPoint;
            for (int index = 0; index < entries.Count && left > 0; index++)
            {
                CrisisEntry entry = entries[index];
                if (entry.Scene == null || entry.IsOver || !entry.IsOwn)
                {
                    continue;
                }

                left--;
                Beat(entry.Scene, size, lens.Delta);
            }
        }

        private void Beat(CrisisScene scene, float size, float delta)
        {
            scene.PulseTimer -= delta;
            if (scene.PulseTimer <= 0f)
            {
                scene.PulseTimer = _tools.Config.pace.pulseSeconds;
                Vector4 color = scene.Tint;
                color.w = 0.7f;
                Vector3 spot = _tools.Places.Ground(scene.Spot, size * 0.1f);
                float wide = size * Mathf.Lerp(0.6f, 1f, scene.Case.Severity);
                _tools.Effects.Emit(FxKind.Ring, spot, color, new Vector3(Life, wide * 0.15f, wide));
            }
        }
    }
}
