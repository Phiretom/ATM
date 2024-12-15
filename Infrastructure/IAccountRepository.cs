using Itmo.ObjectOrientedProgramming.Lab5.Domain;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public interface IAccountRepository
{
    public Task<Account?> GetAccountByNumberAsync(string accountNumber);

    public Task<IEnumerable<Account>> GetAllAccountsAsync();

    public Task AddAccountAsync(Account account);

    public Task UpdateAccountAsync(Account account);

    public Task<string> GetAdminPasswordAsync();
}