using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarUniforms
    {
        private const int WaveCount = 4;

        private static readonly int FrontsId = Shader.PropertyToID("_WarFronts");
        private static readonly int WavesId = Shader.PropertyToID("_WarWaves");
        private static readonly int LookId = Shader.PropertyToID("_WarLook");
        private static readonly int GlowId = Shader.PropertyToID("_WarGlow");

        private readonly Vector4[] _fronts = new Vector4[WarPaint.SlotCount];
        private readonly Vector4[] _waves = new Vector4[WaveCount];
        private readonly float[] _reach = new float[WaveCount];
        private readonly float[] _age = new float[WaveCount];
        private readonly WarGroundConfig _config;
        private int _next;

        public WarUniforms(WarGroundConfig config)
        {
            _config = config;
        }

        public static void Clear() => Shader.SetGlobalVector(GlowId, Vector4.zero);

        public void Sweep(Vector2 spot, float reach)
        {
            _waves[_next] = new Vector4(spot.x, spot.y, 0f, 1f);
            _reach[_next] = reach;
            _age[_next] = 0f;
            _next = (_next + 1) % WaveCount;
        }

        public void Push(IReadOnlyList<FrontActor> actors, WarView view, bool isActive)
        {
            for (int slot = 1; slot < _fronts.Length; slot++)
            {
                _fronts[slot] = slot <= actors.Count ? Read(actors[slot - 1]) : Vector4.zero;
            }

            StepWaves(view.Delta);
            float spacing = _config.hatchPoints * view.UnitsPerPoint;
            var look = new Vector4(spacing, view.Time * _config.hatchSpeed, _config.occupiedFill, _config.settledFill);
            Shader.SetGlobalVectorArray(FrontsId, _fronts);
            Shader.SetGlobalVectorArray(WavesId, _waves);
            Shader.SetGlobalVector(LookId, look);
            Shader.SetGlobalVector(
                GlowId,
                new Vector4(_config.glow, view.Time, view.UnitsPerPoint, isActive ? 1f : 0f)
            );
        }

        private Vector4 Read(FrontActor actor)
        {
            FrontScene scene = actor.Scene;
            bool hasField = scene.Track.Field != null;
            float level = hasField ? scene.Track.Level : 0.5f;
            return new Vector4(level, scene.Heat, hasField ? scene.Fade : 0f, _config.scorch);
        }

        private void StepWaves(float delta)
        {
            for (int index = 0; index < WaveCount; index++)
            {
                _age[index] += delta;
                float share = Mathf.Clamp01(_age[index] / _config.sweepSeconds);
                _waves[index].z = Mathf.Lerp(0f, _reach[index], share);
                _waves[index].w = _reach[index] > 0f ? (1f - share) * Mathf.Min(1f, share * 12f) : 0f;
            }
        }
    }
}
