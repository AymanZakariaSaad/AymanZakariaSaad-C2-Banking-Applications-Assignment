
bool authenticated = true;
while (authenticated)
{
    int attempts = 3;
    int PIN = 1234;
    Console.Write("Enter PIN: ");
    bool isAuthenticated = int.TryParse(Console.ReadLine(), out int enteredPIN);
    if (!isAuthenticated || enteredPIN != PIN)
    {
        attempts--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attempts}");
        if (attempts == 0)
        {
            Console.WriteLine("Too many wrong attempts. Exiting...");
            return;
        }
    }
    else
    {
        authenticated = false;
    }
}

bool exit = true;
decimal openingBalance = 15000.00m;
while (exit)
{
    decimal finalBalance = openingBalance;
    Console.WriteLine("1. Check Balance, 2. Withdraw Cash, 3. Deposit Cash, 4. Exit");
    Console.Write("Choose: ");
    bool isValidChoice = int.TryParse(Console.ReadLine(), out int choice);
    if (!isValidChoice || choice < 1 || choice > 4)
    {
        Console.WriteLine("Invalid choice. Please try again.");
        continue;
    }
    else if (choice == 4)
    {
        exit = false;
    }
    else if (choice == 1)
    {
        //
    }
    else if (choice == 2)
    {
        //
    }
    else if (choice == 3)
    {
        //
    }

}