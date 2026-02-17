using Microsoft.EntityFrameworkCore;
using Purrse.Core.DTOs;
using Purrse.Core.Interfaces.Services;
using Purrse.Core.Models;
using Purrse.Data;
using Purrse.Data.Seeds;

namespace Purrse.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly PurrseDbContext _db;

    public CategoryService(PurrseDbContext db)
    {
        _db = db;
    }

    public async Task<List<CategoryResponse>> GetAllAsync(Guid userId)
    {
        return await _db.Categories
            .Include(c => c.Parent)
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Type, c.ParentId, c.Parent != null ? c.Parent.Name : null, c.SortOrder, c.IsSystem, c.IsActive))
            .ToListAsync();
    }

    public async Task<List<CategoryTreeResponse>> GetTreeAsync(Guid userId)
    {
        var categories = await _db.Categories
            .Where(c => c.UserId == userId && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return BuildTree(categories, null);
    }

    public async Task<CategoryResponse?> GetByIdAsync(Guid userId, Guid categoryId)
    {
        var c = await _db.Categories.Include(c => c.Parent)
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId);
        return c == null ? null : new CategoryResponse(c.Id, c.Name, c.Type, c.ParentId, c.Parent?.Name, c.SortOrder, c.IsSystem, c.IsActive);
    }

    public async Task<CategoryResponse> CreateAsync(Guid userId, CreateCategoryRequest request)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name,
            Type = request.Type,
            ParentId = request.ParentId,
            SortOrder = await _db.Categories.CountAsync(c => c.UserId == userId)
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return new CategoryResponse(category.Id, category.Name, category.Type, category.ParentId, null, category.SortOrder, false, true);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid userId, Guid categoryId, UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId)
            ?? throw new KeyNotFoundException("Category not found");

        category.Name = request.Name;
        category.ParentId = request.ParentId;
        category.SortOrder = request.SortOrder;
        category.IsActive = request.IsActive;
        await _db.SaveChangesAsync();

        return new CategoryResponse(category.Id, category.Name, category.Type, category.ParentId, null, category.SortOrder, category.IsSystem, category.IsActive);
    }

    public async Task DeleteAsync(Guid userId, Guid categoryId)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId && !c.IsSystem)
            ?? throw new KeyNotFoundException("Category not found or is a system category");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }

    public async Task SeedDefaultCategoriesAsync(Guid userId)
    {
        if (await _db.Categories.AnyAsync(c => c.UserId == userId))
            return;

        var categories = CategorySeeder.GetDefaultCategories(userId);
        _db.Categories.AddRange(categories);
        await _db.SaveChangesAsync();
    }

    private static List<CategoryTreeResponse> BuildTree(List<Category> all, Guid? parentId)
    {
        return all.Where(c => c.ParentId == parentId)
            .Select(c => new CategoryTreeResponse(
                c.Id, c.Name, c.Type, c.SortOrder, c.IsSystem, c.IsActive,
                BuildTree(all, c.Id)))
            .ToList();
    }
}
