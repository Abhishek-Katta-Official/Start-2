using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Rules;

public static class RelationshipRules
{
    public static MemberRelationshipType Reciprocal(MemberRelationshipType type) => type switch
    {
        MemberRelationshipType.Parent => MemberRelationshipType.Child,
        MemberRelationshipType.Child => MemberRelationshipType.Parent,
        MemberRelationshipType.Guardian => MemberRelationshipType.Other,
        _ => type
    };

    public static ManagerRelationship ManagerFor(ProfileFor profileFor) => profileFor switch
    {
        ProfileFor.Myself => ManagerRelationship.Self,
        ProfileFor.Son or ProfileFor.Daughter => ManagerRelationship.Parent,
        ProfileFor.Client => ManagerRelationship.Representative,
        _ => ManagerRelationship.Other
    };

    public static MemberType MemberTypeFor(ProfileFor profileFor) => profileFor switch
    {
        ProfileFor.Myself => MemberType.Individual,
        ProfileFor.Client => MemberType.BureauCreated,
        _ => MemberType.FamilyManaged
    };
}
