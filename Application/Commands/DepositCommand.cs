namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public class DepositCommand(string num, string pin, decimal amount) : ICommand
{
    public void Execute(ATM atm)
    {
        atm.DepositAsync(num, pin, amount).Wait();
    }
}