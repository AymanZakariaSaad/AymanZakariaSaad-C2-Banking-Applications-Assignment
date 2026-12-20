
Console.Write("Application date (dd/MM/yyyy): ");
bool isValidApplicationDate = DateTime.TryParse(Console.ReadLine(),out DateTime applicationDate);

Console.Write("Full name: ");
string fullName = Console.ReadLine().Trim();

Console.Write("National ID (14 digits): ");
string nationalId = Console.ReadLine().Trim();

Console.Write("Email: ");
string email = Console.ReadLine().Trim().ToLower();

Console.Write("Date of birth (dd/MM/yyyy): ");
bool isValidDateOfBirth = DateTime.TryParse(Console.ReadLine(), out DateTime dateOfBirth);

Console.Write("Employment start date (dd/MM/yyyy): ");
bool isValidEmploymentStart = DateTime.TryParse(Console.ReadLine(), out DateTime employmentStart);

Console.Write("Monthly net income: ");
bool isValidNetIncome = decimal.TryParse(Console.ReadLine(), out decimal income);

Console.Write("Monthly living expenses: ");
bool isValidExpenses = decimal.TryParse(Console.ReadLine(), out decimal expenses);

Console.Write("Existing monthly debt payments: ");
bool isValidDebts = decimal.TryParse(Console.ReadLine(), out decimal debts);

Console.Write("Requested financing amount: ");
bool isValidAmount = decimal.TryParse(Console.ReadLine(), out decimal amount);

Console.Write("Financing duration in months: ");
bool isValidMonths = int.TryParse(Console.ReadLine(), out int months);

Console.Write("Annual interest rate (18 means 18%): ");
bool isValidAnnualRate = decimal.TryParse(Console.ReadLine(), out decimal annualRate);


if (nationalId.Length < 14 || nationalId.Length > 14 )
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}
if (dateOfBirth > applicationDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}
if (employmentStart > applicationDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}
if (employmentStart < dateOfBirth)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}
if (income <= 0 || !isValidNetIncome)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}
if (expenses < 0 || !isValidExpenses)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}
if (debts < 0 || !isValidDebts)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}
if (amount <= 0 || !isValidAmount)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}
if (months <= 0 || !isValidMonths)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}
if (annualRate < 0 || !isValidAnnualRate)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

int age = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month || (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
    age--;

int employmentMonths = (applicationDate.Year - employmentStart.Year) * 12 + (applicationDate.Month - employmentStart.Month);
if (applicationDate.Day < employmentStart.Day)
    employmentMonths--;

string emailProvider = email.Substring(email.IndexOf('@') + 1);
string lastFourDigits = nationalId.Substring(10);
string customerReference = $"LN-{applicationDate.ToString("yyyyMMdd")}-{lastFourDigits}";

decimal disposableIncome = income - expenses - debts;
decimal currentDebtRatio = debts / income * 100;

decimal monthlyRate = annualRate / 100 / 12;
decimal reducingInstallment;
if (monthlyRate == 0)
{
    reducingInstallment = (long)(amount / months * 100 + 0.5m) / 100m;
}
else
{
    decimal growth = 1;
    for (int i = 0; i < months; i++)
    {
        growth = growth * (1 + monthlyRate);
    }
    reducingInstallment = (long)(amount * monthlyRate * growth / (growth - 1) * 100 + 0.5m) / 100m;
}

decimal totalDebtAfter = debts + reducingInstallment;
decimal debtRatioAfter = totalDebtAfter / income * 100;
decimal remainingIncome = income - expenses - totalDebtAfter;

Console.WriteLine("==============================================================================================");
Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine("==============================================================================================");
Console.WriteLine($"Customer Reference : {customerReference}");
Console.WriteLine($"Application Date   : {applicationDate:dd/MM/yyyy}");
Console.WriteLine("----------------------------------------------------------------------------------------------");
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"Full Name          : {fullName}");
Console.WriteLine($"National ID        : **********{lastFourDigits}");
Console.WriteLine($"Email              : {email}");
Console.WriteLine($"Email Provider     : {emailProvider}");
Console.WriteLine($"Date of Birth      : {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age                : {age} years");
Console.WriteLine($"Employment Start   : {employmentStart:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration: {employmentMonths} months");
Console.WriteLine("----------------------------------------------------------------------------------------------");
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income              : {income:N2} EGP");
Console.WriteLine($"Monthly Living Expenses         : {expenses:N2} EGP");
Console.WriteLine($"Existing Monthly Debt Payments  : {debts:N2} EGP");
Console.WriteLine($"Disposable Income Before        : {disposableIncome:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio    : {currentDebtRatio:N2}%");
Console.WriteLine($"Total Monthly Debt After        : {totalDebtAfter:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio    : {debtRatioAfter:N2}%");
Console.WriteLine($"Remaining Monthly Income        : {remainingIncome:N2} EGP");
Console.WriteLine("----------------------------------------------------------------------------------------------");