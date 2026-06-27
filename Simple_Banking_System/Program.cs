using Simple_Banking_System.Models;
using Simple_Banking_System.Services;
BankService bankService = new BankService();
while (true)
{
    Console.WriteLine("The menu :");
    Console.WriteLine("1. Create a Account : ");
    Console.WriteLine("2. Deposite Money : ");
    Console.WriteLine("3. Withdraw Money : ");
    Console.WriteLine("4. Account Balance :");
    Console.WriteLine("0. Exit");
    string Choice = Console.ReadLine();
    if (Choice == "1")
    {
        Console.WriteLine("Your Account Number :");
        int accounNumber = int.Parse(Console.ReadLine());
        Console.WriteLine("The Owner Name :");
        string ownerName = Console.ReadLine();
        Console.WriteLine("your Account Balance : ");
        decimal balance = decimal.Parse(Console.ReadLine());
        Console.WriteLine("What type of Account you want to create : 1)GharzAlHasane 2)Jari");
        string choice2 = Console.ReadLine();
        if (choice2 == "1")
        {
            GharzAlHasane gh = new GharzAlHasane(accounNumber, ownerName, balance);
            bankService.AddAccount(gh);
            Console.WriteLine("Account Created Succesfully");
        }
        else if (choice2 == "2")
        {
            Jari j = new Jari(accounNumber, ownerName, balance);
            bankService.AddAccount(j);
            Console.WriteLine("Account Created Succesfully");
        }
        else
        {
            Console.WriteLine("Wrong input , Try again!");
            continue;
        }
    }
    else if (Choice == "2")
    {
        Console.WriteLine("What's your Account Number:");
        int accountNumber = int.Parse(Console.ReadLine());
        Console.WriteLine("What amount you want to Deposit :");
        decimal amount = decimal.Parse(Console.ReadLine());
        bool result = bankService.DepositToAccount(accountNumber, amount);
        if (result)
        {
            Console.WriteLine("Succed");
        }
        else
        {
            Console.WriteLine("Failed!");
        }
    }
    else if (Choice == "3")
    {
        Console.WriteLine("What's Your Account number:");
        int accountNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("What amount you want to Withdraw :");
        decimal amount = decimal.Parse(Console.ReadLine());
        bool result = bankService.WithDrawAccount(accountNumber, amount);
        if (result)
        {
            Console.WriteLine("Succed");
        }
        else
        {
            Console.WriteLine("Failed!");
        }
    }
    else if (Choice == "4")
    {
        Console.WriteLine("What's Your Account number:");
        int accountNumber = int.Parse(Console.ReadLine());
        var balance = bankService.ShowBalance(accountNumber);
        if (balance == null)
        {
            Console.WriteLine("Account not found");
        }
        else { Console.WriteLine($"Your Balance : {balance}"); }

    }
    else if (Choice == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("Wrong input, try again");
        continue;
    }



}
