using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisZones
    {
        private const int Slots = 8;

        private static readonly int ZonesId = Shader.PropertyToID("_CrisisZones");
        private static readonly int TonesId = Shader.PropertyToID("_CrisisTones");
        private static readonly int LookId = Shader.PropertyToID("_CrisisLook");
        private static readonly int ViewId = Shader.PropertyToID("_CrisisView");

        private readonly Vector4[] _zones = new Vector4[Slots];
        private readonly Vector4[] _tones = new Vector4[Slots];
        private readonly CrisisGroundConfig _config;
        private readonly int _limit;
        private int _count;

        public CrisisZones(CrisisGroundConfig config, int limit)
        {
            _config = config;
            _limit = Mathf.Min(limit, Slots);
        }

        public static void Clear() => Shader.SetGlobalVector(ViewId, Vector4.zero);

        public void Begin() => _count = 0;

        public void Add(Vector4 zone, Vector4 tone)
        {
            if (_count < _limit && tone.sqrMagnitude > 0f)
            {
                _zones[_count] = zone;
                _tones[_count++] = tone;
            }
        }

        public void Push(CrisisLens lens)
        {
            var look = new Vector4(_config.night, _config.blockUnits, lens.Time / _config.blockSeconds, _config.edge);
            float crack = _config.crackPoints * lens.UnitsPerPoint;
            Shader.SetGlobalVectorArray(ZonesId, _zones);
            Shader.SetGlobalVectorArray(TonesId, _tones);
            Shader.SetGlobalVector(LookId, look);
            Shader.SetGlobalVector(ViewId, new Vector4(_count, crack, lens.Distance, lens.Time));
        }
    }
}
