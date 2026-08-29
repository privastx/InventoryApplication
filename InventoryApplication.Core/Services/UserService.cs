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

public class UserService : Repository, IUserService
{
    public async Task<List<User>> GetUsersAsync()
    {
        return await ExecuteAsync(async conn =>
        {
            return (await conn.QueryAsync<User>(
                "SELECT DISTINCT UserID, LoginName, FirstName, LastName FROM [dbo].[Users]")).ToList();
        });
    }

    public async Task<string> LoginAsync(string loginName, string password)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"EXEC dbo.uspLogin @pLoginName, @pPassword, @responseMessage OUTPUT";
            var parameters = new DynamicParameters();
            parameters.Add("@pLoginName", loginName);
            parameters.Add("@pPassword", password);
            parameters.Add("@responseMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);
            
            await conn.ExecuteAsync(sql, parameters);
            return parameters.Get<string>("@responseMessage") ?? "Login failed";
        });
    }

    public async Task<string> CreateUserAsync(string loginName, string password, string firstName, string lastName)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"EXEC dbo.uspAddUser @pLogin, @pPassword, @pFirstName, @pLastName, @responseMessage OUTPUT";
            var parameters = new DynamicParameters();
            parameters.Add("@pLogin", loginName);
            parameters.Add("@pPassword", password);
            parameters.Add("@pFirstName", firstName);
            parameters.Add("@pLastName", lastName);
            parameters.Add("@responseMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);
            
            await conn.ExecuteAsync(sql, parameters);
            return parameters.Get<string>("@responseMessage") ?? "User created";
        });
    }

    public async Task UpdateUserInfoAsync(int userId, string loginName, string firstName, string lastName)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync(@"UPDATE [dbo].[Users] SET LoginName=@LoginName, 
                        FirstName=@FirstName, LastName=@LastName WHERE UserID=@UserID", new
            {
                LoginName = loginName,
                FirstName = firstName,
                LastName = lastName,
                UserID = userId
            });
        });
    }

    public async Task<string> UpdateUserPasswordAsync(int userId, string password)
    {
        return await ExecuteAsync(async conn =>
        {
            var sql = @"EXEC dbo.uspUpdateUser @pUserID, @pPassword, @responseMessage OUTPUT";
            var parameters = new DynamicParameters();
            parameters.Add("@pUserID", userId);
            parameters.Add("@pPassword", password);
            parameters.Add("@responseMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 250);
            
            await conn.ExecuteAsync(sql, parameters);
            return parameters.Get<string>("@responseMessage") ?? "Password updated";
        });
    }

    public async Task DeleteUserAsync(int userId)
    {
        await ExecuteAsync(async conn =>
        {
            await conn.ExecuteAsync("DELETE FROM [dbo].[Users] WHERE UserID = @UserID", new { UserID = userId });
        });
    }
}
