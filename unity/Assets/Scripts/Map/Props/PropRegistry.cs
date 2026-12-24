using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropRegistry
    {
        public List<PropMover> Movers { get; } = new List<PropMover>();
        public List<PropMover> Traffic { get; } = new List<PropMover>();
        public List<PropRotor> Rotors { get; } = new List<PropRotor>();
        public List<PropCrane> Cranes { get; } = new List<PropCrane>();
        public List<PropEmitter> Emitters { get; } = new List<PropEmitter>();
        public List<PropHub> Ports { get; } = new List<PropHub>();
        public List<PropHub> Airports { get; } = new List<PropHub>();
        public List<Vector3> Grounds { get; } = new List<Vector3>();
        public List<Vector3> Squares { get; } = new List<Vector3>();
        public List<Vector4> Hushed { get; } = new List<Vector4>();
        public IEnumerable<Vector3> Kept => Grounds.Concat(Squares);

        public void Keep(List<Vector3> squares)
        {
            if (!Squares.SequenceEqual(squares))
            {
                Squares.Clear();
                Squares.AddRange(squares);
            }
        }

        public float Quiet(Vector3 spot, float phase)
        {
            float kept = 1f;
            foreach (Vector4 hush in Hushed)
            {
                float gap = new Vector2(spot.x - hush.x, spot.z - hush.y).magnitude / hush.z;
                bool isStopped = Mathf.Repeat(phase * 7.31f, 1f) >= hush.w;
                kept = isStopped ? Mathf.Min(kept, Mathf.Clamp01((gap - 0.85f) / 0.15f)) : kept;
            }

            return kept;
        }

        public void Clear()
        {
            Movers.Clear();
            Rotors.Clear();
            Cranes.Clear();
            Emitters.Clear();
            Ports.Clear();
            Airports.Clear();
            Grounds.Clear();
        }
    }
}
