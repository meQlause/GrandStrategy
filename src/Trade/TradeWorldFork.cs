using System;
using GS.Core;

namespace GS.Trade
{
    public sealed partial class TradeWorld
    {
        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _prices = forks.Copy(_prices);
            _month = forks.CopyEach(_month, forks.Fork);
            _year = forks.CopyEach(_year, forks.Fork);
            _last = forks.CopyEach(_last, forks.Fork);
            _context = forks.Fork(_context);
            _market = forks.Fork(_market);
            _exchange = forks.Fork(_exchange);
            _reading = forks.Fork(_reading);
            _partners = forks.Fork(_partners);
        }
    }
}
