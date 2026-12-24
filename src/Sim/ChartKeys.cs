namespace GS.Sim
{
    public static class ChartKeys
    {
        public const string World = "";
        public const string Stability = "stability";
        public const string Corruption = "corruption";
        public const string Unemployment = "unemployment";
        public const string Young = "young";
        public const string Elderly = "elderly";
        public const string Living = "living";
        public const string Capital = "capital";
        public const string Direction = "direction";
        public const string Output = "output";
        public const string Revenue = "revenue";
        public const string Spending = "spending";
        public const string Deficit = "deficit";
        public const string DebtRatio = "debt_ratio";
        public const string Trust = "trust";
        public const string Exports = "exports";
        public const string Imports = "imports";
        public const string Rank = "rank";
        public const string AiLevel = "ai_level";
        public const string Automation = "automation";
        public const string Co2 = "co2";
        public const string Temperature = "temperature";
        public const string Strength = "front_strength";
        public const string Supply = "front_supply";

        public static string Satisfaction(string group) => "satisfaction:" + group;

        public static string Spend(string area) => "spend:" + area;

        public static string Stock(string stockId) => "stock:" + stockId;

        public static string Category(string category) => "category:" + category;

        public static string Price(string stockId) => "price:" + stockId;

        public static string Net(string stockId) => "net:" + stockId;

        public static string Province(string provinceId) => "province:" + provinceId;

        public static string Branch(string branchId) => "branch:" + branchId;
    }
}
