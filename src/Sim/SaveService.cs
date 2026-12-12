using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using GS.Data;
using Catalog = GS.Events.EventCatalog;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;

namespace GS.Sim
{
    public static class SaveService
    {
        public static SaveState Save(Simulation simulation)
        {
            Simulation run = simulation ?? throw new ArgumentNullException(nameof(simulation));
            var state = new SaveState
            {
                Version = 1,
                Seed = run.Seed,
                Week = run.CurrentWeek,
                Year = TickScheduler.Resolve(run.CurrentWeek).Year,
                PlayerCountryId = run.PlayerCountryId,
            };
            foreach (string id in run.ActiveCountryIds())
            {
                state.ActiveCountries.Add(id);
            }

            foreach (PlayerCommand command in run.RecordedCommands())
            {
                state.Commands.Add(command);
            }

            return state;
        }

        public static void SaveToFile(Simulation simulation, string path)
        {
            string checkedPath = path ?? throw new ArgumentNullException(nameof(path));
            string? folder = Path.GetDirectoryName(checkedPath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(checkedPath, Save(simulation).ToJson());
        }

        public static Simulation Load(ContentSet content, SaveState save, Sources? src = null, Catalog? cat = null)
        {
            ContentSet checkedContent = content ?? throw new ArgumentNullException(nameof(content));
            SaveState checkedSave = save ?? throw new ArgumentNullException(nameof(save));
            var simulation = new Simulation(checkedContent, checkedSave.Seed, src, cat);
            List<PlayerCommand> ordered = checkedSave.Commands.OrderBy(item => item.Week).ToList();
            foreach (PlayerCommand command in ordered)
            {
                long gap = command.Week - simulation.CurrentWeek;
                if (gap > 0)
                {
                    simulation.RunWeeks(gap);
                }

                simulation.Player.Replay(command);
            }

            long remaining = checkedSave.Week - simulation.CurrentWeek;
            if (remaining > 0)
            {
                simulation.RunWeeks(remaining);
            }

            return simulation;
        }

        public static Simulation LoadFromFile(ContentSet content, string path, Sources? src = null, Catalog? cat = null)
        {
            string json = File.ReadAllText(path ?? throw new ArgumentNullException(nameof(path)));
            return Load(content, SaveState.FromJson(json), src, cat);
        }
    }
}
