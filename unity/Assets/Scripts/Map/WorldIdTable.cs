using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    [Serializable]
    public sealed class WorldCountryEntry
    {
        public int index;
        public string id = string.Empty;
        public string name = string.Empty;
        public float uvX = 0.5f;
        public float uvY = 0.5f;
    }

    [Serializable]
    internal sealed class WorldIdTablePayload
    {
        public WorldCountryEntry[] countries = Array.Empty<WorldCountryEntry>();
    }

    public sealed class WorldIdTable
    {
        private readonly Dictionary<int, WorldCountryEntry> _byIndex = new Dictionary<int, WorldCountryEntry>();
        private readonly Dictionary<string, WorldCountryEntry> _byId = new Dictionary<string, WorldCountryEntry>();

        private static readonly Dictionary<string, Vector2> Anchors = new Dictionary<string, Vector2>
        {
            { "idn", new Vector2(0.819f, 0.488f) },
        };

        public IReadOnlyList<WorldCountryEntry> All { get; }

        public WorldIdTable(string json)
        {
            WorldIdTablePayload payload = JsonUtility.FromJson<WorldIdTablePayload>(json);
            All = payload?.countries ?? Array.Empty<WorldCountryEntry>();
            for (int i = 0; i < All.Count; i++)
            {
                WorldCountryEntry entry = All[i];
                _byIndex[entry.index] = entry;
                _byId[entry.id] = entry;
                Anchor(entry);
            }
        }

        private static void Anchor(WorldCountryEntry entry)
        {
            if (Anchors.TryGetValue(entry.id, out Vector2 spot))
            {
                entry.uvX = spot.x;
                entry.uvY = spot.y;
            }
        }

        public bool TryByIndex(int index, out WorldCountryEntry entry) => _byIndex.TryGetValue(index, out entry);

        public bool TryById(string id, out WorldCountryEntry entry) => _byId.TryGetValue(id, out entry);
    }
}
