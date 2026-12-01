namespace Matrimony.Identity.DTOs.Requests;

public sealed record RegisterRequest(string? DisplayName, string Identifier, string Password, bool AcceptTerms);
