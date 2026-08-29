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

public class SalesService : Repository, ISalesService
{
    public async Task<List<Sale>> GetSalesAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Sale>("SELECT * FROM sales")).ToList();
        });
    }

    public async Task<List<Sale>> GetSalesByOrderIdAsync(int orderId)
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Sale>(
                "SELECT * FROM sales WHERE OrderID = @OrderId",
                new { OrderId = orderId })).ToList();
        });
    }

    public async Task<List<Sale>> GetSalesByProductAsync(string productName)
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Sale>(
                "SELECT * FROM sales WHERE ProductName LIKE @ProductName",
                new { ProductName = $"%{productName}%" })).ToList();
        });
    }

    public async Task<List<Sale>> GetSalesHistoryAsync(int productId, int days)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"SELECT s.* FROM sales s
                        JOIN orders o ON s.OrderID = o.OrderID
                        WHERE o.OrderID IN (
                            SELECT p.ProductID FROM products p WHERE p.ProductID = @ProductId
                        )
                        AND o.OrderDate >= DATEADD(day, -@Days, GETDATE())";
            return (await conn.QueryAsync<Sale>(sql, new { ProductId = productId, Days = days })).ToList();
        });
    }

    public async Task CreateSalesFromOrderAsync(int orderId, List<Sale> sales)
    {
        await ExecuteAsync(async conn =>
        {
            var sql = @"INSERT INTO sales(OrderID, FirstName, ProductName, Quantity, TotalPrice) 
                        VALUES(@OrderID, @FirstName, @ProductName, @Quantity, @TotalPrice)";
            foreach (var sale in sales)
            {
                await conn.ExecuteAsync(sql, new
                {
                    OrderId = orderId,
                    sale.FirstName,
                    sale.ProductName,
                    sale.Quantity,
                    sale.TotalPrice
                });
            }
        });
    }

    public async Task UpdateProductQuantityAsync(int productId, int quantity)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync(
                "UPDATE products SET ProductQuantity = @Quantity WHERE ProductID = @ProductId",
                new { Quantity = quantity, ProductId = productId });
        });
    }
}