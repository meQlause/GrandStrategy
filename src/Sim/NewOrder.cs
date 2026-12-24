using System.Linq;
using GS.Core;
using GS.Data;

namespace GS.Sim
{
    internal static class NewOrder
    {
        public static void Install(ModelSet models, Country country)
        {
            RevoltRules rules = models.Content.Collapse!.Revolt;
            string id = country.CountryId;
            models.Arrears.Set(id, 0.0);
            country.Modifiers.RemoveSource(CollapseEffects.Source);
            models.Finance.Relieve(id, new DebtRelief(1.0, rules.NewOrderTrust));
            models.Society.ResetStability(id, rules.NewOrderStability);
            models.Focus?.Life.ClearSeparatism(models.War.Map.OwnedBy(id).ToList());
        }
    }
}
