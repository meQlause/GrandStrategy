namespace GS.Data
{
    public sealed class WeatherSetting
    {
        public WeatherSetting(string recipeId, double minimum, double maximum)
        {
            RecipeId = recipeId;
            Minimum = minimum;
            Maximum = maximum;
        }

        public string RecipeId { get; }

        public double Minimum { get; }

        public double Maximum { get; }
    }
}
