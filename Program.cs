using System;

class Program
{
    static decimal accountBalance = 0m;

    static void Main(string[] args)
    {
        ShowMenu();
    }

    static void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("\n-----Welcome-----");
            Console.WriteLine("1. Deposit money");
            Console.WriteLine("2. Check balance");
            Console.WriteLine("3. Withdraw money");
            Console.WriteLine("4. Exit");

            Console.Write("Choose an option: ");
            string option = Console.ReadLine();

            if (option == "1")
            {
                DepositMoney();
            }
            else if (option == "2")
            {
                CheckBalance();
            }
            else if (option == "3")
            {
                WithdrawMoney();
            }
            else if (option == "4")
            {
                Console.WriteLine("Hasta la vista baby");
                break;
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }

    static void DepositMoney()
    {
        Console.Write("Enter amount to deposit: ");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Amount is required.");
            return;
        }

        if (!decimal.TryParse(input, out decimal depositAmount))
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        if (depositAmount <= 0)
        {
            Console.WriteLine("Amount must be more than zero.");
            return;
        }

        accountBalance += depositAmount;

        Console.WriteLine("Deposit successful.");
        Console.WriteLine($"New balance: ${accountBalance}");
    }

    static void WithdrawMoney()
{
    Console.Write("Enter amount to withdraw: ");
    string input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Amount is required.");
        return;
    }

    if (!decimal.TryParse(input, out decimal withdrawAmount))
    {
        Console.WriteLine("Invalid number.");
        return;
    }

    if (withdrawAmount <= 0)
    {
        Console.WriteLine("Amount must be more than zero.");
        return;
    }

    if (withdrawAmount > accountBalance)
    {
        Console.WriteLine("Insufficient balance.");
        return;
    }

    accountBalance -= withdrawAmount;

    Console.WriteLine("Withdrawal successful.");
    Console.WriteLine($"New balance: ${accountBalance}");
}

    static void CheckBalance()
    {
        Console.WriteLine($"Current balance: ${accountBalance}");
    }
}
