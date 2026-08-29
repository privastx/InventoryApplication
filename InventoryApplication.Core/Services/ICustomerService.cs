using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using InventoryApplication.Core.Models;

namespace InventoryApplication.Core.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetCustomersAsync();
    Task<List<Customer>> GetCustomersByNameAsync(string search);
    Task<Customer?> GetCustomerByIdAsync(int customerId);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(Customer customer);
    Task DeleteCustomerAsync(int customerId);
}