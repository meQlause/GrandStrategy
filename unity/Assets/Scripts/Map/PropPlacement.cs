using UnityEngine;

namespace GS.Unity.Map
{
    public readonly struct PropPlacement
    {
        public PropPlacement(bool isValid, Vector3 position, Vector3 normal, float shift)
        {
            IsValid = isValid;
            Position = position;
            Normal = normal;
            Shift = shift;
        }

        public bool IsValid { get; }
        public Vector3 Position { get; }
        public Vector3 Normal { get; }
        public float Shift { get; }
    }
}
