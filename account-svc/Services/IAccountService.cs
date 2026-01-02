using AccountSvc.Models;

namespace AccountSvc.Services;

public interface IAccountService
{
    Task<Account?> GetAccountByNameAsync(string accountName);
    Task<Account?> GetAccountByIdAsync(Guid accountId);
    Task<Account> CreateAccountAsync(Account account);
    Task<bool> UpdateAccountAsync(Account account);
}
