using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public IReadOnlyList<Organization> Organizations => _models.Diplomacy.Book.Organizations.All;

        public OrganizationRules OrganizationRules => _models.Diplomacy.Book.Organizations.Rules;

        public IReadOnlyList<string> ReadIntegrationPolicies() =>
            _content.ProvinceFocus?.Life.IntegrationPolicies.Keys.ToList() ?? new List<string>();

        public IReadOnlyList<string> ReadFocusRecipes() =>
            _content.ProvinceFocus?.Recipes.Keys.ToList() ?? new List<string>();

        public IReadOnlyList<DirectionChoice> ResearchDirections(string countryId) =>
            _models.Research?.Directions(countryId) ?? new List<DirectionChoice>();
    }
}
