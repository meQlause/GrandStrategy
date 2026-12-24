using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PartWork
    {
        private const int ColorSalt = 21;
        private const int VarySalt = 31;

        private readonly float _scale;

        public PartWork(CityMesh mesh, ShapeFrame frame, CityPartConfig part, int copy)
        {
            Mesh = mesh;
            Frame = frame;
            Part = part;
            float turn = part.phase + (copy * 2f * Mathf.PI / part.copies);
            Vector2 ring = CityLine.Turn(turn) * part.spread;
            Vector2 side = CityLine.Side(frame.Axis);
            Spot =
                frame.Spot
                + (frame.Axis * ((part.atX + ring.x) * frame.Half.x))
                + (side * ((part.atY + ring.y) * frame.Half.y));
            float face = part.turn + (part.spread > 0f ? turn : 0f);
            Axis = (frame.Axis * Mathf.Cos(face)) + (side * Mathf.Sin(face));
            _scale = 1f - (part.vary * CityHash.At(Spot, VarySalt));
        }

        public CityMesh Mesh { get; }
        public ShapeFrame Frame { get; }
        public CityPartConfig Part { get; }
        public Vector2 Spot { get; }
        public Vector2 Axis { get; }

        public Vector2[] Outline(float size, float turn)
        {
            Vector2 axis = (Axis * Mathf.Cos(turn)) + (CityLine.Side(Axis) * Mathf.Sin(turn));
            var half = new Vector2(Frame.Half.x * Part.wide, Frame.Half.y * Part.deep) * size;
            if (Part.sides != 4)
            {
                return CityForms.Round(Spot, axis, half.x, Part.sides);
            }

            return Part.cut > 0f && Part.form != "hip"
                ? CityForms.Cut(Spot, axis, half, Part.cut)
                : CityForms.Rect(Spot, axis, half);
        }

        public Vector2 Span(float from, float target)
        {
            float low = Level(1f - Mathf.Pow(1f - from, Part.bend));
            float high = Level(1f - Mathf.Pow(1f - target, Part.bend));
            return new Vector2(Part.isSunk && from <= 0f ? Frame.Low : low, high - (Part.gap * Frame.Height));
        }

        public Vector2 Band(float from, float target, bool isFirst)
        {
            return new Vector2(isFirst && Part.isSunk ? Frame.Low : Level(from), Level(target));
        }

        public void Paint(int step, string[] colors)
        {
            Mesh.Color = ColorOf(step, colors);
            Mesh.Skin = Part.skins.Length > 0 ? SkinOf(Part.skins[step % Part.skins.Length]) : CitySkin.Plain;
        }

        public Color32 ColorOf(int step, string[] colors)
        {
            string name = colors.Length > 0 ? colors[step % colors.Length] : string.Empty;
            return Frame.Palette.Find(name, CityHash.At(Frame.Spot, ColorSalt + name.Length));
        }

        private float Level(float part)
        {
            float share = Part.low + ((Part.high - Part.low) * part);
            float extra = Part.lift + ((Part.rise - Part.lift) * part);
            return Frame.Base + (Frame.Height * share * _scale) + extra;
        }

        private static CitySkin SkinOf(string name)
        {
            return System.Enum.TryParse(name, true, out CitySkin skin) ? skin : CitySkin.Plain;
        }
    }

    internal sealed class ShapeFrame
    {
        public string Role { get; set; } = string.Empty;
        public int Stage { get; set; }
        public float Pick { get; set; }
        public bool IsLite { get; set; }
        public Vector2 Spot { get; set; }
        public Vector2 Axis { get; set; }
        public Vector2 Half { get; set; }
        public float Low { get; set; }
        public float Base { get; set; }
        public float Height { get; set; }
        public CityPalette Palette { get; set; }
    }
}
