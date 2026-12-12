namespace GS.Unity.Map
{
    internal static class PlumeStyles
    {
        public static MapPlumeStyle Find(MapAssetsConfig config, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            foreach (MapPlumeStyle style in config.plumes)
            {
                if (style.id == id)
                {
                    return style;
                }
            }

            return null;
        }
    }
}
