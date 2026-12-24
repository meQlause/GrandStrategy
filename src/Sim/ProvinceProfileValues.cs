using GS.Core;

namespace GS.Sim
{
    internal sealed class ProvinceProfileValues : Forkable
    {
        public double Education { get; set; }

        public double Income { get; set; }

        public double Health { get; set; }

        public double Urbanization { get; set; }

        public double Youth { get; set; }

        public double Integration { get; set; }

        public ProvinceProfileValues Clone()
        {
            return new ProvinceProfileValues
            {
                Education = Education,
                Income = Income,
                Health = Health,
                Urbanization = Urbanization,
                Youth = Youth,
                Integration = Integration,
            };
        }
    }
}
