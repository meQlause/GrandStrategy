using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal struct CrisisSlot
    {
        public Vector2 Spot;
        public Vector2 Heading;
        public float Half;
    }

    internal sealed class CrisisSlots
    {
        private const float LaneShare = 0.42f;
        private const float CurbShare = 1.4f;

        private readonly CrisisPartConfig _config;
        private readonly CrisisScene _scene;

        public CrisisSlots(CrisisPartConfig config, CrisisScene scene)
        {
            _config = config;
            _scene = scene;
        }

        public float Unit { get; set; }
        public float Span { get; set; }
        public bool IsBuilt => _config.layout == "houses";

        public bool TryFind(int index, int count, out CrisisSlot slot)
        {
            slot = default;
            switch (_config.layout)
            {
                case "street":
                    return Street(index, ref slot);
                case "cordon":
                    return Cordon(index, ref slot);
                case "queue":
                    return Queue(index, ref slot);
                case "houses":
                    return House(index, ref slot);
                default:
                    Free(index, count, ref slot);
                    return true;
            }
        }

        private bool Street(int index, ref CrisisSlot slot)
        {
            List<Vector2> stands = _scene.Town.Stands;
            slot.Spot = index < stands.Count ? stands[index] : Vector2.zero;
            slot.Heading = _scene.Town.Heart - slot.Spot;
            return index < stands.Count;
        }

        private bool Cordon(int index, ref CrisisSlot slot)
        {
            int across = Mathf.Max(1, _config.across);
            List<TownPost> ring = _scene.Town.Ring(_config.radius * Unit);
            if (index / across >= ring.Count)
            {
                return false;
            }

            TownPost post = ring[index / across];
            float lane = (index % across - (across - 1) * 0.5f) * LaneShare * Unit * _config.size;
            slot.Heading = -post.Heading;
            slot.Spot = post.Spot + CityLine.Side(post.Heading) * lane + post.Heading * (_config.offset * Unit);
            return true;
        }

        private bool Queue(int index, ref CrisisSlot slot)
        {
            List<TownPost> queue = _scene.Town.Queue;
            if (index >= queue.Count)
            {
                return false;
            }

            TownPost post = queue[index];
            slot.Heading = post.Heading;
            slot.Spot = post.Spot + CityLine.Side(post.Heading) * (post.Half * CurbShare);
            return true;
        }

        private bool House(int index, ref CrisisSlot slot)
        {
            List<CityHouse> block = _scene.Town.Block(_config.inner * Unit, _config.radius * Unit);
            if (index >= block.Count)
            {
                return false;
            }

            slot.Spot = block[index].Spot;
            slot.Heading = block[index].Axis;
            slot.Half = block[index].Half;
            return true;
        }

        private void Free(int index, int count, ref CrisisSlot slot)
        {
            bool isCamp = _config.site == "camp";
            Vector2 axis = isCamp ? _scene.Town.CampAxis : Vector2.right;
            Vector2 middle = isCamp ? _scene.Town.Camp : _scene.Spot;
            middle += CityLine.Turn(_config.angle * Mathf.Deg2Rad) * (_config.offset * Unit);
            Vector2 local = CrisisLayouts.Slot(_config, index, count, _scene.Seed) * Span;
            slot.Spot = middle + axis * local.x + CityLine.Side(axis) * local.y;
            slot.Heading = _config.layout == "rows" ? axis : middle - slot.Spot;
        }
    }
}
