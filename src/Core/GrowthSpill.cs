using System;

namespace GS.Core
{
    public sealed class GrowthSpill
    {
        public GrowthSpill(string targetId, double elasticity, double scale)
        {
            TargetId = targetId;
            Elasticity = elasticity;
            Scale = scale;
        }

        public string TargetId { get; }

        public double Elasticity { get; }

        public double Scale { get; }

        public double Factor(double gap) => Scale * Math.Exp(-Elasticity * gap);
    }
}
