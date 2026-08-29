using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Data;
using Dapper;
using InventoryApplication.Core.Data;
using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;

namespace InventoryApplication.Core.Services;

public class CategoryService : Repository, ICategoryService
{
    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Category>("SELECT * FROM categories")).ToList();
        });
    }

    public async Task<Category?> GetCategoryByIdAsync(int categoryId)
    {
        return await ExecuteAsync(async conn =>
        {
            return await conn.QueryFirstOrDefaultAsync<Category>(
                "SELECT * FROM categories WHERE CategoryID = @CategoryId",
                new { CategoryId = categoryId });
        });
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"INSERT INTO categories(CategoryName) VALUES(@CategoryName);
                        SELECT * FROM categories WHERE CategoryID = SCOPE_IDENTITY()";
            var created = await conn.QueryAsync<Category>(sql, new { CategoryName = category.CategoryName });
            return created.First();
        });
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync("UPDATE categories SET CategoryName=@CategoryName WHERE CategoryID=@CategoryID", new
            {
                category.CategoryName,
                category.CategoryID
            });
        });
        return await GetCategoryByIdAsync(category.CategoryID);
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync("DELETE FROM categories WHERE CategoryID = @CategoryId", new { CategoryId = categoryId });
        });
    }
}