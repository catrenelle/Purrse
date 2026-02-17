using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetAllAsync(Guid userId);
    Task<List<CategoryTreeResponse>> GetTreeAsync(Guid userId);
    Task<CategoryResponse?> GetByIdAsync(Guid userId, Guid categoryId);
    Task<CategoryResponse> CreateAsync(Guid userId, CreateCategoryRequest request);
    Task<CategoryResponse> UpdateAsync(Guid userId, Guid categoryId, UpdateCategoryRequest request);
    Task DeleteAsync(Guid userId, Guid categoryId);
    Task SeedDefaultCategoriesAsync(Guid userId);
}
