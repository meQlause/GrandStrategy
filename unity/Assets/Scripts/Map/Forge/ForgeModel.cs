using System;
using System.Collections.Generic;
using GS.Shapes;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeModel
    {
        private readonly PropMesh[] _lods = new PropMesh[UnitModel.LodCount];
        private readonly bool[] _asked = new bool[UnitModel.LodCount];
        private readonly ForgeShop _shop;
        private readonly Action _settled;
        private IReadOnlyList<Vector3> _peaks = Array.Empty<Vector3>();
        private bool _isAwaited;

        public ForgeModel(ForgeOrder order, ForgePaint paint, ForgeShop shop, Action settled)
        {
            Order = order;
            Paint = paint;
            _shop = shop;
            _settled = settled;
        }

        public ForgeOrder Order { get; }
        public ForgePaint Paint { get; }
        public bool IsFailed { get; private set; }
        public float LastUsed { get; private set; }

        public PropMesh Lod(int wanted)
        {
            LastUsed = Time.unscaledTime;
            Ask(wanted);
            for (int step = 0; step < _lods.Length; step++)
            {
                PropMesh near = Held(wanted + step) ?? Held(wanted - step);
                if (near != null)
                {
                    return near;
                }
            }

            return null;
        }

        public bool TrySettled(out PropMesh mesh, out IReadOnlyList<Vector3> peaks)
        {
            mesh = Lod(0);
            peaks = _peaks;
            _isAwaited |= mesh == null;
            return mesh != null;
        }

        public void Accept(int lod, PropMesh mesh, IReadOnlyList<Vector3> peaks)
        {
            _lods[lod] = mesh;
            if (_peaks.Count == 0)
            {
                _peaks = peaks;
            }

            if (_isAwaited)
            {
                _isAwaited = false;
                _settled();
            }
        }

        public void Fail() => IsFailed = true;

        public void Release()
        {
            for (int lod = 0; lod < _lods.Length; lod++)
            {
                if (_lods[lod] != null)
                {
                    UnityEngine.Object.Destroy(_lods[lod].Mesh);
                    _lods[lod] = null;
                    _asked[lod] = false;
                }
            }
        }

        private PropMesh Held(int lod) => lod >= 0 && lod < _lods.Length ? _lods[lod] : null;

        private void Ask(int lod)
        {
            if (!_asked[lod] && !IsFailed)
            {
                _asked[lod] = true;
                _shop.Add(new ForgeMeshJob(this, lod));
            }
        }
    }
}
