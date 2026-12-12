namespace GS.Sim
{
    public sealed class ProvinceProfileReading
    {
        public string ProvinceId { get; internal set; } = string.Empty;

        public double Education { get; internal set; }

        public string EducationLevel { get; internal set; } = string.Empty;

        public double Income { get; internal set; }

        public string IncomeLevel { get; internal set; } = string.Empty;

        public double Health { get; internal set; }

        public string HealthLevel { get; internal set; } = string.Empty;

        public double Urbanization { get; internal set; }

        public string UrbanizationLevel { get; internal set; } = string.Empty;

        public double Youth { get; internal set; }

        public string YouthLevel { get; internal set; } = string.Empty;

        public double Integration { get; internal set; }

        public string IntegrationStage { get; internal set; } = string.Empty;

        public string ProvinceClass { get; internal set; } = string.Empty;

        public string IntegrationPolicy { get; internal set; } = string.Empty;
    }
}
