using System;
using System.Threading.Tasks;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ModelSet
    {
        protected override void Rewire(ForkMap map)
        {
            _countries = map.Copy(_countries, list => list.ConvertAll(item => map.Fork(item)));
            _byId = map.CopyEach(_byId, map.Fork);
            Threads = SpareThreads();
            Society = map.Fork(Society);
            Finance = map.Fork(Finance);
            Runner = map.Fork(Runner);
            Trade = map.Fork(Trade);
            Diplomacy = map.Fork(Diplomacy);
            War = map.Fork(War);
            Climate = map.Fork(Climate);
            Arrears = map.Fork(Arrears);
            Growth = map.Fork(Growth);
            Land = map.Fork(Land);
            Dollars = map.Fork(Dollars);
            Depletion = map.Fork(Depletion);
            Research = map.Fork(Research);
            Focus = map.Fork(Focus);
            if (Focus != null)
            {
                ConnectFocus(Focus);
            }
        }

        private static ParallelOptions SpareThreads() =>
            new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) };
    }
}
