using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Data;
using System.Data.SqlClient;

namespace InventoryApplication.Core.Data;

public abstract class Repository
{
    protected async Task<T> ExecuteAsync<T>(Func<IDbConnection, Task<T>> func, CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(DatabaseContext.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        try
        {
            return await func(connection);
        }
        finally
        {
            connection.Close();
        }
    }

    protected async Task ExecuteAsync(Func<IDbConnection, Task> func, CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(DatabaseContext.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        try
        {
            await func(connection);
        }
        finally
        {
            connection.Close();
        }
    }

    protected T Execute<T>(Func<IDbConnection, T> func)
    {
        var connection = new SqlConnection(DatabaseContext.ConnectionString);
        connection.Open();
        try
        {
            return func(connection);
        }
        finally
        {
            connection.Close();
        }
    }

    protected void Execute(Action<IDbConnection> func)
    {
        var connection = new SqlConnection(DatabaseContext.ConnectionString);
        connection.Open();
        try
        {
            func(connection);
        }
        finally
        {
            connection.Close();
        }
    }
}