using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.CommandHandlers;

public abstract class CommandHandler : ICommandHandler
{
    private ICommandHandler? _next;

    public void SetNext(ICommandHandler nextHandler)
    {
        _next = nextHandler;
    }

    public virtual ICommand? Handle(string[] parts)
    {
        if (_next != null)
        {
            return _next.Handle(parts);
        }
        else
        {
            return null;
        }
    }
}