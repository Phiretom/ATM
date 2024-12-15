using Itmo.ObjectOrientedProgramming.Lab5.Application.CommandHandlers;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application;

public class CommandParser
{
    private readonly CreateAccountHandler _handlerChain;

    public CommandParser()
    {
        var createAccountHandler = new CreateAccountHandler();
        var viewBalanceHandler = new ViewBalanceHandler();
        var depositHandler = new DepositHandler();
        var withdrawHandler = new WithdrawHandler();
        var transactionHistoryHandler = new TransactionListHandler();

        createAccountHandler.SetNext(viewBalanceHandler);
        viewBalanceHandler.SetNext(depositHandler);
        depositHandler.SetNext(withdrawHandler);
        withdrawHandler.SetNext(transactionHistoryHandler);

        _handlerChain = createAccountHandler;
    }

    public ICommand? ParseCommand(string command)
    {
        string[] parts = command.Split(' ');
        return _handlerChain.Handle(parts);
    }
}