namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public class TransactionListCommand(string num, string pin) : ICommand
{
    public void Execute(ATM atm)
    {
        atm.GetTransactionsAsync(num, pin).Wait();
    }
}