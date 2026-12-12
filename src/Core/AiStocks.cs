namespace GS.Core
{
    public sealed class AiStocks
    {
        public AiStocks(string branchId, string computeStock, string chipStock, string workerStock)
        {
            BranchId = branchId;
            ComputeStock = computeStock;
            ChipStock = chipStock;
            WorkerStock = workerStock;
        }

        public static AiStocks None { get; } = new AiStocks(string.Empty, string.Empty, string.Empty, string.Empty);

        public string BranchId { get; }

        public string ComputeStock { get; }

        public string ChipStock { get; }

        public string WorkerStock { get; }

        public string EnergyStock { get; private set; } = string.Empty;

        public string MoneyStock { get; private set; } = string.Empty;

        public string ChipRecipe { get; private set; } = string.Empty;

        public string DataCenterRecipe { get; private set; } = string.Empty;

        public AiStocks WithExtras(string energyStock, string moneyStock, string chipRecipe, string dataCenterRecipe)
        {
            return new AiStocks(BranchId, ComputeStock, ChipStock, WorkerStock)
            {
                EnergyStock = energyStock,
                MoneyStock = moneyStock,
                ChipRecipe = chipRecipe,
                DataCenterRecipe = dataCenterRecipe,
            };
        }
    }
}
