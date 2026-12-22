using System;
using System.Collections.Generic;
using System.Globalization;
using GS.Core;

namespace GS.Sim
{
    public static class CalendarText
    {
        public static int WeekOfYear(long week) => (int)(week % TickScheduler.WeeksPerYear) + 1;

        public static string Format(string pattern, IReadOnlyList<string> months, long week)
        {
            IReadOnlyList<string> names = months ?? throw new ArgumentNullException(nameof(months));
            int monthNumber = TickScheduler.MonthOfYear(week);
            string month =
                names.Count == TickScheduler.MonthsPerYear
                    ? names[monthNumber - 1]
                    : monthNumber.ToString(CultureInfo.InvariantCulture);
            int year = TickScheduler.StartYear + (int)(week / TickScheduler.WeeksPerYear);
            return string.Format(CultureInfo.InvariantCulture, pattern, WeekOfYear(week), month, year);
        }
    }
}
