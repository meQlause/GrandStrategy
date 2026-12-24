using System;
using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal sealed class ShapeBrush
    {
        public const float Crisp = 0.93f;
        public const float Round = 0.7f;

        private static readonly float[] SideShares = { 1f, 0.67f, 0.5f };

        public ShapeBrush(ShapeScope scope, int detail, MeshWriter writer)
        {
            Scope = scope;
            Detail = detail;
            Writer = writer;
            World = Matrix4x4.Identity;
            Soup = new FacetSoup();
        }

        private ShapeBrush(ShapeBrush parent, ShapeScope scope, Matrix4x4 local)
        {
            Scope = scope;
            Detail = parent.Detail;
            Writer = parent.Writer;
            Soup = parent.Soup;
            Skin = parent.Skin;
            World = local * parent.World;
        }

        public ShapeScope Scope { get; }
        public int Detail { get; }
        public MeshWriter Writer { get; }
        public FacetSoup Soup { get; }
        public Matrix4x4 World { get; }
        public ShapeSkin Skin { get; set; }

        public ShapeBrush Child(ShapeScope scope, Matrix4x4 local) => new ShapeBrush(this, scope, local);

        public float Read(Formula formula) => formula.Read(Scope);

        public int Sides(Formula formula)
        {
            int sides = (int)MathF.Round(Read(formula));
            return Math.Max((int)(sides * SideShares[Detail]), Math.Min(sides, 4));
        }

        public float Bevel(Formula formula) => Detail == 0 ? Read(formula) : 0f;

        public List<float[]> Rows(IReadOnlyList<Formula[]> rows)
        {
            var values = new List<float[]>(rows.Count);
            foreach (Formula[] row in rows)
            {
                var numbers = new float[row.Length];
                for (int index = 0; index < numbers.Length; index++)
                {
                    numbers[index] = Read(row[index]);
                }

                values.Add(numbers);
            }

            return values;
        }

        public void Commit(float smoothCosine)
        {
            Writer.Write(Soup.IsInsideOut() ? Soup.Reversed() : Soup, World, smoothCosine);
            Soup.Clear();
        }
    }
}
