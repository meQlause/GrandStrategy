using System.Collections.Generic;
using System.IO;

namespace GS.Tests.Data
{
    internal sealed class ContentFixture
    {
        private const string Society =
            "{\"adaptationRate\":0.05,\"standardAdaptationRate\":0.02,\"stabilityRate\":0.3,"
            + "\"absoluteWeight\":0.3,\"gain\":2,"
            + "\"standardHalf\":2,\"traceSize\":2,"
            + "\"groups\":[{\"id\":\"grp\",\"expectation\":0.7,\"standardExpectation\":2,"
            + "\"needs\":{\"pangan\":1,\"pekerjaan\":1},"
            + "\"power\":{\"democratic\":1,\"authoritarian\":2}}],"
            + "\"consequences\":{\"productivity\":[{\"metric\":\"stabilitas\",\"threshold\":0.5,\"floor\":0.1,"
            + "\"minMultiplier\":0.5,\"targets\":[\"farm\"]}],\"emigration\":{\"metric\":\"grp\",\"threshold\":0.4,"
            + "\"floor\":0.1,\"maxRate\":0.02},\"extreme\":{\"threshold\":0.2,\"years\":5}},"
            + "\"bands\":[{\"name\":\"low\",\"min\":0},{\"name\":\"high\",\"min\":0.5}]}";

        private const string Finance =
            "{\"fundsStock\":\"pangan\",\"prices\":{\"pangan\":1},\"income\":{\"wageShare\":0.6,"
            + "\"retainShare\":0.1,\"idlePayout\":0.5,"
            + "\"collection\":{\"schoolingStock\":\"pangan\",\"half\":1,\"exposure\":0.1},"
            + "\"household\":{\"propensity\":0.7,\"savingsStock\":\"pangan\",\"fundingShare\":0.1,"
            + "\"drawShare\":0.2,\"servicesShare\":0.3,"
            + "\"comfort\":{\"pangan\":1}}},\"spending\":{\"reserveMonths\":6,"
            + "\"notableDeficit\":0.02,\"categories\":[{\"id\":\"welfare\"},{\"id\":\"health\","
            + "\"stock\":\"pangan\",\"perMoney\":1,\"modifier\":{\"targets\":[\"mortalitas\"],\"gain\":-0.3,"
            + "\"half\":1}}]},\"lender\":{\"trust\":{\"debtWeight\":1,\"stabilityWeight\":0.4,"
            + "\"stabilityRef\":0.5,\"smoothing\":0.1},\"interest\":{\"baseRate\":0.03,\"spread\":0.08},"
            + "\"crisis\":{\"enterBelow\":0.4,\"exitAbove\":0.55},\"penaltyDecay\":0.05},"
            + "\"countries\":{\"one\":{\"debt\":10,\"informal\":0.3,"
            + "\"taxes\":{\"income\":\"rendah\",\"consumption\":\"rendah\",\"corporate\":{\"farm\":0.2}},"
            + "\"budget\":{\"welfare\":\"normal\",\"health\":\"rendah\"}}}}";

        private const string Actors =
            "{\"forecast\":{\"intervalYears\":2,\"horizonYears\":3,"
            + "\"scale\":{\"activeTrade\":2,\"maxCandidates\":8,\"turnBudget\":4,\"coarseShare\":0.2,"
            + "\"coarseHorizonYears\":3,\"coarseIntervalYears\":4,"
            + "\"history\":{\"recentWeeks\":8,\"recentMonths\":3,"
            + "\"bucketWeeks\":4,\"bucketYears\":2,\"kronikDecades\":3}},"
            + "\"assets\":[{\"stock\":\"pangan\",\"weight\":0.5,\"half\":1}]},"
            + "\"capital\":{\"initial\":1,\"cap\":5,\"rate\":0.5,\"floor\":0.3},"
            + "\"policy\":{\"delayMonths\":{\"democratic\":12,\"authoritarian\":3},"
            + "\"costScale\":{\"democratic\":1.5,\"authoritarian\":0.5},"
            + "\"levelNames\":{\"2\":[\"tidak\",\"ya\"],\"3\":[\"rendah\",\"normal\",\"tinggi\"]},"
            + "\"packages\":{\"discount\":0.9,\"width\":2},"
            + "\"levers\":[{\"id\":\"pajak_penghasilan\",\"target\":\"tax:income\",\"role\":\"revenue\","
            + "\"levels\":[0.05,0.1,0.4],\"cost\":1,\"delayed\":true},"
            + "{\"id\":\"pajak_konsumsi\",\"target\":\"tax:consumption\",\"role\":\"revenue\","
            + "\"levels\":[0.02,0.05,0.2],\"cost\":1},"
            + "{\"id\":\"anggaran_welfare\",\"target\":\"budget:welfare\",\"role\":\"spending\","
            + "\"levels\":[0,0.05,0.1],\"cost\":0.5},"
            + "{\"id\":\"anggaran_health\",\"target\":\"budget:health\","
            + "\"levels\":[0.01,0.02,0.1],\"cost\":0.5}],"
            + "\"crisisOptions\":[{\"id\":\"gagal_bayar\",\"debtCut\":0.9,\"trustPenalty\":0.5,\"cost\":3}]},"
            + "\"scoring\":{\"satisfactionWeight\":1,\"agendaWeight\":0.5,\"capitalWeight\":0.01,\"capitalScarcity\":2,"
            + "\"margin\":0.001,\"objectives\":{\"stabilitas\":0.5},\"risks\":{\"utang_terhadap_output\":-0.2}},"
            + "\"leaders\":{\"termYears\":{\"min\":3,\"max\":5},\"agendaBonus\":1,"
            + "\"traits\":[{\"id\":\"ekonom\",\"bias\":{\"stabilitas\":2},"
            + "\"modifiers\":[{\"target\":\"farm\",\"multiplier\":1.05}]},"
            + "{\"id\":\"reformis\",\"delayScale\":0.5}],"
            + "\"agendas\":[{\"id\":\"turunkan_utang\",\"metric\":\"utang_terhadap_output\","
            + "\"direction\":-1,\"gain\":0.1}]}}";

        private readonly Dictionary<string, string> _files = new Dictionary<string, string>
        {
            { "stocks.json", "[{\"id\":\"pangan\",\"name\":\"Pangan\"},{\"id\":\"pekerja\",\"name\":\"Pekerja\"}]" },
            {
                "recipes.json",
                "[{\"id\":\"farm\",\"tier\":\"monthly\",\"inputs\":{},\"outputs\":{\"pangan\":1},"
                    + "\"requires\":{\"pekerja\":1}}]"
            },
            {
                "countries.json",
                "[{\"id\":\"one\",\"stocks\":{\"pangan\":5},\"capacity\":{\"farm\":2},"
                    + "\"arahNegara\":0.4,\"stability\":0.6,\"groups\":{\"grp\":1},\"provinces\":["
                    + "{\"id\":\"p1\",\"neighbours\":[\"p2\"]},{\"id\":\"p2\",\"neighbours\":[\"p1\"]}]}]"
            },
            { "finance.json", Finance },
            { "actors.json", Actors },
            {
                "world.json",
                "{\"harvestWeather\":{\"recipe\":\"farm\",\"min\":0.9,\"max\":1.1},\"population\":{"
                    + "\"populationStock\":\"pekerja\",\"foodStock\":\"pangan\",\"birthRate\":0.03,"
                    + "\"deathRate\":0.01,\"starvationRate\":0.2,\"transition\":{\"schoolingStock\":\"pangan\","
                    + "\"floor\":0.2,\"costOfLiving\":{\"half\":0.5,\"steepness\":2},"
                    + "\"schooling\":{\"half\":5,\"steepness\":1},\"prosperity\":{\"half\":2,\"steepness\":2}},"
                    + "\"needs\":[{\"stock\":\"pangan\",\"perCapita\":0.1}]},"
                    + "\"capitalScaling\":{\"stock\":\"pangan\",\"elasticity\":0.5},\"society\":"
                    + Society
                    + "}"
            },
        };

        public string Directory { get; } =
            Path.Combine(Path.GetTempPath(), "gs-" + System.Guid.NewGuid().ToString("N"));

        public ContentFixture With(string file, string text)
        {
            _files[file] = text;
            return this;
        }

        public ContentFixture Edit(string file, string old, string replacement)
        {
            if (!_files[file].Contains(old, System.StringComparison.Ordinal))
            {
                throw new System.ArgumentException("fixture text lacks " + old);
            }

            return With(file, _files[file].Replace(old, replacement, System.StringComparison.Ordinal));
        }

        public string Write()
        {
            System.IO.Directory.CreateDirectory(Directory);
            foreach (KeyValuePair<string, string> file in _files)
            {
                File.WriteAllText(Path.Combine(Directory, file.Key), file.Value);
            }

            return Directory;
        }
    }
}
