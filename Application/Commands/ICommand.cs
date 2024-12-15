namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public interface ICommand
{
    public void Execute(ATM atm);
}