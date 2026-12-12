using System;
using System.Globalization;

namespace GS.Console
{
    public sealed class RunOptions
    {
        private RunOptions(long seed, int years, string outputDirectory, string? dataDirectory)
        {
            Seed = seed;
            Years = years;
            OutputDirectory = outputDirectory;
            DataDirectory = dataDirectory;
        }

        public long Seed { get; }

        public int Years { get; }

        public string OutputDirectory { get; }

        public string? DataDirectory { get; }

        public static RunOptions Parse(string[] args)
        {
            long seed = 1;
            int years = 500;
            string output = "out";
            string? data = null;
            string[] words = args ?? throw new ArgumentNullException(nameof(args));
            for (int index = 0; index < words.Length; index += 2)
            {
                string value = index + 1 < words.Length ? words[index + 1] : throw Bad(words[index]);
                switch (words[index])
                {
                    case "--seed":
                        seed = long.Parse(value, CultureInfo.InvariantCulture);
                        break;
                    case "--years":
                        years = int.Parse(value, CultureInfo.InvariantCulture);
                        break;
                    case "--out":
                        output = value;
                        break;
                    case "--data":
                        data = value;
                        break;
                    default:
                        throw Bad(words[index]);
                }
            }

            return new RunOptions(seed, years, output, data);
        }

        private static ArgumentException Bad(string argument)
        {
            return new ArgumentException("unknown or incomplete argument '" + argument + "'");
        }
    }
}
