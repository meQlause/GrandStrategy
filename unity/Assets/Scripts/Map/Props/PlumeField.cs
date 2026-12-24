using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PlumeField
    {
        private const int AlphaSteps = 8;
        private const float FadeInAge = 0.12f;

        private readonly Dictionary<(string, int), PropMesh> _puffs = new Dictionary<(string, int), PropMesh>();
        private readonly PropMaterials _materials;
        private readonly PropBatch _batch;
        private Quaternion _facing;
        private float _plumeScale;

        public PlumeField(PropMaterials materials, PropBatch batch)
        {
            _materials = materials;
            _batch = batch;
        }

        public void Animate(PropRegistry registry, float time, float plumeScale)
        {
            Camera view = Camera.main;
            _facing = view != null ? view.transform.rotation : Quaternion.identity;
            _plumeScale = plumeScale;
            foreach (PropEmitter emitter in registry.Emitters)
            {
                if (!_batch.IsSeen(emitter.Position) || registry.Quiet(emitter.Position, emitter.Seed * 0.173f) <= 0f)
                {
                    continue;
                }

                MapPlumeStyle style = emitter.Style;
                for (int index = 0; index < style.puffs; index++)
                {
                    float age = Mathf.Repeat(
                        time / style.life + index / (float)style.puffs + emitter.Seed * 0.173f,
                        1f
                    );
                    int step = Mathf.CeilToInt(Opacity(age) * AlphaSteps);
                    if (step > 0)
                    {
                        _batch.Add(PuffFor(style, step), _materials.Plume, PuffMatrix(emitter, index, age));
                    }
                }
            }
        }

        private static float Opacity(float age)
        {
            float fadeIn = Mathf.Clamp01(age / FadeInAge);
            return fadeIn * (1f - age) * (1f - age);
        }

        private PropMesh PuffFor(MapPlumeStyle style, int step)
        {
            var key = (style.id, step);
            if (!_puffs.TryGetValue(key, out PropMesh puff))
            {
                float alpha = style.opacity * step / AlphaSteps;
                puff = PuffMesh.Create(new Color(style.red, style.green, style.blue, alpha));
                _puffs[key] = puff;
            }

            return puff;
        }

        private Matrix4x4 PuffMatrix(PropEmitter emitter, int index, float age)
        {
            MapPlumeStyle style = emitter.Style;
            float size = style.size * emitter.Scale * _plumeScale * (1f + style.grow * age);
            float wobble = PropHash.Unit(emitter.Seed, index, 71) * Mathf.PI * 2f;
            Vector3 drift =
                new Vector3(Mathf.Cos(wobble), 0f, Mathf.Sin(wobble)) * (style.spread * age * emitter.Scale);
            Vector3 position = emitter.Position + drift + Vector3.up * (style.rise * age * emitter.Scale * _plumeScale);
            return Matrix4x4.TRS(position, _facing, Vector3.one * size);
        }
    }
}
