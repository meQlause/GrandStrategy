using System;
using InitialList = System.Collections.Generic.IReadOnlyList<GS.Core.InitialOrganizationRule>;
using TypeList = System.Collections.Generic.IReadOnlyList<GS.Core.OrganizationTypeRule>;

namespace GS.Core
{
    public sealed class OrganizationRules
    {
        public OrganizationRules(int maxTotal, int maxPerCountry, int actionCooldownYears, TypeList types)
        {
            MaxTotal = maxTotal;
            MaxPerCountry = maxPerCountry;
            ActionCooldownYears = actionCooldownYears;
            Types = types ?? throw new ArgumentNullException(nameof(types));
        }

        public static OrganizationRules None { get; } =
            new OrganizationRules(0, 0, 0, Array.Empty<OrganizationTypeRule>());

        public int MaxTotal { get; }

        public int MaxPerCountry { get; }

        public int ActionCooldownYears { get; }

        public TypeList Types { get; }

        public ProceduralNamingRules ProceduralNaming { get; private set; } = ProceduralNamingRules.None;

        public InitialList Initial { get; private set; } = Array.Empty<InitialOrganizationRule>();

        public DiplomacyOverstretchRules Overstretch { get; private set; } = DiplomacyOverstretchRules.None;

        public bool IsActive => MaxTotal > 0 && MaxPerCountry > 0 && Types.Count > 0;

        public OrganizationRules WithNaming(ProceduralNamingRules naming)
        {
            ProceduralNamingRules checkedNaming = naming ?? throw new ArgumentNullException(nameof(naming));
            return new OrganizationRules(MaxTotal, MaxPerCountry, ActionCooldownYears, Types)
            {
                ProceduralNaming = checkedNaming,
                Initial = Initial,
                Overstretch = Overstretch,
            };
        }

        public OrganizationRules WithInitial(InitialList initial)
        {
            InitialList checkedInitial = initial ?? throw new ArgumentNullException(nameof(initial));
            return new OrganizationRules(MaxTotal, MaxPerCountry, ActionCooldownYears, Types)
            {
                ProceduralNaming = ProceduralNaming,
                Initial = checkedInitial,
                Overstretch = Overstretch,
            };
        }

        public OrganizationRules WithOverstretch(DiplomacyOverstretchRules overstretch)
        {
            return new OrganizationRules(MaxTotal, MaxPerCountry, ActionCooldownYears, Types)
            {
                ProceduralNaming = ProceduralNaming,
                Initial = Initial,
                Overstretch = overstretch ?? DiplomacyOverstretchRules.None,
            };
        }

        public OrganizationTypeRule? TypeOf(string typeId)
        {
            for (int index = 0; index < Types.Count; index++)
            {
                if (Types[index].TypeId == typeId)
                {
                    return Types[index];
                }
            }

            return null;
        }
    }
}
