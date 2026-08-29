using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using InventoryApplication.Core.Models;

namespace InventoryApplication.Core.Services;

public interface ISalesService
{
    Task<List<Sale>> GetSalesAsync();
    Task<List<Sale>> GetSalesByOrderIdAsync(int orderId);
    Task<List<Sale>> GetSalesByProductAsync(string productName);
    Task<List<Sale>> GetSalesHistoryAsync(int productId, int days);
    Task CreateSalesFromOrderAsync(int orderId, List<Sale> sales);
    Task UpdateProductQuantityAsync(int productId, int quantity);
}