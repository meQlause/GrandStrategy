using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ShapeBuilder
    {
        private const int ArchSteps = 14;
        private const int ColorSalt = 21;

        private readonly CityShapeConfig[] _shapes;

        public ShapeBuilder(CityShapeConfig[] shapes)
        {
            _shapes = shapes;
        }

        public void Build(CityMesh mesh, ShapeFrame frame)
        {
            CityShapeConfig shape = Pick(frame);
            if (shape == null)
            {
                return;
            }

            mesh.Base = frame.Base;
            float roll = CityHash.At(frame.Spot, ColorSalt);
            foreach (CityPartConfig part in shape.parts)
            {
                if (roll < part.rollFrom || roll > part.rollTo)
                {
                    continue;
                }

                for (int copy = 0; copy < part.copies; copy++)
                {
                    Raise(new PartWork(mesh, frame, part, copy), frame.IsLite);
                }
            }
        }

        private CityShapeConfig Pick(ShapeFrame frame)
        {
            bool Fits(CityShapeConfig item) =>
                item.role == frame.Role
                && item.stageFrom <= frame.Stage
                && item.stageTo >= frame.Stage
                && (item.style.Length == 0 || item.style == frame.Palette.Houses);
            List<CityShapeConfig> fits = _shapes.Where(Fits).ToList();
            bool hasLite = fits.Any(item => item.isLite);
            fits.RemoveAll(item => hasLite && item.isLite != frame.IsLite);
            float left = frame.Pick * fits.Sum(item => item.weight);
            foreach (CityShapeConfig item in fits)
            {
                left -= item.weight;
                if (left <= 0f)
                {
                    return item;
                }
            }

            return fits.LastOrDefault();
        }

        private static void Raise(PartWork work, bool isLite)
        {
            switch (work.Part.form)
            {
                case "hip":
                    work.Paint(0, work.Part.side);
                    CityForms.Hip(work.Mesh, work.Outline(1f, 0f), work.Span(0f, 1f), work.Part.cut);
                    break;
                case "shell":
                    Shell(work);
                    break;
                case "ring":
                    Ring(work);
                    break;
                case "arch":
                    Arch(work);
                    break;
                case "tree":
                    Tree(work, isLite);
                    break;
                default:
                    Prism(work);
                    break;
            }
        }

        private static void Prism(PartWork work)
        {
            CityPartConfig part = work.Part;
            for (int step = 0; step < part.steps; step++)
            {
                float from = step / (float)part.steps;
                float size = 1f - (part.taper * from);
                float turn = part.twist * step;
                Vector2 span = work.Span(from, (step + 1f) / part.steps);
                Vector2[] outline = work.Outline(size, turn);
                Vector2[] top = work.Outline(size * part.scale, turn + (part.scale < 1f ? 0f : part.twist * 0.5f));
                work.Paint(step, part.side);
                CityForms.Extrude(work.Mesh, outline, top, span);
                work.Paint(step, part.top);
                work.Mesh.Skin = part.top.Length > 0 ? CitySkin.Plain : work.Mesh.Skin;
                work.Mesh.Fan(top, span.y);
            }
        }

        private static void Shell(PartWork work)
        {
            CityPartConfig part = work.Part;
            for (int band = 0; band < part.radii.Length - 1; band++)
            {
                Vector2[] low = work.Outline(part.radii[band], part.twist * band);
                Vector2[] high = work.Outline(part.radii[band + 1], part.twist * (band + 1));
                Vector2 span = work.Band(part.heights[band], part.heights[band + 1], band == 0);
                work.Paint(band, part.side);
                CityForms.Extrude(work.Mesh, low, high, span);
            }
        }

        private static void Ring(PartWork work)
        {
            Vector2[] outer = work.Outline(1f, 0f);
            Vector2[] inner = work.Outline(work.Part.deep / work.Part.wide, 0f);
            Vector2 span = work.Span(0f, 1f);
            work.Paint(0, work.Part.side);
            CityForms.Extrude(work.Mesh, outer, outer, span);
            CityForms.Extrude(work.Mesh, inner.Reverse().ToArray(), inner.Reverse().ToArray(), span);
            for (int side = 0; side < outer.Length; side++)
            {
                int next = (side + 1) % outer.Length;
                work.Paint(side, work.Part.top);
                work.Mesh.Quad(
                    CityMesh.Raise(inner[side], span.y),
                    CityMesh.Raise(outer[side], span.y),
                    CityMesh.Raise(outer[next], span.y),
                    CityMesh.Raise(inner[next], span.y)
                );
            }
        }

        private static void Arch(PartWork work)
        {
            Vector2 span = work.Span(0f, 1f);
            for (int step = 0; step < ArchSteps; step++)
            {
                var first = new ArchCut(work, span, step / (float)ArchSteps);
                var next = new ArchCut(work, span, (step + 1f) / ArchSteps);
                work.Paint(step, work.Part.top);
                work.Mesh.Quad(first.Outer(-1f), next.Outer(-1f), next.Outer(1f), first.Outer(1f));
                work.Mesh.Quad(first.Inner(1f), next.Inner(1f), next.Inner(-1f), first.Inner(-1f));
                work.Paint(step, work.Part.side);
                work.Mesh.Quad(first.Inner(-1f), next.Inner(-1f), next.Outer(-1f), first.Outer(-1f));
                work.Mesh.Quad(first.Outer(1f), next.Outer(1f), next.Inner(1f), first.Inner(1f));
            }
        }

        private static void Tree(PartWork work, bool isLite)
        {
            Vector2 span = work.Span(0f, 1f);
            Vector3 root = CityMesh.Raise(work.Spot, span.x);
            var size = new Vector2(work.Part.wide * work.Frame.Half.x, span.y - span.x);
            Color32 color = work.ColorOf(0, work.Part.side);
            if (isLite)
            {
                CityForms.Cone(work.Mesh, root, size, color);
                return;
            }

            CityForms.Tree(work.Mesh, root, size, color);
        }
    }
}
