using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class AiColumns
    {
        public const string Header = "ai_level,tingkat_otomasi,ai_program,social_ubi";

        public static IEnumerable<string> Cells(AiReading state)
        {
            yield return state.AiLevel.ToString(CultureInfo.InvariantCulture);
            yield return state.AutomationLevel.ToString("F4", CultureInfo.InvariantCulture);
            yield return state.ProgramLevel;
            yield return state.UbiLevel;
        }
    }
}
