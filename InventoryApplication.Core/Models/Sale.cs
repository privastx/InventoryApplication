using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
namespace InventoryApplication.Core.Models;

public class Sale
{
    public int SaleID { get; set; }
    public int OrderID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}