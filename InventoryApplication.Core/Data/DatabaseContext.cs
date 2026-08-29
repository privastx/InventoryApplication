using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace InventoryApplication.Core.Data;

public static class DatabaseContext
{
    private static readonly IConfiguration _configuration;

    static DatabaseContext()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        
        _configuration = builder.Build();
    }

    public static string ConnectionString => _configuration.GetConnectionString("connString") 
        ?? throw new InvalidOperationException("Connection string 'connString' not found in appsettings.json.");
}
