using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using InventoryApplication.Core.Models;

namespace InventoryApplication.Core.Services;

public interface IUserService
{
    Task<List<User>> GetUsersAsync();
    Task<string> LoginAsync(string loginName, string password);
    Task<string> CreateUserAsync(string loginName, string password, string firstName, string lastName);
    Task UpdateUserInfoAsync(int userId, string loginName, string firstName, string lastName);
    Task<string> UpdateUserPasswordAsync(int userId, string password);
    Task DeleteUserAsync(int userId);
}