using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LotPainter
    {
        private const float PadLift = 0.0014f;
        private const float Skirt = 0.003f;
        private const float TowerInset = 0.94f;
        private const float MidInset = 0.88f;
        private const int GardenTrees = 5;
        private const int CellSalt = 55;
        private const int GreenStage = 2;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly LotDecider _decider;
        private readonly ShapeBuilder _shapes;

        public LotPainter(CityLayout layout, CityJob job, ShapeBuilder shapes)
        {
            _layout = layout;
            _job = job;
            _shapes = shapes;
            _decider = new LotDecider(layout.Plot.Config.density);
        }

        public void Paint()
        {
            for (int index = 0; index < _layout.Lots.Count; index++)
            {
                CityLot lot = _layout.Lots[index];
                if (_job.Window.Contains(lot.Spot) && _job.TryScene(lot.Seat, out CityScene scene))
                {
                    LotPlan plan = _decider.Decide(lot, scene);
                    bool isOpen = plan.Use != LotUse.None && !IsCovered(lot.Spot) && !_job.IsKept(lot.Spot, lot.Half);
                    if (isOpen && (_job.Detail != CityDetail.Skyline || plan.Use >= LotUse.Mid))
                    {
                        _job.Mark(index, plan.Sign);
                        Place(lot, plan, _job.PaletteOf(scene));
                    }
                }
            }
        }

        private bool IsCovered(Vector2 spot)
        {
            foreach (GiantSite site in _layout.Giants)
            {
                if (site.Covers(spot) && IsRaised(site))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsRaised(GiantSite site)
        {
            return _job.TryScene(site.Seat, out CityScene scene)
                && _decider.IsRaised(site, scene, _layout.Plot.Config.giants);
        }

        private void Place(CityLot lot, LotPlan plan, CityPalette palette)
        {
            CityMesh mesh = _job.Mesh;
            mesh.Base = lot.High + PadLift;
            mesh.Skin = CitySkin.Plain;
            mesh.Color = palette.Find(PadOf(plan), lot.LookRoll);
            Vector2[] outline = CityForms.Rect(lot.Spot, lot.Axis, new Vector2(lot.Half, lot.Half));
            bool isSolid = plan.Use >= LotUse.Mid || plan.Use == LotUse.Park;
            if (isSolid && !_job.IsLite)
            {
                CityForms.Extrude(mesh, outline, outline, new Vector2(lot.Low - Skirt, mesh.Base));
            }

            mesh.Fan(outline, mesh.Base);
            switch (plan.Use)
            {
                case LotUse.Park:
                    Plant(lot, palette, GardenTrees);
                    break;
                case LotUse.Garden:
                    Plant(lot, palette, 1);
                    break;
                case LotUse.House:
                    Houses(lot, plan, palette);
                    break;
                case LotUse.Rubble:
                    break;
                default:
                    Raise(lot, plan, palette);
                    break;
            }
        }

        private static string PadOf(LotPlan plan)
        {
            if (plan.Use == LotUse.Rubble)
            {
                return "rubble";
            }

            bool isGreen = plan.Use == LotUse.Park || plan.Stage >= GreenStage;
            bool isPaved = plan.Use >= LotUse.Mid;
            return isGreen
                ? isPaved
                    ? "padGreen"
                    : "lawn"
                : isPaved
                    ? "pad"
                    : "yard";
        }

        private void Raise(CityLot lot, LotPlan plan, CityPalette palette)
        {
            float inset = plan.Use == LotUse.Mid ? MidInset : TowerInset;
            _shapes.Build(_job.Mesh, Frame(lot, plan, palette, new Vector2(lot.Half, lot.Half) * inset));
        }

        private void Houses(CityLot lot, LotPlan plan, CityPalette palette)
        {
            int count = lot.IsBig ? 2 : 1;
            float half = lot.Half / count;
            Vector2 side = CityLine.Side(lot.Axis);
            for (int cell = 0; cell < count * count; cell++)
            {
                float along = half * ((2 * (cell % count)) + 1 - count);
                float across = half * ((2 * (cell / count)) + 1 - count);
                Vector2 spot = lot.Spot + (lot.Axis * along) + (side * across);
                float size = CityHash.At(spot, CellSalt);
                var home = new CityLot(spot, lot.Axis, half, false) { Low = lot.Low, High = lot.High };
                var room = new Vector2(half * (0.72f + (0.16f * size)), half * (0.6f + (0.2f * home.SizeRoll)));
                _shapes.Build(_job.Mesh, Frame(home, plan, palette, room));
            }
        }

        private ShapeFrame Frame(CityLot lot, LotPlan plan, CityPalette palette, Vector2 half)
        {
            return new ShapeFrame
            {
                Role = plan.Use.ToString().ToLowerInvariant(),
                Stage = plan.Stage,
                Pick = CityHash.At(lot.Spot, CellSalt + 1),
                IsLite = _job.IsLite,
                Spot = lot.Spot,
                Axis = lot.Axis,
                Half = half,
                Low = lot.Low - Skirt,
                Base = lot.High + PadLift,
                Height = plan.Height,
                Palette = palette,
            };
        }

        private void Plant(CityLot lot, CityPalette palette, int count)
        {
            for (int tree = 0; tree < count; tree++)
            {
                float along = CityHash.At(lot.Spot, CellSalt + 15 + tree) - 0.5f;
                float across = CityHash.At(lot.Spot, CellSalt + 25 + tree) - 0.5f;
                Vector2 spread = ((lot.Axis * along) + (CityLine.Side(lot.Axis) * across)) * (lot.Half * 1.6f);
                Vector3 root = CityMesh.Raise(lot.Spot + (count > 1 ? spread : Vector2.zero), _job.Mesh.Base);
                var size = new Vector2(0.0042f, 0.0085f);
                Color32 color = palette.Find("tree", CityHash.At(lot.Spot, CellSalt + 35 + tree));
                if (_job.IsLite)
                {
                    CityForms.Cone(_job.Mesh, root, size, color);
                }
                else
                {
                    CityForms.Tree(_job.Mesh, root, size, color);
                }
            }
        }
    }
}
