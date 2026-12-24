using System.Runtime.InteropServices;
using UnityEngine;

namespace GS.Unity.Map
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct CityVertex
    {
        public Vector3 Position;
        public Color32 Normal;
        public Color32 Color;
        public Vector2 Wall;
        public Vector2 Growth;
    }

    internal enum CitySkin
    {
        Plain,
        Windows,
        Glass,
        Glow,
        Farm,
    }
}
