using Purrse.Core.Enums;
using Purrse.Core.Models;

namespace Purrse.Data.Seeds;

public static class CategorySeeder
{
    public static List<Category> GetDefaultCategories(Guid userId)
    {
        var categories = new List<Category>();
        int sort = 0;

        // Income categories
        AddCategory(categories, userId, "Income", CategoryType.Income, null, ref sort, true,
            new[] { "Salary", "Bonus", "Interest Income", "Dividend Income", "Rental Income", "Freelance Income", "Gift Received", "Refund", "Other Income" });

        // Expense categories
        AddCategory(categories, userId, "Housing", CategoryType.Expense, null, ref sort, true,
            new[] { "Mortgage Payment", "Rent", "Property Tax", "Home Insurance", "HOA Fees", "Home Maintenance", "Home Improvement" });

        AddCategory(categories, userId, "Utilities", CategoryType.Expense, null, ref sort, true,
            new[] { "Electric", "Gas", "Water & Sewer", "Trash", "Internet", "Phone", "Cable/Streaming" });

        AddCategory(categories, userId, "Food", CategoryType.Expense, null, ref sort, true,
            new[] { "Groceries", "Restaurants", "Fast Food", "Coffee Shops" });

        AddCategory(categories, userId, "Transportation", CategoryType.Expense, null, ref sort, true,
            new[] { "Auto Payment", "Auto Insurance", "Fuel", "Parking", "Public Transit", "Auto Maintenance", "Registration & Fees", "Tolls" });

        AddCategory(categories, userId, "Healthcare", CategoryType.Expense, null, ref sort, true,
            new[] { "Health Insurance", "Doctor", "Dentist", "Pharmacy", "Vision", "Hospital" });

        AddCategory(categories, userId, "Personal", CategoryType.Expense, null, ref sort, true,
            new[] { "Clothing", "Personal Care", "Hair & Beauty", "Gym & Fitness", "Education", "Books", "Subscriptions" });

        AddCategory(categories, userId, "Entertainment", CategoryType.Expense, null, ref sort, true,
            new[] { "Movies & Shows", "Music", "Games", "Hobbies", "Sports", "Vacations" });

        AddCategory(categories, userId, "Financial", CategoryType.Expense, null, ref sort, true,
            new[] { "Bank Fees", "Credit Card Interest", "Loan Interest", "Late Fees", "ATM Fees" });

        AddCategory(categories, userId, "Insurance", CategoryType.Expense, null, ref sort, true,
            new[] { "Life Insurance", "Disability Insurance", "Umbrella Insurance" });

        AddCategory(categories, userId, "Taxes", CategoryType.Expense, null, ref sort, true,
            new[] { "Federal Tax", "State Tax", "Local Tax", "Social Security", "Medicare" });

        AddCategory(categories, userId, "Gifts & Donations", CategoryType.Expense, null, ref sort, true,
            new[] { "Charity", "Gifts Given", "Religious" });

        AddCategory(categories, userId, "Pets", CategoryType.Expense, null, ref sort, true,
            new[] { "Pet Food", "Veterinary", "Pet Supplies" });

        AddCategory(categories, userId, "Children", CategoryType.Expense, null, ref sort, true,
            new[] { "Child Care", "School Expenses", "Allowance", "Activities" });

        AddCategory(categories, userId, "Miscellaneous", CategoryType.Expense, null, ref sort, true,
            new[] { "Other Expense", "Cash & ATM" });

        // Transfer categories
        AddCategory(categories, userId, "Transfer", CategoryType.Transfer, null, ref sort, true,
            new[] { "Account Transfer", "Credit Card Payment", "Loan Payment", "Investment Contribution" });

        return categories;
    }

    private static void AddCategory(List<Category> categories, Guid userId, string parentName,
        CategoryType type, Guid? grandParentId, ref int sort, bool isSystem, string[]? children)
    {
        var parentId = Guid.NewGuid();
        categories.Add(new Category
        {
            Id = parentId,
            UserId = userId,
            Name = parentName,
            Type = type,
            ParentId = grandParentId,
            SortOrder = sort++,
            IsSystem = isSystem,
            IsActive = true
        });

        if (children == null) return;

        foreach (var child in children)
        {
            categories.Add(new Category
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = child,
                Type = type,
                ParentId = parentId,
                SortOrder = sort++,
                IsSystem = isSystem,
                IsActive = true
            });
        }
    }
}
