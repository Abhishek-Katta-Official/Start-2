namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed record TransferPeople(IReadOnlyDictionary<Guid, string> Names, IReadOnlyDictionary<Guid, string> Branches);
