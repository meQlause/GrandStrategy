using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;

namespace GS.Tests.Data
{
    [TestFixture]
    public sealed class AudioMapTests
    {
        [Test]
        public void EverySoundPointsToAFileThatExists()
        {
            string folder = AudioFolder();
            foreach (JsonElement sound in Sounds(folder))
            {
                string file = sound.GetProperty("berkas").GetString()!;
                Assert.That(File.Exists(Path.Combine(folder, file)), Is.True, file);
            }
        }

        [Test]
        public void EveryCueNamedByTheRulesHasASound()
        {
            string folder = AudioFolder();
            var hooks = new HashSet<string?>(Sounds(folder).SelectMany(Hooks));
            JsonElement rules = Read(folder, "audio_rules.json");
            var named = rules
                .GetProperty("moments")
                .EnumerateArray()
                .Select(item => item.GetString())
                .Concat(rules.GetProperty("eventMoods").EnumerateArray().Select(item => Text(item, "mood")))
                .Concat(rules.GetProperty("diplomacy").EnumerateArray().Select(item => Text(item, "cue")));
            Assert.That(named.Where(cue => !hooks.Contains(cue)), Is.Empty);
        }

        private static IEnumerable<string?> Hooks(JsonElement sound) =>
            sound.GetProperty("kait").EnumerateArray().Select(hook => hook.GetString());

        private static string? Text(JsonElement item, string name) => item.GetProperty(name).GetString();

        private static List<JsonElement> Sounds(string folder) =>
            Read(folder, "audio_map.json").GetProperty("bunyi").EnumerateArray().ToList();

        private static JsonElement Read(string folder, string name) =>
            JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, name))).RootElement;

        private static string AudioFolder()
        {
            var current = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (current != null && !Directory.Exists(Path.Combine(current.FullName, "unity")))
            {
                current = current.Parent;
            }

            Assert.That(current, Is.Not.Null);
            return Path.Combine(current!.FullName, "unity", "Assets", "Resources", "Audio");
        }
    }
}
