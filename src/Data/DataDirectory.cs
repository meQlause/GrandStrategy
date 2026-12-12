using System;
using System.IO;

namespace GS.Data
{
    public static class DataDirectory
    {
        private const string MissingMessage = "data directory containing stocks.json not found above the program";

        public static string Find()
        {
            DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                string candidate = Path.Combine(current.FullName, "data");
                if (File.Exists(Path.Combine(candidate, ContentFiles.Stocks)))
                {
                    return candidate;
                }

                current = current.Parent;
            }

            throw new InvalidDataException(MissingMessage);
        }
    }
}
