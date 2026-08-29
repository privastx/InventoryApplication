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

public class OrderService : Repository, IOrderService
{
    private readonly ISalesService _salesService;

    public OrderService(ISalesService salesService)
    {
        _salesService = salesService;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Order>("SELECT * FROM orders")).ToList();
        });
    }

    public async Task<Order?> GetOrderByIdAsync(int orderId)
    {
        return await ExecuteAsync(async conn =>
        {
            return await conn.QueryFirstOrDefaultAsync<Order>(
                "SELECT * FROM orders WHERE OrderID = @OrderId",
                new { OrderId = orderId });
        });
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"INSERT INTO orders(CustomerID, OrderDate, TotalAmount) 
                        VALUES(@CustomerID, @OrderDate, @TotalAmount);
                        SELECT * FROM orders WHERE OrderID = SCOPE_IDENTITY()";
            var created = await conn.QueryAsync<Order>(sql, new
            {
                order.CustomerID,
                order.OrderDate,
                order.TotalAmount
            });
            return created.First();
        });
    }

    public async Task<List<Sale>> GetOrderDetailsAsync(int orderId)
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Sale>(
                "SELECT * FROM sales WHERE OrderID = @OrderId",
                new { OrderId = orderId })).ToList();
        });
    }
}