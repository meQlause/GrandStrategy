using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Context = GS.Actors.DiplomacyContext;
using Ids = System.Collections.Generic.IReadOnlyList<string>;
using OpList = System.Collections.Generic.List<GS.Core.EspionageOperationRule>;

namespace GS.Actors
{
    public static class EspionageCandidates
    {
        public static IReadOnlyList<Candidate> Build(Context context, Ids activeIds, double scale, double money)
        {
            DiplomacyContext checkedContext = context ?? throw new ArgumentNullException(nameof(context));
            Ids active = activeIds ?? throw new ArgumentNullException(nameof(activeIds));
            EspionageRules rules = checkedContext.Book.Espionage;
            if (!rules.IsActive)
            {
                return new List<Candidate> { Candidate.Keep };
            }

            OpList affordable = rules.Operations.Where(item => item.MoneyCost <= money).ToList();
            if (affordable.Count == 0)
            {
                return new List<Candidate> { Candidate.Keep };
            }

            return BuildMoves(checkedContext, active, affordable, scale);
        }

        private static List<Candidate> BuildMoves(Context context, Ids active, OpList operations, double scale)
        {
            var all = new List<Candidate> { Candidate.Keep };
            IEnumerable<string> targets = active
                .Where(id => IsEligibleTarget(context, id))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(id => context.Relations.Mean(context.SelfId, id))
                .ThenBy(id => id, StringComparer.Ordinal)
                .Take(context.Book.Espionage.MaxTargetsPerTurn);
            foreach (string targetId in targets)
            {
                foreach (EspionageOperationRule operation in operations)
                {
                    all.Add(Make(operation, targetId, scale));
                }
            }

            return all;
        }

        private static bool IsEligibleTarget(DiplomacyContext context, string targetId)
        {
            if (targetId == context.SelfId)
            {
                return false;
            }

            bool bilateral = context.Book.HasAlliance(context.SelfId, targetId);
            bool orgDefense = context.Book.Organizations.HasSharedDefense(context.SelfId, targetId);
            return !bilateral
                && !orgDefense
                && !context.Book.IsEspionageOnCooldown(context.SelfId, targetId, context.Year);
        }

        private static Candidate Make(EspionageOperationRule operation, string targetId, double costScale)
        {
            var move = new DiplomacyMove(DiplomacyMoveKind.RunEspionage, targetId, operation.OperationId);
            string subject = operation.OperationId + ":" + targetId;
            var label = new CandidateLabel(CandidateKind.Espionage, subject, 0.0, new List<LeverMove>());
            var edit = new PolicyEdit(new Dictionary<string, int>(), null).WithDiplomacy(move);
            return new Candidate(label, edit, operation.CapitalCost * costScale, 0);
        }
    }
}
