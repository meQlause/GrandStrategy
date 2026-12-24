using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class GiantPainter
    {
        private const int KeyBase = 1000000;
        private const int RingPoints = 40;
        private const int PadSides = 24;
        private const float RingWidth = 0.007f;
        private const float PadInset = 0.985f;
        private const float PadLift = 0.001f;
        private const float Skirt = 0.004f;
        private const float BodyShare = 0.93f;
        private const float TreeRing = 0.85f;

        private readonly CityLayout _layout;
        private readonly CityJob _job;
        private readonly LotDecider _decider;
        private readonly ShapeBuilder _shapes;

        public GiantPainter(CityLayout layout, CityJob job, ShapeBuilder shapes)
        {
            _layout = layout;
            _job = job;
            _shapes = shapes;
            _decider = new LotDecider(layout.Plot.Config.density);
        }

        public void Paint()
        {
            CityGiantConfig config = _layout.Plot.Config.giants;
            for (int index = 0; index < _layout.Giants.Count; index++)
            {
                GiantSite site = _layout.Giants[index];
                if (
                    _job.Window.Contains(site.Spot)
                    && _job.TryScene(site.Seat, out CityScene scene)
                    && _decider.IsRaised(site, scene, config)
                    && !_job.IsKept(site.Spot, site.Radius)
                )
                {
                    _job.Mark(KeyBase + index, (int)scene.Stage);
                    Place(site, scene, config);
                }
            }
        }

        private void Place(GiantSite site, CityScene scene, CityGiantConfig config)
        {
            CityMesh mesh = _job.Mesh;
            CityPalette palette = _job.PaletteOf(scene);
            mesh.Base = site.High + PadLift;
            mesh.Skin = CitySkin.Plain;
            Vector2[] pad = CityForms.Round(site.Spot, site.Axis, site.Radius * PadInset, PadSides);
            mesh.Color = palette.Find("curb", 0f);
            CityForms.Extrude(mesh, pad, pad, new Vector2(site.Low - Skirt, mesh.Base));
            mesh.Color = palette.Find("lawn", 0f);
            mesh.Fan(pad, mesh.Base);
            Ring(site, palette);
            _shapes.Build(
                mesh,
                new ShapeFrame
                {
                    Role = "giant",
                    Stage = (int)scene.Stage,
                    Pick = PickOf(site, scene),
                    IsLite = _job.IsLite,
                    Spot = site.Spot,
                    Axis = site.Axis,
                    Half = new Vector2(site.Radius, site.Radius) * BodyShare,
                    Low = site.Low - Skirt,
                    Base = mesh.Base,
                    Height = HeightOf(site, scene, config),
                    Palette = palette,
                }
            );
            Plant(site, palette, config.trees);
        }

        private float PickOf(GiantSite site, CityScene scene)
        {
            CityShapeConfig[] forms = _layout.Plot.Config.shapes;
            int count = Mathf.Max(1, forms.Count(item => item.role == "giant" && item.stageFrom <= scene.Stage));
            int pick = ((site.Order * 3) + (int)(site.Look * 2f)) % count;
            return (pick + 0.5f) / count;
        }

        private static float HeightOf(GiantSite site, CityScene scene, CityGiantConfig config)
        {
            float rise = 1f + (config.riseGain * Mathf.Max(0f, scene.Stage - config.riseFrom));
            return config.height * rise * (0.85f + (0.3f * site.Look));
        }

        private void Ring(GiantSite site, CityPalette palette)
        {
            Vector2[] outer = CityForms.Round(site.Spot, site.Axis, site.Radius + (RingWidth * 0.5f), RingPoints);
            Vector2[] inner = CityForms.Round(site.Spot, site.Axis, site.Radius - (RingWidth * 0.5f), RingPoints);
            float height = _job.Mesh.Base + PadLift;
            _job.Mesh.Color = palette.Find("curb", 0f);
            for (int side = 0; side < RingPoints; side++)
            {
                int next = (side + 1) % RingPoints;
                _job.Mesh.Quad(
                    CityMesh.Raise(inner[side], height),
                    CityMesh.Raise(outer[side], height),
                    CityMesh.Raise(outer[next], height),
                    CityMesh.Raise(inner[next], height)
                );
            }
        }

        private void Plant(GiantSite site, CityPalette palette, int count)
        {
            for (int tree = 0; tree < count && !_job.IsLite; tree++)
            {
                Vector2 heading = CityLine.Turn(tree * 2f * Mathf.PI / count);
                Vector3 root = CityMesh.Raise(site.Spot + (heading * (site.Radius * TreeRing)), _job.Mesh.Base);
                CityForms.Tree(_job.Mesh, root, new Vector2(0.0045f, 0.009f), palette.Find("tree", 0f));
            }
        }
    }
}
