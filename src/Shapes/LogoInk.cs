using System;
using System.Numerics;

namespace GS.Shapes
{
    internal static class LogoInk
    {
        private const float Dark = 0.12f;

        private static readonly int[] Across = { 1, -1, 0, 0 };
        private static readonly int[] Along = { 0, 0, 1, -1 };

        private static readonly Vector3[] Ramp =
        {
            new Vector3(26f, 18f, 11f),
            new Vector3(104f, 70f, 34f),
            new Vector3(196f, 156f, 96f),
            new Vector3(240f, 212f, 158f),
            new Vector3(255f, 247f, 224f),
        };

        public static byte[] Resolve(LogoCanvas canvas, int finer)
        {
            int size = canvas.Size / finer;
            var pixels = new byte[size * size * 4];
            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    Vector4 sum = Gather(canvas, column * finer, row * finer, finer);
                    int place = ((row * size) + column) * 4;
                    float solid = MathF.Max(sum.W, 1e-3f);
                    pixels[place] = (byte)(sum.X / solid);
                    pixels[place + 1] = (byte)(sum.Y / solid);
                    pixels[place + 2] = (byte)(sum.Z / solid);
                    pixels[place + 3] = (byte)(255f * sum.W / (finer * finer));
                }
            }

            return pixels;
        }

        private static Vector4 Gather(LogoCanvas canvas, int left, int low, int finer)
        {
            Vector4 sum = Vector4.Zero;
            for (int index = 0; index < finer * finer; index++)
            {
                int column = left + (index % finer);
                int row = low + (index / finer);
                if (canvas.IsDrawn(column, row))
                {
                    sum += new Vector4(ColorOf(canvas.Tone(column, row) * Crease(canvas, column, row, finer)), 1f);
                }
                else if (IsNearShape(canvas, column, row, finer))
                {
                    sum += new Vector4(ColorOf(0f), 1f);
                }
            }

            return sum;
        }

        private static float Crease(LogoCanvas canvas, int column, int row, int reach)
        {
            float here = canvas.Near(column, row);
            float gap = canvas.Size * 0.035f;
            for (int turn = 0; turn < Across.Length; turn++)
            {
                int side = column + (Across[turn] * reach);
                int next = row + (Along[turn] * reach);
                if (canvas.IsDrawn(side, next) && canvas.Near(side, next) - here > gap)
                {
                    return Dark;
                }
            }

            return 1f;
        }

        private static bool IsNearShape(LogoCanvas canvas, int column, int row, int reach)
        {
            for (int turn = 0; turn < 8; turn++)
            {
                float angle = turn * MathF.PI / 4f;
                int side = column + (int)MathF.Round(MathF.Cos(angle) * reach);
                int next = row + (int)MathF.Round(MathF.Sin(angle) * reach);
                if (canvas.IsDrawn(side, next))
                {
                    return true;
                }
            }

            return false;
        }

        private static Vector3 ColorOf(float tone)
        {
            float place = Math.Clamp(tone, 0f, 1.2f) / 1.2f * (Ramp.Length - 1);
            int step = Math.Min((int)place, Ramp.Length - 2);
            return Vector3.Lerp(Ramp[step], Ramp[step + 1], place - step);
        }
    }
}
