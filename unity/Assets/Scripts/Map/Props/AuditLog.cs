using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class AuditLog
    {
        public List<Vector3> Land { get; } = new List<Vector3>();
        public List<string> LandNames { get; } = new List<string>();
        public List<Vector3> Sea { get; } = new List<Vector3>();
        public List<string> SeaNames { get; } = new List<string>();
        public List<Vector3> Quays { get; } = new List<Vector3>();
        public List<Vector3> Marked { get; } = new List<Vector3>();
        public List<string> MarkedNames { get; } = new List<string>();

        public void Record(Vector3 point, bool isSeaProp, string name)
        {
            (isSeaProp ? Sea : Land).Add(point);
            (isSeaProp ? SeaNames : LandNames).Add(name);
            Mark(point, name);
        }

        public void Mark(Vector3 point, string name)
        {
            Marked.Add(point);
            MarkedNames.Add(name);
        }
    }
}
