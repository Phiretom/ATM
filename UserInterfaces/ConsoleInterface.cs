using Itmo.ObjectOrientedProgramming.Lab5.Application;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.UserInterfaces;

public class ConsoleInterface(ATM atm)
{
    public void Run()
    {
        Console.WriteLine("Выберите режим работы: 1) Пользователь 2) Админ");
        string? mode = Console.ReadLine();

        if (mode == "2")
        {
            Console.WriteLine("Введите пароль администратора:");
            string? password = Console.ReadLine();
            string adminPassword = atm.GetAdminPassword().GetAwaiter().GetResult();
            if (password != adminPassword)
            {
                Console.WriteLine("Неверный пароль. Полиция уже едет! Прощайте, товарищ...");
                Environment.Exit(-1);
            }
        }

        var commandParser = new CommandParser();

        while (true)
        {
            Console.WriteLine(
                "Выберите команду: " +
                "1) Создать счет " +
                "2) Просмотреть баланс " +
                "3) Пополнить счет " +
                "4) Снять деньги " +
                "5) Посмотреть историю транзакций " +
                "0) Выход");
            string? command = Console.ReadLine();

            if (command == "0")
            {
                break;
            }

            if (command != null)
            {
                ICommand? use = commandParser.ParseCommand(command);

                if (use != null)
                {
                    use.Execute(atm);
                }
            }
        }
    }
}