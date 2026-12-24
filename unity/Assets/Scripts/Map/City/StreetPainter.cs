using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class StreetPainter
    {
        private const float SkinLift = 0.0010f;
        private const float EdgeLift = 0.0015f;
        private const float CoreLift = 0.0021f;
        private const float LineLift = 0.0028f;
        private const float EdgePad = 0.003f;
        private const float CoreInset = 0.001f;
        private const float LineWidth = 0.0012f;
        private const float LiftStep = 0.00005f;
        private const int LiftSlots = 9;
        private const float SoftFrom = 1.5f;
        private const float SoftTo = 3.5f;
        private const float DryShore = 0.004f;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly LotDecider _decider;
        private readonly RibbonShape _ribbon;

        public StreetPainter(CityLayout layout, CityJob job)
        {
            _layout = layout;
            _job = job;
            _ribbon = new RibbonShape(layout.Plot.Ground);
            _decider = new LotDecider(layout.Plot.Config.density);
        }

        public void Paint()
        {
            _job.Mesh.Stamp = 0f;
            for (int index = 0; index < _layout.Streets.Count; index++)
            {
                CityStreet street = _layout.Streets[index];
                if (_job.Detail != CityDetail.Skyline || street.Kind != StreetKind.Local)
                {
                    Lay(street, (index % LiftSlots) * LiftStep);
                }
            }
        }

        private void Lay(CityStreet street, float lift)
        {
            var run = new List<Vector2>();
            for (int index = 0; index < street.Line.Count; index++)
            {
                Vector2 spot = street.Line[index];
                bool isShown = _job.Window.Contains(spot) && IsShown(street, index);
                if (isShown && run.Count == 0 && index > 0 && IsShown(street, index - 1))
                {
                    run.Add(street.Line[index - 1]);
                }

                if (isShown)
                {
                    run.Add(spot);
                    continue;
                }

                Pave(street, run, lift);
                run.Clear();
            }

            Pave(street, run, lift);
        }

        private bool IsShown(CityStreet street, int index)
        {
            Vector2 spot = street.Line[index];
            ICityGround ground = _layout.Plot.Ground;
            if (ground.CoastAt(spot) < DryShore || !_job.TryScene(ground.SeatAt(spot), out CityScene scene))
            {
                return false;
            }

            bool isBuilt = street.Kind == StreetKind.Trunk ? IsJoined(street) : scene.Inside(street.Costs[index]) > 0f;
            return isBuilt && !IsBlocked(spot);
        }

        private bool IsJoined(CityStreet street)
        {
            return CityRoads.IsAlive(street.Route, _layout.Plot.Ground, _job);
        }

        private bool IsBlocked(Vector2 spot)
        {
            foreach (GiantSite site in _layout.Giants)
            {
                if (
                    site.Covers(spot)
                    && _job.TryScene(site.Seat, out CityScene scene)
                    && _decider.IsRaised(site, scene, _layout.Plot.Config.giants)
                )
                {
                    return true;
                }
            }

            return _job.IsKept(spot, 0f);
        }

        private void Pave(CityStreet street, List<Vector2> run, float lift)
        {
            if (run.Count < 2 || !_job.TryScene(_layout.Plot.Ground.SeatAt(run[run.Count / 2]), out CityScene scene))
            {
                return;
            }

            CityPalette palette = _job.PaletteOf(scene);
            float width = _layout.Plot.Config.streets.widths[(int)street.Kind];
            float soft = CityHash.Rise(SoftFrom, SoftTo, scene.Stage);
            Color32 lane = Color32.Lerp(palette.Find("lane", 0f), palette.Find("laneGreen", 0f), soft);
            if (street.Kind == StreetKind.Local)
            {
                Stripe(run, width, SkinLift + lift, lane);
                return;
            }

            Color32 road = Color32.Lerp(palette.Find("road", 0f), palette.Find("roadLate", 0f), soft);
            Stripe(run, width + EdgePad, EdgeLift + lift, palette.Find("curb", 0f));
            Stripe(run, width - CoreInset, CoreLift + lift, road);
            if (street.Kind == StreetKind.Trunk && !_job.IsLite)
            {
                Stripe(run, LineWidth, LineLift + lift, palette.Find(soft > 0f ? "tree" : "curb", 0f));
            }
        }

        private void Stripe(List<Vector2> run, float width, float lift, Color32 color)
        {
            _job.Mesh.Color = color;
            _job.Mesh.Skin = CitySkin.Plain;
            _ribbon.Width = width;
            _ribbon.Lift = lift;
            CityForms.Ribbon(_job.Mesh, run, _ribbon);
        }
    }
}
