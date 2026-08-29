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

public class InventoryService : Repository, IInventoryService
{
    public async Task<List<Product>> GetProductsAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Product>("SELECT * FROM products")).ToList();
        });
    }

    public async Task<List<Product>> GetProductsByNameAsync(string search)
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Product>(
                "SELECT * FROM products WHERE ProductName LIKE @Search",
                new { Search = $"%{search}%" })).ToList();
        });
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        return await ExecuteAsync(async conn =>
        {
            return await conn.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM products WHERE ProductID = @ProductId",
                new { ProductId = productId });
        });
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"INSERT INTO products(ProductName, ProductPrice, ProductQuantity, CategoryName) 
                        VALUES(@ProductName, @ProductPrice, @ProductQuantity, @CategoryName);
                        SELECT * FROM products WHERE ProductID = SCOPE_IDENTITY()";
            var created = await conn.QueryAsync<Product>(sql, new
            {
                product.ProductName,
                product.ProductPrice,
                product.ProductQuantity,
                product.CategoryName
            });
            return created.First();
        });
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync(@"UPDATE products SET ProductName=@ProductName, 
                        ProductPrice=@ProductPrice, ProductQuantity=@ProductQuantity, 
                        CategoryName=@CategoryName WHERE ProductID=@ProductID", new
            {
                product.ProductName,
                product.ProductPrice,
                product.ProductQuantity,
                product.CategoryName,
                product.ProductID
            });
        });
        return await GetProductByIdAsync(product.ProductID);
    }

    public async Task DeleteProductAsync(int productId)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync("DELETE FROM products WHERE ProductID = @ProductId", new { ProductId = productId });
        });
    }
}