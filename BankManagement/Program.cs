using BankManagement;
var manager = new ManageBank();
// Create Bank Instance
Bank myBank = new Bank("National Bank of Egypt");

// Add Branches
Console.WriteLine("=== Setting Up Bank Branches ===");
var branch1 = myBank.AddBranch("Cairo Main Branch", "Tahrir Square, Cairo", "02-12345678", "Ahmed Mohamed");
var branch2 = myBank.AddBranch("Alexandria Branch", "Corniche Road, Alexandria", "03-87654321", "Sara Ali");
var branch3 = myBank.AddBranch("Giza Branch", "Pyramids Road, Giza", "02-11223344", "Mohamed Hassan");

// Create Sample Accounts
Console.WriteLine("\n=== Creating Sample Accounts ===");

// Savings Accounts
var savings1 = myBank.CreateAccount("savings", "SAV001", "Mohamed Ramzy", "ramzy@gmail.com", "01012345678", 5000, 1);
var savings2 = myBank.CreateAccount("savings", "SAV002", "Fatma Ali", "fatma@gmail.com", "01098765432", 3000, 2);

// Checking Accounts
var checking1 = myBank.CreateAccount("checking", "CHK001", "Ahmed Kamel", "ahmed@gmail.com", "01011111111", 2000, 1);
var checking2 = myBank.CreateAccount("checking", "CHK002", "Nour Ibrahim", "nour@gmail.com", "01022222222", 1500, 2);

// Business Accounts
var business1 = myBank.CreateAccount("business", "BUS001", "Tech Solutions Co.", "info@techsolutions.com", "01033333333", 50000, 1,
    new Dictionary<string, string> { { "CompanyName", "Tech Solutions Co." }, { "TaxId", "TAX123456" } });
var business2 = myBank.CreateAccount("business", "BUS002", "Trade Company Ltd.", "contact@trade.com", "01044444444", 30000, 3,
    new Dictionary<string, string> { { "CompanyName", "Trade Company Ltd." }, { "TaxId", "TAX789012" } });

// Main Menu
while (true)
{
    Console.WriteLine("\n" + "=".PadRight(60, '='));
    Console.WriteLine($"Welcome to {myBank.Name} Management System");
    Console.WriteLine("=".PadRight(60, '='));
    Console.WriteLine("1. Display Bank Summary");
    Console.WriteLine("2. Manage Branches");
    Console.WriteLine("3. Manage Accounts");
    Console.WriteLine("4. Make Transaction");
    Console.WriteLine("5. View Account Details");
    Console.WriteLine("6. View Account Statistics");
    Console.WriteLine("7. Clear Screen");
    Console.WriteLine("8. Add Bank");
    Console.WriteLine("0. Exit");
    Console.Write("\nEnter your choice: ");

    try
    {
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                myBank.DisplayBankSummary();
                break;

            case 2:
                ManageBranches(myBank);
                break;

            case 3:
                ManageAccounts(myBank);
                break;

            case 4:
                MakeTransaction(myBank);
                break;

            case 5:
                ViewAccountDetails(myBank);
                break;

            case 6:
                ViewStatistics(myBank);
                break;

            case 7:
                Console.Clear();
                break;

            case 8:
                Console.WriteLine("Please write bank name");
                var bankname = Console.ReadLine();
                myBank = manager.AddBank(bankname);
                break;

            case 0:
                Console.WriteLine("Thank you for using the Bank Management System!");
                return;

            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// Branch Management Menu
void ManageBranches(Bank bank)
{
    while (true)
    {
        Console.WriteLine("\n=== Branch Management ===");
        Console.WriteLine("1. Display All Branches");
        Console.WriteLine("2. Add New Branch");
        Console.WriteLine("3. View Branch Details");
        Console.WriteLine("4. View Accounts in Branch");
        Console.WriteLine("0. Back to Main Menu");
        Console.Write("Enter your choice: ");

        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                bank.DisplayAllBranches();
                break;

            case 2:
                AddNewBranch(bank);
                break;

            case 3:
                ViewBranchDetails(bank);
                break;

            case 4:
                ViewBranchAccounts(bank);
                break;

            case 0:
                return;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}

// Account Management Menu
void ManageAccounts(Bank bank)
{
    while (true)
    {
        Console.WriteLine("\n=== Account Management ===");
        Console.WriteLine("1. Display All Accounts");
        Console.WriteLine("2. Add New Account");
        Console.WriteLine("3. View Account by Number");
        Console.WriteLine("0. Back to Main Menu");
        Console.Write("Enter your choice: ");

        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                bank.DisplayAllAccounts();
                break;

            case 2:
                AddNewAccount(bank);
                break;

            case 3:
                ViewAccountByNumber(bank);
                break;

            case 0:
                return;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}

// Add New Branch
void AddNewBranch(Bank bank)
{
    try
    {
        Console.Write("Enter Branch Name: ");
        string name = Console.ReadLine();
        Console.Write("Enter Address: ");
        string address = Console.ReadLine();
        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine();
        Console.Write("Enter Manager Name: ");
        string manager = Console.ReadLine();

        bank.AddBranch(name, address, phone, manager);
        Console.WriteLine("Branch added successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// Add New Account
void AddNewAccount(Bank bank)
{
    try
    {
        Console.Write("Enter Branch ID: ");
        int branchId = Convert.ToInt32(Console.ReadLine());

        var branch = bank.FindBranch(branchId);
        if (branch == null)
        {
            Console.WriteLine("Branch not found!");
            return;
        }

        Console.WriteLine("\nAccount Types: Savings, Checking, Business");
        Console.Write("Enter Account Type: ");
        string accountType = Console.ReadLine();

        Console.Write("Enter Account Number: ");
        string accountNumber = Console.ReadLine();
        Console.Write("Enter Full Name: ");
        string fullName = Console.ReadLine();
        Console.Write("Enter Email: ");
        string email = Console.ReadLine();
        Console.Write("Enter Phone Number: ");
        string phone = Console.ReadLine();
        Console.Write("Enter Initial Balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        Dictionary<string, string> additionalInfo = null;
        if (accountType.ToLower() == "business")
        {
            additionalInfo = new Dictionary<string, string>();
            Console.Write("Enter Company Name: ");
            additionalInfo["CompanyName"] = Console.ReadLine();
            Console.Write("Enter Tax ID: ");
            additionalInfo["TaxId"] = Console.ReadLine();
        }

        var account = bank.CreateAccount(accountType, accountNumber, fullName, email, phone, balance, branchId, additionalInfo);
        Console.WriteLine($"Account created successfully! Account Type: {account.AccountType}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// Make Transaction
void MakeTransaction(Bank bank)
{
    try
    {
        Console.Write("Enter Account Number: ");
        string accountNumber = Console.ReadLine();

        var account = bank.FindAccount(accountNumber);
        if (account == null)
        {
            Console.WriteLine("Account not found!");
            return;
        }

        account.DisplayAccount();
        Console.WriteLine("\n1. Deposit");
        Console.WriteLine("2. Withdraw");
        Console.WriteLine("3. Transfer");
        Console.Write("Enter transaction type: ");

        int transactionType = Convert.ToInt32(Console.ReadLine());

        switch (transactionType)
        {
            case 1:
                Console.Write("Enter deposit amount: ");
                double depositAmount = Convert.ToDouble(Console.ReadLine());
                account.Deposit(depositAmount);
                break;

            case 2:
                Console.Write("Enter withdrawal amount: ");
                double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                account.Withdraw(withdrawAmount);
                break;

            case 3:
                Console.Write("Enter destination account number: ");
                string destAccountNumber = Console.ReadLine();
                var destAccount = bank.FindAccount(destAccountNumber);
                if (destAccount == null)
                {
                    Console.WriteLine("Destination account not found!");
                    return;
                }
                Console.Write("Enter transfer amount: ");
                double transferAmount = Convert.ToDouble(Console.ReadLine());
                account.Transfer(destAccount, transferAmount);
                break;

            default:
                Console.WriteLine("Invalid transaction type.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// View Account Details
void ViewAccountDetails(Bank bank)
{
    try
    {
        Console.Write("Enter Account Number: ");
        string accountNumber = Console.ReadLine();

        var account = bank.FindAccount(accountNumber);
        if (account == null)
        {
            Console.WriteLine("Account not found!");
            return;
        }

        Console.WriteLine("\n" + "=".PadRight(50, '='));
        Console.WriteLine(account.GetAccountDetails());
        Console.WriteLine("\n=== Transaction History ===");
        if (account.Transactions.Count == 0)
        {
            Console.WriteLine("No transactions found.");
        }
        else
        {
            foreach (var transaction in account.Transactions)
            {
                Console.WriteLine(transaction.ToString());
            }
        }
        Console.WriteLine("=".PadRight(50, '='));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// View Branch Details
void ViewBranchDetails(Bank bank)
{
    try
    {
        Console.Write("Enter Branch ID: ");
        int branchId = Convert.ToInt32(Console.ReadLine());

        var branch = bank.FindBranch(branchId);
        if (branch == null)
        {
            Console.WriteLine("Branch not found!");
            return;
        }

        branch.DisplayBranchInfo();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// View Branch Accounts
void ViewBranchAccounts(Bank bank)
{
    try
    {
        Console.Write("Enter Branch ID: ");
        int branchId = Convert.ToInt32(Console.ReadLine());

        var branch = bank.FindBranch(branchId);
        if (branch == null)
        {
            Console.WriteLine("Branch not found!");
            return;
        }

        branch.DisplayAllAccounts();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// View Account by Number
void ViewAccountByNumber(Bank bank)
{
    ViewAccountDetails(bank);
}

// View Statistics
void ViewStatistics(Bank bank)
{
    Console.WriteLine("\n=== Bank Statistics ===");
    var stats = bank.GetAccountTypeStatistics();
    Console.WriteLine("\nAccount Type Distribution:");
    foreach (var stat in stats)
    {
        Console.WriteLine($"  {stat.Key}: {stat.Value} account(s)");
    }
    Console.WriteLine("======================\n");
}

