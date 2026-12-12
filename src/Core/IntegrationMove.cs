namespace GS.Core
{
    public sealed class IntegrationMove
    {
        public IntegrationMove(string provinceId, string policyId)
        {
            ProvinceId = provinceId;
            PolicyId = policyId;
        }

        public string ProvinceId { get; }

        public string PolicyId { get; }
    }
}
