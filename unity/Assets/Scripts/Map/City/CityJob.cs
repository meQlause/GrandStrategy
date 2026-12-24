using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal enum CityDetail
    {
        Skyline,
        Lite,
        Full,
    }

    internal sealed class CityJob
    {
        private readonly CityScene[] _scenes;
        private readonly IReadOnlyList<Vector3> _keeps;
        private readonly Dictionary<string, CityPalette> _palettes;

        public CityJob(CityScene[] scenes, IReadOnlyList<Vector3> keeps, Dictionary<string, CityPalette> palettes)
        {
            _scenes = scenes;
            _keeps = keeps;
            _palettes = palettes;
        }

        public Rect Window { get; set; }
        public CityDetail Detail { get; set; }
        public float Stamp { get; set; }
        public Dictionary<int, int> Before { get; set; }
        public Dictionary<int, int> Signs { get; } = new Dictionary<int, int>();
        public HashSet<int> Seats { get; } = new HashSet<int>();
        public CityMesh Mesh { get; } = new CityMesh();

        public bool IsLite => Detail != CityDetail.Full;

        public bool TryScene(int seat, out CityScene scene)
        {
            scene = seat > 0 && seat < _scenes.Length ? _scenes[seat] : null;
            if (scene != null)
            {
                Seats.Add(seat);
            }

            return scene != null;
        }

        public CityPalette PaletteOf(CityScene scene)
        {
            return _palettes.TryGetValue(scene.Style, out CityPalette palette) ? palette : _palettes[string.Empty];
        }

        public bool IsKept(Vector2 spot, float pad)
        {
            foreach (Vector3 keep in _keeps)
            {
                float reach = keep.z + pad;
                if ((new Vector2(keep.x, keep.y) - spot).sqrMagnitude < reach * reach)
                {
                    return true;
                }
            }

            return false;
        }

        public void Mark(int key, int sign)
        {
            Signs[key] = sign;
            bool isNew = Before != null && (!Before.TryGetValue(key, out int old) || old != sign);
            Mesh.Stamp = isNew ? Stamp : 0f;
        }
    }
}
