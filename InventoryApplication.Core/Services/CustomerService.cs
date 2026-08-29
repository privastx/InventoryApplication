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

public class CustomerService : Repository, ICustomerService
{
    public async Task<List<Customer>> GetCustomersAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Customer>("SELECT * FROM customers")).ToList();
        });
    }

    public async Task<List<Customer>> GetCustomersByNameAsync(string search)
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<Customer>(
                "SELECT * FROM customers WHERE FirstName LIKE @Search",
                new { Search = $"%{search}%" })).ToList();
        });
    }

    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
        return await ExecuteAsync(async conn =>
        {
            return await conn.QueryFirstOrDefaultAsync<Customer>(
                "SELECT * FROM customers WHERE CustomerID = @CustomerId",
                new { CustomerId = customerId });
        });
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"INSERT INTO customers(FirstName, LastName, Phone, Email, City, Address, Balance) 
                        VALUES(@FirstName, @LastName, @Phone, @Email, @City, @Address, @Balance);
                        SELECT * FROM customers WHERE CustomerID = SCOPE_IDENTITY()";
            var created = await conn.QueryAsync<Customer>(sql, new
            {
                customer.FirstName,
                customer.LastName,
                customer.Phone,
                customer.Email,
                customer.City,
                customer.Address,
                customer.Balance
            });
            return created.First();
        });
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync(@"UPDATE customers SET FirstName=@FirstName, LastName=@LastName, 
                        Phone=@Phone, Email=@Email, City=@City, Address=@Address, Balance=@Balance 
                        WHERE CustomerID=@CustomerID", new
            {
                customer.FirstName,
                customer.LastName,
                customer.Phone,
                customer.Email,
                customer.City,
                customer.Address,
                customer.Balance,
                customer.CustomerID
            });
        });
        return await GetCustomerByIdAsync(customer.CustomerID);
    }

    public async Task DeleteCustomerAsync(int customerId)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync("DELETE FROM customers WHERE CustomerID = @CustomerId", new { CustomerId = customerId });
        });
    }
}