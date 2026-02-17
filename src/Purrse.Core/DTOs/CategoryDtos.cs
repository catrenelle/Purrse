using Purrse.Core.Enums;

namespace Purrse.Core.DTOs;

public record CreateCategoryRequest(string Name, CategoryType Type, Guid? ParentId);
public record UpdateCategoryRequest(string Name, Guid? ParentId, int SortOrder, bool IsActive);

public record CategoryResponse(
    Guid Id,
    string Name,
    CategoryType Type,
    Guid? ParentId,
    string? ParentName,
    int SortOrder,
    bool IsSystem,
    bool IsActive
);

public record CategoryTreeResponse(
    Guid Id,
    string Name,
    CategoryType Type,
    int SortOrder,
    bool IsSystem,
    bool IsActive,
    List<CategoryTreeResponse> Children
);
