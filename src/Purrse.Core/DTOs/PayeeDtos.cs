namespace Purrse.Core.DTOs;

public record CreatePayeeRequest(string Name, Guid? DefaultCategoryId, List<string>? Aliases);
public record UpdatePayeeRequest(string Name, Guid? DefaultCategoryId, bool IsActive);

public record PayeeAliasResponse(Guid Id, string Alias);

public record PayeeResponse(
    Guid Id,
    string Name,
    Guid? DefaultCategoryId,
    string? DefaultCategoryName,
    bool IsActive,
    List<PayeeAliasResponse> Aliases
);

public record CreatePayeeAliasRequest(string Alias);
