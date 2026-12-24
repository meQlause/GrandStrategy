using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class FxRecipes
    {
        private static readonly Vector4 Ember = new Vector4(1f, 0.72f, 0.36f, 0.8f);
        private static readonly Vector4 Spark = new Vector4(1f, 0.7f, 0.3f, 1.4f);
        private static readonly Vector4 Soot = new Vector4(0.34f, 0.32f, 0.3f, 0.42f);
        private static readonly Vector4 Earth = new Vector4(0.55f, 0.47f, 0.34f, 0.5f);
        private static readonly Vector4 Spray = new Vector4(0.92f, 0.97f, 1f, 0.75f);

        private readonly FxPool _pool;
        private readonly float _density;

        public FxRecipes(FxPool pool, float density)
        {
            _pool = pool;
            _density = density;
        }

        public void Emit(FxKind kind, Vector3 position, Vector4 color, Vector3 lifeAndSize)
        {
            _pool.Add(
                new FxParticle
                {
                    Kind = kind,
                    Position = position,
                    Color = color,
                    Life = lifeAndSize.x,
                    SizeFrom = lifeAndSize.y,
                    SizeTo = lifeAndSize.z,
                }
            );
        }

        public void Drift(FxKind kind, Vector3 position, Vector3 velocity, (Vector4 Color, Vector3 Span) form)
        {
            _pool.Add(
                new FxParticle
                {
                    Kind = kind,
                    Position = position,
                    Velocity = velocity,
                    Color = form.Color,
                    Life = form.Span.x,
                    SizeFrom = form.Span.y,
                    SizeTo = form.Span.z,
                }
            );
        }

        public void Explosion(Vector3 spot, float size)
        {
            Emit(FxKind.Flash, spot + Vector3.up * (size * 0.5f), Ember, new Vector3(0.13f, size * 1.5f, size * 2.1f));
            Emit(FxKind.Ring, spot + Vector3.up * 0.01f, Ember, new Vector3(0.45f, size * 0.3f, size * 2.1f));
            for (int index = 0; index < Scaled(5); index++)
            {
                Puff(FxKind.Fire, spot, size, new Vector4(1f, 1f, 1f, 1f));
            }

            for (int index = 0; index < Scaled(4); index++)
            {
                Puff(FxKind.Smoke, spot, size, Soot);
            }

            for (int index = 0; index < Scaled(7); index++)
            {
                Shard(spot, size);
            }

            for (int index = 0; index < Scaled(4); index++)
            {
                Vector3 outward = Around() * (size * 1.5f) + Vector3.up * (size * 0.25f);
                var form = (Earth, new Vector3(0.9f, size * 0.3f, size * 0.9f));
                Drift(FxKind.Dust, spot + Vector3.up * (size * 0.1f), outward, form);
            }
        }

        public void Splash(Vector3 spot, float size)
        {
            Emit(FxKind.Ring, spot + Vector3.up * 0.01f, Spray, new Vector3(0.8f, size * 0.2f, size * 1.5f));
            for (int index = 0; index < Scaled(5); index++)
            {
                _pool.Add(
                    new FxParticle
                    {
                        Kind = FxKind.Smoke,
                        Position = spot + Around() * (size * 0.15f),
                        Velocity = Vector3.up * (size * Random.Range(1.8f, 3.4f)),
                        Color = Spray,
                        Life = 0.8f,
                        SizeFrom = size * 0.18f,
                        SizeTo = size * 0.5f,
                        Gravity = size * 3.4f,
                        Drag = 0.4f,
                    }
                );
            }
        }

        public void Muzzle(Vector3 spot, Vector3 heading, float size)
        {
            var flash = new Vector4(1f, 0.82f, 0.45f, 1.3f);
            Emit(FxKind.Flash, spot + heading * (size * 0.2f), flash, new Vector3(0.09f, size * 0.75f, size * 0.95f));
            var smoke = (new Vector4(0.72f, 0.69f, 0.63f, 0.5f), new Vector3(0.8f, size * 0.12f, size * 0.5f));
            Drift(FxKind.Smoke, spot + heading * (size * 0.3f), heading * (size * 0.5f), smoke);
        }

        public void Tracer(Vector3 from, Vector3 until, float seconds, float size)
        {
            var form = (new Vector4(1f, 0.72f, 0.3f, 1.6f), new Vector3(seconds, size, size));
            Drift(FxKind.Streak, from, (until - from) / seconds, form);
        }

        private void Puff(FxKind kind, Vector3 spot, float size, Vector4 color)
        {
            bool isFire = kind == FxKind.Fire;
            Vector3 offset = Random.insideUnitSphere * (size * 0.3f);
            offset.y = size * Random.Range(0.25f, 0.65f);
            Vector3 velocity = Around() * (size * (isFire ? 0.8f : 0.2f));
            velocity.y = size * Random.Range(isFire ? 0.7f : 0.45f, isFire ? 1.7f : 0.85f);
            _pool.Add(
                new FxParticle
                {
                    Kind = kind,
                    Position = spot + offset,
                    Velocity = velocity,
                    Color = color,
                    Life = isFire ? Random.Range(0.55f, 0.9f) : Random.Range(1.8f, 3.1f),
                    SizeFrom = size * (isFire ? 0.35f : 0.5f),
                    SizeTo = size * (isFire ? Random.Range(0.8f, 1.2f) : Random.Range(1.3f, 1.9f)),
                    Drag = isFire ? 2f : 0.5f,
                }
            );
        }

        private void Shard(Vector3 spot, float size)
        {
            _pool.Add(
                new FxParticle
                {
                    Kind = FxKind.Streak,
                    Position = spot + Vector3.up * (size * 0.2f),
                    Velocity = Around() * (size * Random.Range(3f, 7f)) + Vector3.up * (size * Random.Range(4f, 8f)),
                    Color = Spark,
                    Life = Random.Range(0.4f, 0.7f),
                    SizeFrom = size * 0.035f,
                    SizeTo = size * 0.02f,
                    Gravity = size * 16f,
                    Drag = 0.5f,
                }
            );
        }

        private int Scaled(int count) => Mathf.Max(1, Mathf.RoundToInt(count * _density));

        private static Vector3 Around()
        {
            float angle = Random.value * Mathf.PI * 2f;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }
    }
}
