using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityChunk
    {
        private CityScene[] _scenes;
        private HashSet<int> _seats = new HashSet<int>();
        private int _keepSign;

        public CityChunk(Metro metro, Rect window)
        {
            Metro = metro;
            Window = window;
        }

        public Metro Metro { get; }
        public Rect Window { get; }
        public CityDetail Wanted { get; set; }
        public CityDetail Shown { get; private set; }
        public bool IsBuilt { get; private set; }
        public bool IsBusy { get; private set; }
        public float BuiltAt { get; private set; }
        public float SeenAt { get; set; }
        public float Gap { get; set; }
        public int Triangles { get; private set; }
        public Dictionary<int, int> Signs { get; private set; }
        public CityMeshView View { get; } = new CityMeshView();

        public bool IsStale(CityScene[] scenes, int keepSign, float restedBefore)
        {
            if (!IsBuilt || Shown != Wanted || keepSign != _keepSign)
            {
                return true;
            }

            return BuiltAt < restedBefore && _seats.Any(seat => !ReferenceEquals(scenes[seat], _scenes[seat]));
        }

        public void Begin() => IsBusy = true;

        public void Drop() => IsBusy = false;

        public void Finish(CityWork work, Transform parent, Material material)
        {
            IsBusy = false;
            IsBuilt = true;
            BuiltAt = Time.unscaledTime;
            Shown = work.Job.Detail;
            Signs = work.Job.Signs;
            Triangles = work.Job.Mesh.Indices.Count / 3;
            _scenes = work.Scenes;
            _seats = work.Job.Seats;
            _keepSign = work.KeepSign;
            View.Show(work.Job.Mesh, parent, material);
        }

        public void Close()
        {
            View.Close();
            IsBuilt = false;
            Triangles = 0;
        }
    }
}
