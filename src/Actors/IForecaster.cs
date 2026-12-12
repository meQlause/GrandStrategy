using System.Collections.Generic;

namespace GS.Actors
{
    public interface IForecaster
    {
        IReadOnlyList<Outlook> Forecast(IReadOnlyList<Candidate> candidates);
    }
}
