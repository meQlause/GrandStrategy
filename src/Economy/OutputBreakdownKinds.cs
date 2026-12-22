namespace GS.Economy
{
    public static class OutputBreakdownKinds
    {
        public const string Base = "dasar";
        public const string Modifier = "pengubah";
        public const string Shortage = "kekurangan";
        public const string Quality = "mutu";
        private const string Separator = "|";

        public static string Key(string kind, string id) => kind + Separator + id;

        public static string Prefix(string kind) => kind + Separator;
    }
}
