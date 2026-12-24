using System;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class CrisisModelBook
    {
        public CrisisModelConfig[] models = Array.Empty<CrisisModelConfig>();
    }

    [Serializable]
    internal sealed class CrisisModelConfig
    {
        public string id = string.Empty;
        public CrisisPieceConfig[] pieces = Array.Empty<CrisisPieceConfig>();
    }

    [Serializable]
    internal sealed class CrisisPieceConfig
    {
        public string shape = string.Empty;
        public string color = string.Empty;
        public Vector3 spot;
        public Vector3 size = Vector3.one;
        public Vector2 top = Vector2.one;
        public float yaw;
        public float tilt;
        public int kind;
    }
}
