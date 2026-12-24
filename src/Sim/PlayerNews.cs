using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    internal static class PlayerNews
    {
        private const char Mark = ':';

        public static HashSet<string> Read(Simulation world, IReadOnlyCollection<string> kinds)
        {
            string? player = world.PlayerCountryId;
            IEnumerable<string> found = player == null ? Enumerable.Empty<string>() : All(world, player);
            return found.Where(item => kinds.Any(kind => item.StartsWith(kind, StringComparison.Ordinal))).ToHashSet();
        }

        private static IEnumerable<string> All(Simulation world, string player)
        {
            PlayerChoices choices = world.Choices;
            var fronts = world.Fronts.Where(front => front.Involves(player));
            return Tagged(NewsKinds.Event, choices.PendingEvents().Select(item => item.InstanceId))
                .Concat(Tagged(NewsKinds.Peace, choices.PeaceOffers(player).Select(offer => offer.ProposerId)))
                .Concat(Tagged(NewsKinds.Pact, world.PendingDiplomacyOffers(player).Select(offer => offer.OfferId)))
                .Concat(Tagged(NewsKinds.War, fronts.Select(front => front.Other(player))))
                .Concat(Tagged(NewsKinds.Crisis, choices.CrisisOptions(player).Take(1).Select(_ => player)));
        }

        private static IEnumerable<string> Tagged(string kind, IEnumerable<string> ids) =>
            ids.Select(id => kind + Mark + id);
    }
}
