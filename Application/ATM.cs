using Itmo.ObjectOrientedProgramming.Lab5.Domain;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application;

public class ATM(IDbContext dbContext)
{
    private readonly IAccountRepository _accountRepository = dbContext.CreateAccountRepository();
    private readonly ITransactionRepository _transactionRepository = dbContext.CreateTransactionRepository();

    public async Task DepositAsync(string accountNumber, string pin, decimal amount)
    {
        Account? account = await _accountRepository.GetAccountByNumberAsync(accountNumber).ConfigureAwait(false);
        if (account == null) throw new Exception("Account not found.");

        if (account.PinCode != pin) throw new Exception("Invalid PIN code.");

        if (account.Deposit(amount))
        {
            await _accountRepository.UpdateAccountAsync(account).ConfigureAwait(false);

            var transaction = new Transaction(account.Id, TransactionType.Deposit, amount);
            await _transactionRepository.AddTransactionAsync(transaction).ConfigureAwait(false);
        }
        else
        {
            throw new Exception("Bad amount value.");
        }
    }

    public async Task WithdrawAsync(string accountNumber, string pin, decimal amount)
    {
        Account? account = await _accountRepository.GetAccountByNumberAsync(accountNumber).ConfigureAwait(false);
        if (account == null) throw new Exception("Account not found.");

        if (account.PinCode != pin) throw new Exception("Invalid PIN code.");

        if (account.Withdraw(amount))
        {
            await _accountRepository.UpdateAccountAsync(account).ConfigureAwait(false);

            var transaction = new Transaction(account.Id, TransactionType.Withdraw, amount);
            await _transactionRepository.AddTransactionAsync(transaction).ConfigureAwait(false);
        }
        else
        {
            throw new Exception("Insufficient balance or bad amount value.");
        }
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsAsync(string accountNumber, string pin)
    {
        Account? account = await _accountRepository.GetAccountByNumberAsync(accountNumber).ConfigureAwait(false);
        if (account == null) throw new Exception("Account not found.");

        if (account.PinCode != pin) throw new Exception("Invalid PIN code.");

        IEnumerable<Transaction> transactions = await _transactionRepository.GetTransactionsByAccountIdAsync(account.Id).ConfigureAwait(false);

        foreach (Transaction transaction in transactions)
        {
            Console.WriteLine($"Date: {transaction.Date}, Type: {transaction.Type}, Amount: {transaction.Amount}");
        }

        return transactions;
    }

    public async Task CreateAccountAsync(string accountNumber, string pinCode)
    {
        var account = new Account(accountNumber, 0, pinCode);
        await _accountRepository.AddAccountAsync(account).ConfigureAwait(false);
    }

    public async Task<decimal> GetBalanceAsync(string accountNumber, string pin)
    {
        Account? account = await _accountRepository.GetAccountByNumberAsync(accountNumber).ConfigureAwait(false);
        if (account == null) throw new Exception("Account not found.");

        if (account.PinCode != pin) throw new Exception("Invalid PIN code.");

        Console.WriteLine($"Текущий баланс: {account.Balance}");
        return account.Balance;
    }

    public async Task<string> GetAdminPassword()
    {
        return await _accountRepository.GetAdminPasswordAsync().ConfigureAwait(false);
    }
}