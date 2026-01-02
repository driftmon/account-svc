using System.Data;
using System.Text.Json;
using AccountSvc.Models;
using Dapper;
using Microsoft.Data.Sqlite;

namespace AccountSvc.Services;

public class AccountService : IAccountService
{
    private readonly string _connectionString;

    public AccountService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? "Data Source=account.db";
    }

    private IDbConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    public async Task<Account?> GetAccountByNameAsync(string accountName)
    {
        using var connection = CreateConnection();
        var sql = "SELECT * FROM Accounts WHERE AccountName = @AccountName COLLATE NOCASE";
        var entity = await connection.QuerySingleOrDefaultAsync<AccountEntity>(sql, new { AccountName = accountName });
        return entity?.ToModel();
    }

    public async Task<Account?> GetAccountByIdAsync(Guid accountId)
    {
        using var connection = CreateConnection();
        var sql = "SELECT * FROM Accounts WHERE AccountId = @AccountId";
        var entity = await connection.QuerySingleOrDefaultAsync<AccountEntity>(sql, new { AccountId = accountId });
        return entity?.ToModel();
    }

    public async Task<Account> CreateAccountAsync(Account account)
    {
        using var connection = CreateConnection();
        var sql = @"
            INSERT INTO Accounts (AccountId, AccountName, Email, DisplayName, Roles, CreatedAt, ModifiedAt)
            VALUES (@AccountId, @AccountName, @Email, @DisplayName, @Roles, @CreatedAt, @ModifiedAt)";

        var entity = new AccountEntity(account);
        await connection.ExecuteAsync(sql, entity);
        return account;
    }

    public async Task<bool> UpdateAccountAsync(Account account)
    {
        using var connection = CreateConnection();
        var sql = @"
            UPDATE Accounts 
            SET Email = @Email, 
                DisplayName = @DisplayName, 
                Roles = @Roles, 
                ModifiedAt = @ModifiedAt
            WHERE AccountId = @AccountId";

        var entity = new AccountEntity(account);
        var rows = await connection.ExecuteAsync(sql, entity);
        return rows > 0;
    }

    // Internal DTO to match database schema and handle JSON serialization
    private class AccountEntity
    {
        public string AccountId { get; set; }
        public required string AccountName { get; set; }
        public required string Email { get; set; }
        public string? DisplayName { get; set; }
        public string Roles { get; set; } = "[]";
        public string CreatedAt { get; set; } // SQLite stores DateTime as string usually too
        public string? ModifiedAt { get; set; }

        public AccountEntity() { }

        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public AccountEntity(Account account)
        {
            AccountId = account.AccountId.ToString();
            AccountName = account.AccountName;
            Email = account.Email;
            DisplayName = account.DisplayName;
            Roles = JsonSerializer.Serialize(account.Roles);
            CreatedAt = account.CreatedAt.ToString("O");
            ModifiedAt = account.ModifiedAt?.ToString("O");
        }

        public Account ToModel()
        {
            return new Account
            {
                AccountId = Guid.Parse(AccountId),
                AccountName = AccountName,
                Email = Email,
                DisplayName = DisplayName,
                Roles = JsonSerializer.Deserialize<List<string>>(Roles) ?? new(),
                CreatedAt = DateTime.Parse(CreatedAt),
                ModifiedAt = ModifiedAt != null ? DateTime.Parse(ModifiedAt) : null
            };
        }
    }
}
