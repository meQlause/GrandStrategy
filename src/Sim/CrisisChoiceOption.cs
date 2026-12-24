namespace GS.Sim
{
    public sealed class CrisisChoiceOption
    {
        internal CrisisChoiceOption(string id, double cost)
        {
            OptionId = id;
            Cost = cost;
        }

        public string OptionId { get; }

        public double Cost { get; }
    }
}
