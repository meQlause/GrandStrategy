using System;
using GS.Core;
using RegisterAction = System.Action<GS.Core.Country, string, GS.Data.SecessionRules>;

namespace GS.Sim
{
    internal sealed partial class SecessionStep
    {
        public void Connect(RegisterAction register, Action<string> onRevive)
        {
            _breakaway.Connect(register, onRevive);
            _civilWar.Connect(register);
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _breakaway = map.Fork(_breakaway);
            _civilWar = map.Fork(_civilWar);
            _lastYear = map.Copy(_lastYear);
        }
    }
}
