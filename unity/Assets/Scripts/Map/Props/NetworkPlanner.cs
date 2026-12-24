using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class NetworkPlanner
    {
        private readonly PlanContext _context;
        private readonly LinkGraph _graph;
        private readonly List<CityLink> _order = new List<CityLink>();
        private int _segments;

        public NetworkPlanner(PlanContext context, LinkGraph graph)
        {
            _context = context;
            _graph = graph;
        }

        public int Segments => _segments;

        public void Plan()
        {
            _segments = 0;
            _order.Clear();
            foreach (CityLink link in _graph.Links)
            {
                if (link.Clip(_context.Window, out _))
                {
                    _order.Add(link);
                }
            }

            _order.Sort(Compare);
            foreach (CityLink link in _order)
            {
                if (_segments >= _context.Profile.maxSegments)
                {
                    return;
                }

                PlanLink(link);
            }
        }

        private int Compare(CityLink left, CityLink right)
        {
            bool isLeftRing = !left.Clip(_context.Visible, out _);
            bool isRightRing = !right.Clip(_context.Visible, out _);
            if (isLeftRing != isRightRing)
            {
                return isLeftRing ? 1 : -1;
            }

            return left.Rank != right.Rank ? left.Rank.CompareTo(right.Rank) : left.Roll.CompareTo(right.Roll);
        }

        private void PlanLink(CityLink link)
        {
            CountrySnapshot snap = _context.State.Read(link.CountryId);
            if (!_context.State.IsKnown(snap))
            {
                return;
            }

            if (!link.IsAnalyzed)
            {
                LinkAnalyzer.Analyze(link, _context.Terrain, _context.Config.anim, _context.Config.anim.endGrace);
            }

            if (!link.IsValid)
            {
                return;
            }

            foreach (MapNetwork network in _context.Config.networks)
            {
                if (IsLaid(network, link, snap))
                {
                    Lay(link, network, snap);
                }
            }
        }

        private bool IsLaid(MapNetwork network, CityLink link, CountrySnapshot snap)
        {
            MapState state = _context.State;
            bool isReplaced = _context.CityReach > 0f && _context.Replaced.Contains(network.id);
            return !isReplaced
                && state.Passes(snap, network.requires)
                && link.Rank < state.Count(snap, network.links);
        }

        private void Lay(CityLink link, MapNetwork network, CountrySnapshot snap)
        {
            link.Clip(_context.Window, out Vector2 window);
            float step = network.segmentLength * _context.Scale;
            int first = Mathf.Max(0, Mathf.FloorToInt(window.x / step));
            int last = Mathf.Min(Mathf.CeilToInt(link.Length / step) - 1, Mathf.CeilToInt(window.y / step));
            for (int index = first; index <= last && _segments < _context.Profile.maxSegments; index++)
            {
                LaySegment(link, network, index, step);
            }

            LayVehicles(link, network, snap, window);
        }

        private void LayVehicles(CityLink link, MapNetwork network, CountrySnapshot snap, Vector2 window)
        {
            float span = _context.Config.anim.vehicleSpan * _context.Scale;
            int first = Mathf.Max(0, Mathf.FloorToInt(window.x / span));
            int last = Mathf.Min(Mathf.CeilToInt(link.Length / span) - 1, Mathf.FloorToInt(window.y / span));
            for (int chunk = first; chunk <= last; chunk++)
            {
                var request = new VehicleRequest(link, network, new Vector2(chunk * span, (chunk + 1) * span), snap);
                VehicleSpawner.Spawn(_context, request);
            }
        }

        private bool IsRoadbed(Vector3 point)
        {
            float clearance = _context.Config.anim.segmentClearance * _context.Scale;
            return _context.Terrain.IsLandClear(point.x, point.z, clearance);
        }

        private void LaySegment(CityLink link, MapNetwork network, int index, float step)
        {
            float center = Mathf.Min((index + 0.5f) * step, link.Length);
            Vector3 side = new Vector3(-link.Direction.z, 0f, link.Direction.x);
            Vector3 point = link.Start + link.Direction * center + side * (network.lateral * _context.Scale);
            bool isSea = link.InSea(center) && _context.Terrain.IsSea(point.x, point.z);
            PropMesh mesh = _context.Meshes.Get(isSea ? network.bridgeModel : network.model);
            if (mesh == null || (!isSea && !IsRoadbed(point)))
            {
                return;
            }

            float yaw = Mathf.Atan2(-link.Direction.z, link.Direction.x) * Mathf.Rad2Deg;
            float lift = isSea ? _context.Config.anim.bridgeLift * _context.Scale : 0f;
            float width = _context.Scale * network.widthBoost * _context.Config.exaggeration.network;
            var scale = new Vector3(_context.Scale, width, width);
            Matrix4x4 world = Matrix4x4.TRS(new Vector3(point.x, lift, point.z), Quaternion.Euler(0f, yaw, 0f), scale);
            _context.Statics.Add(mesh, isSea ? _context.Materials.Free : _context.Materials.Net, world);
            _context.Audit?.Record(point, isSea, network.id);
            _segments++;
        }
    }
}
