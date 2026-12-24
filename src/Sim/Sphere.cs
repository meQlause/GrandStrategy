using System.Linq;
using GS.Core;
using GS.War;

namespace GS.Sim
{
    internal static class Sphere
    {
        public static double Share(WarField field, string countryId)
        {
            double scale = field.Countries.TryGetValue(countryId, out Country? self) ? self.Scale : 0.0;
            double own = HomeScale.Land(field.Map, field.Countries, countryId);
            double swayed = field
                .Book.BeatenBy(countryId, field.Year)
                .Sum(id => HomeScale.Land(field.Map, field.Countries, id));
            double reach = own + (swayed * field.Rules.Settlement.Influence);
            return scale > 0.0 ? reach / scale : reach;
        }
    }
}
