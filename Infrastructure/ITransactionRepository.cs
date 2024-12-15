using Itmo.ObjectOrientedProgramming.Lab5.Domain;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public interface ITransactionRepository
{
    public Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId);

    public Task AddTransactionAsync(Transaction transaction);
}