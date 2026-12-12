using System;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace GS.Sim
{
    public sealed class SaveState
    {
        public int Version { get; set; } = 1;

        public long Seed { get; set; }

        public long Week { get; set; }

        public int Year { get; set; }

        public string? PlayerCountryId { get; set; }

        public Collection<string> ActiveCountries { get; } = new Collection<string>();

        public Collection<PlayerCommand> Commands { get; } = new Collection<PlayerCommand>();

        public static SaveState FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("save json is empty", nameof(json));
            }

            return JsonConvert.DeserializeObject<SaveState>(json)
                ?? throw new InvalidOperationException("failed to parse save json");
        }

        public string ToJson() => JsonConvert.SerializeObject(this, Formatting.Indented);
    }
}
