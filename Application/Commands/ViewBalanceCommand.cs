namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public class ViewBalanceCommand(string num, string pin) : ICommand
{
    public void Execute(ATM atm)
    {
        atm.GetBalanceAsync(num, pin).Wait();
    }
}