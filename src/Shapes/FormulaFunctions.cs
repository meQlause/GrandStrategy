using System;
using System.Collections.Generic;
using System.IO;

namespace GS.Shapes
{
    internal static class FormulaFunctions
    {
        private const float DegreesToRadians = MathF.PI / 180f;

        private static readonly Dictionary<string, Func<ShapeScope, float[], float>> Table = new Dictionary<
            string,
            Func<ShapeScope, float[], float>
        >
        {
            ["min"] = (scope, input) => MathF.Min(input[0], input[1]),
            ["max"] = (scope, input) => MathF.Max(input[0], input[1]),
            ["abs"] = (scope, input) => MathF.Abs(input[0]),
            ["sqrt"] = (scope, input) => MathF.Sqrt(MathF.Max(input[0], 0f)),
            ["floor"] = (scope, input) => MathF.Floor(input[0]),
            ["round"] = (scope, input) => MathF.Floor(input[0] + 0.5f),
            ["mod"] = (scope, input) => input[0] - (MathF.Floor(input[0] / input[1]) * input[1]),
            ["pow"] = (scope, input) => MathF.Pow(MathF.Max(input[0], 0f), input[1]),
            ["sin"] = (scope, input) => MathF.Sin(input[0] * DegreesToRadians),
            ["cos"] = (scope, input) => MathF.Cos(input[0] * DegreesToRadians),
            ["mix"] = (scope, input) => input[0] + ((input[1] - input[0]) * input[2]),
            ["clamp"] = (scope, input) => Math.Clamp(input[0], input[1], input[2]),
            ["ramp"] = (scope, input) => Math.Clamp((input[0] - input[1]) / (input[2] - input[1]), 0f, 1f),
            ["if"] = (scope, input) => input[0] > 0f ? input[1] : input[2],
            ["rnd"] = (scope, input) => scope.Random(input[0]),
        };

        public static Func<ShapeScope, float> Call(string name, List<Func<ShapeScope, float>> inputs)
        {
            if (!Table.TryGetValue(name, out Func<ShapeScope, float[], float>? body))
            {
                throw new InvalidDataException("unknown formula function '" + name + "'");
            }

            Func<ShapeScope, float>[] fixedInputs = inputs.ToArray();
            return scope =>
            {
                var values = new float[fixedInputs.Length];
                for (int index = 0; index < values.Length; index++)
                {
                    values[index] = fixedInputs[index](scope);
                }

                return body(scope, values);
            };
        }
    }
}
