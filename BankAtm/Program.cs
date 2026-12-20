
bool exit = true;
while (exit)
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
        exit = false;
    }
}