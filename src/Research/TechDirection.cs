using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechDirection
    {
        public TechDirection(string id, string name, IReadOnlyList<double> weights)
        {
            DirectionId = id;
            Name = name;
            Weights = weights;
        }

        public string DirectionId { get; }

        public string Name { get; }

        public IReadOnlyList<double> Weights { get; }

        public string Gain { get; set; } = string.Empty;

        public string Loss { get; set; } = string.Empty;

        public TechEffect? Drawback { get; set; }

        public int MainAxis()
        {
            int main = 0;
            for (int axis = 1; axis < Weights.Count; axis++)
            {
                main = Weights[axis] > Weights[main] ? axis : main;
            }

            return main;
        }
    }
}
