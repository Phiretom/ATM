namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public class DbContext(string connectionString) : IDbContext
{
    private string ConnectionString { get; } = connectionString;

    public IAccountRepository CreateAccountRepository()
    {
        return new AccountRepository(ConnectionString);
    }

    public ITransactionRepository CreateTransactionRepository()
    {
        return new TransactionRepository(ConnectionString);
    }
}