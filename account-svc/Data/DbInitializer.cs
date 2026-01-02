using AccountSvc.Models;
using Dapper;
using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace AccountSvc.Data;

public class DbInitializer
{
    private readonly string _connectionString;

    public DbInitializer(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? "Data Source=account.db";
    }

    public async Task InitializeAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"
            CREATE TABLE IF NOT EXISTS Accounts (
                AccountId TEXT PRIMARY KEY,
                AccountName TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Email TEXT NOT NULL,
                DisplayName TEXT,
                Roles TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                ModifiedAt TEXT
            );";

        await connection.ExecuteAsync(sql);

        // Seed Admin User
        var adminExists = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Accounts WHERE AccountName = 'admin'");
        if (adminExists == 0)
        {
            var admin = new Account
            {
                AccountId = Guid.CreateVersion7(),
                AccountName = "admin",
                Email = "admin@example.com",
                DisplayName = "System Admin",
                Roles = new List<string> { "Admin" },
                CreatedAt = DateTime.UtcNow
            };

            // We can't use AccountService here easily without circular dep or instantiating it, so just raw SQL
            // Or use the simplified entity logic
            var insertSql = @"
                INSERT INTO Accounts (AccountId, AccountName, Email, DisplayName, Roles, CreatedAt, ModifiedAt)
                VALUES (@AccountId, @AccountName, @Email, @DisplayName, @Roles, @CreatedAt, @ModifiedAt)";

            // Serialize roles
            var rolesJson = System.Text.Json.JsonSerializer.Serialize(admin.Roles);

            await connection.ExecuteAsync(insertSql, new
            {
                admin.AccountId,
                admin.AccountName,
                admin.Email,
                admin.DisplayName,
                Roles = rolesJson,
                admin.CreatedAt,
                ModifiedAt = (DateTime?)null
            });
        }
    }
}
