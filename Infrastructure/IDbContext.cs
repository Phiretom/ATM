namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public interface IDbContext
{
    public IAccountRepository CreateAccountRepository();

    public ITransactionRepository CreateTransactionRepository();
}