using UnityEngine;

namespace GS.Unity.Map
{
    internal struct PropMover
    {
        public PropMesh Mesh;
        public Vector3 From;
        public Vector3 End;
        public Vector3[] Path;
        public float Speed;
        public float Phase;
        public float Scale;
        public float Lateral;
        public float Altitude;
        public float Base;
        public bool IsFree;
        public UnitLook Look;
    }

    internal struct PropRotor
    {
        public PropMesh Mesh;
        public Vector3 Hub;
        public float Yaw;
        public float Scale;
        public float Phase;
    }

    internal struct PropCrane
    {
        public PropMesh Mesh;
        public Vector3 Origin;
        public float Yaw;
        public float Span;
        public float Speed;
        public float Phase;
        public float Scale;
    }

    internal struct PropEmitter
    {
        public Vector3 Position;
        public MapPlumeStyle Style;
        public float Scale;
        public int Seed;
    }

    internal struct PropHub
    {
        public Vector3 Position;
        public Vector3 Direction;
        public Vector3 Front;
        public float Scale;
        public float Footprint;
        public int Seed;
        public string CountryId;
    }
}
