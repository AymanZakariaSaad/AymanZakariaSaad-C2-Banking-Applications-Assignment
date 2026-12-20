
bool authenticated = true;
int attempts = 3;
int PIN = 1234;
while (authenticated)
{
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
decimal finalBalance = openingBalance;
decimal dailyLimit = 10000.00m;
decimal maxWithdrawalAmount = 5000.00m;
decimal finalWithdrawal = 0;
decimal depositLimit = 20000.00m;
decimal finalDeposit = 0;
decimal banknotes200 = 20;
decimal banknotes100 = 30;
while (exit)
{
    Console.WriteLine("1. Check Balance, 2. Withdraw Cash, 3. Deposit Cash, 4. Exit");
    Console.Write("Choose: ");
    bool isValidChoice = int.TryParse(Console.ReadLine(), out int choice);
    if (!isValidChoice || choice < 1 || choice > 4)
    {
        Console.WriteLine("Invalid choice. Please try again.");
        continue;
    }
    else if (choice == 1)
    {
        Console.WriteLine($"Your balance is: {finalBalance} EGP");
    }
    else if (choice == 2)
    {
        Console.Write("Amount to withdraw: ");
        bool isValidAmount = decimal.TryParse(Console.ReadLine(), out decimal amount);
        if (!isValidAmount)
        {
            Console.WriteLine("Invalid amount. Please try again.");
            continue;
        }
        else if (amount < 100)
        {
            Console.WriteLine("Minimum withdrawal amount is 100 EGP. Please enter a higher amount.");
            continue;
        }
        else if (amount > maxWithdrawalAmount)
        {
            Console.WriteLine("Maximum withdrawal amount is 5000 EGP. Please enter a lower amount.");
            continue;
        }
        else if (amount > dailyLimit)
        {
            Console.WriteLine("Maximum withdrawal daily limit amount is 10000 EGP. Please try again tomorrow.");
            continue;
        }
        else if (amount > finalBalance)
        {
            Console.WriteLine("Not enough balance");
            continue;
        }
        else
        {
            decimal reminder = amount % 200;
            if (reminder == 0)
            {
                decimal numberOf200s = amount / 200;
                if (numberOf200s > banknotes200)
                {
                    decimal remainingAmount = amount - (banknotes200 * 200);
                    if (remainingAmount / 100 <= banknotes100)
                    {
                        Console.WriteLine($"Take: {banknotes200} x 200 EGP, {remainingAmount / 100} x 100 EGP");
                        finalBalance -= amount;
                        banknotes200 = 0;
                        banknotes100 -= remainingAmount / 100;
                        dailyLimit -= amount;
                        finalWithdrawal += amount;
                    }
                    else
                    {
                        Console.WriteLine("Not enough balance banknotes in ATM. Please enter a lower amount.");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine($"Take: {numberOf200s} x 200 EGP");
                    finalBalance -= amount;
                    banknotes200 -= numberOf200s;
                    dailyLimit -= amount;
                    finalWithdrawal += amount;

                }
            }
            else if (reminder == 100)
            {
                decimal numberOf200s = (amount - 100) / 200;
                if (numberOf200s > banknotes200)
                {
                    decimal remainingAmount = amount - (banknotes200 * 200);
                    if (remainingAmount / 100 <= banknotes100)
                    {
                        Console.WriteLine($"Take: {banknotes200} x 200 EGP, {remainingAmount / 100} x 100 EGP");
                        finalBalance -= amount;
                        banknotes200 = 0;
                        banknotes100 -= remainingAmount / 100;
                        dailyLimit -= amount;
                        finalWithdrawal += amount;

                    }
                    else
                    {
                        Console.WriteLine("Insufficient banknotes. Please enter a lower amount.");
                        continue;
                    }
                }
                else
                {
                    if (banknotes100 < 1)
                    {
                        Console.WriteLine("Insufficient banknotes. Please enter a lower amount.");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine($"Take: {numberOf200s} x 200 EGP, 1 x 100 EGP");
                        finalBalance -= amount;
                        banknotes200 -= numberOf200s;
                        banknotes100 -= 1;
                        dailyLimit -= amount;
                        finalWithdrawal += amount;

                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid amount. Please enter a multiple of 100 EGP.");
            }
        }
    }
    else if (choice == 3)
    {
        decimal depositBanknotes200 = 0;
        decimal depositBanknotes100 = 0;
        decimal totalDeposit = 0;

        Console.Write("How many banknotes to deposit: ");
        bool isValidDeposit = decimal.TryParse(Console.ReadLine(), out decimal numberOfBanknotes);
        if (!isValidDeposit || numberOfBanknotes <= 0)
        {
            Console.WriteLine("Invalid amount. Please try again.");
            continue;
        }
        else
        {
            while (numberOfBanknotes > 0)
            {
                numberOfBanknotes--;
                Console.Write("Enter the denomination of banknotes to deposit (200 or 100): ");
                bool isValidDenomination = int.TryParse(Console.ReadLine(), out int banknotes);
                if (!isValidDenomination || (banknotes != 200 && banknotes != 100))
                {
                    Console.WriteLine("Invalid banknotes, accept only (200 , 100). Please try again.");
                    continue;
                }
                else if (banknotes == 200)
                {
                    totalDeposit += banknotes;
                    depositBanknotes200++;
                }
                else if (banknotes == 100)
                {
                    depositBanknotes100++;
                    totalDeposit += banknotes;
                }
                else
                {
                    Console.WriteLine("Invalid banknotes. enter 200 or 100 only.");
                }


                if (totalDeposit >= depositLimit)
                {
                    Console.WriteLine($"Deposit limit {depositLimit} EGP");
                    break;
                }
            }
        }
        decimal depositAmount = (depositBanknotes200 * 200) + (depositBanknotes100 * 100);

        if (depositAmount >= 100)
        {
            finalBalance += depositAmount;
            finalDeposit += depositAmount;
            banknotes200 += depositBanknotes200;
            banknotes100 += depositBanknotes100;

            Console.WriteLine($"accepted deposit amount: {depositAmount} EGP");
            Console.WriteLine($"deposit banknotes of 200 is {depositBanknotes200}, banknotes of 100 is {depositBanknotes100}");
        }
        else
        {
            Console.WriteLine("No deposit was made.");
        }
    }
    else
    {
        Console.WriteLine("===== SESSION SUMMARY =====");
        Console.WriteLine($"Opening balance : {openingBalance}");
        Console.WriteLine($"Total withdrawn : {finalWithdrawal}");
        Console.WriteLine($"Total deposited {finalDeposit}");
        Console.WriteLine($"Final balance : {finalBalance}");

        if (finalBalance > openingBalance)
            Console.WriteLine("Balance status : Increased");

        else if (finalBalance < openingBalance)
            Console.WriteLine("Balance status : Decreased");

        else
            Console.WriteLine("Balance status : Not change");

        exit = false;
    }
}