using System;
using System.Collections.Generic;
using System.Linq;

namespace BankManagement
{
    // Main Bank class to manage all branches and accounts
    // Encapsulation: Private fields with public properties
    public class Bank
    {
        private string _name;
        private List<BankBranch> _branches;
        private static int _nextAccountId = 1;
        private static int _nextBranchId = 1;

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
                else
                    throw new ArgumentException("Bank Name cannot be empty");
            }
        }

        public List<BankBranch> Branches
        {
            get { return _branches ??= new List<BankBranch>(); }
        }

        public int TotalBranches => Branches.Count;
        public int TotalAccounts => Branches.Sum(b => b.TotalAccounts);
        public double TotalBankBalance => Branches.Sum(b => b.TotalBalance);

        // Constructor
        public Bank(string name)
        {
            Name = name;
            _branches = new List<BankBranch>();
        }

        // Branch Management Methods
        public BankBranch AddBranch(string name, string address, string phoneNumber, string managerName)
        {
            var branch = new BankBranch(_nextBranchId++, name, address, phoneNumber, managerName);
            Branches.Add(branch);
            Console.WriteLine($"Branch '{name}' added successfully with ID: {branch.Id}");
            return branch;
        }

        public BankBranch FindBranch(int branchId)
        {
            return Branches.FirstOrDefault(b => b.Id == branchId);
        }

        public BankBranch FindBranch(string branchName)
        {
            return Branches.FirstOrDefault(b => b.Name.Equals(branchName, StringComparison.OrdinalIgnoreCase));
        }

        public void DisplayAllBranches()
        {
            Console.WriteLine($"\n=== All Branches of {Name} ===");
            if (Branches.Count == 0)
            {
                Console.WriteLine("No branches found");
            }
            else
            {
                foreach (var branch in Branches)
                {
                    branch.DisplayBranchInfo();
                }
            }
            Console.WriteLine("==========================\n");
        }

        // Account Management Methods
        public IAccount CreateAccount(string accountType, string accountNumber, string fullName,
                                    string email, string phoneNumber, double initialBalance,
                                    int branchId, Dictionary<string, string> additionalInfo = null)
        {
            var branch = FindBranch(branchId);
            if (branch == null)
                throw new ArgumentException($"Branch with ID {branchId} not found");

            IAccount account = accountType.ToLower() switch
            {
                "savings" => new SavingsAccount(_nextAccountId++, accountNumber, fullName, email, phoneNumber, initialBalance, branchId),
                "checking" => new CheckingAccount(_nextAccountId++, accountNumber, fullName, email, phoneNumber, initialBalance, branchId),
                "business" => new BusinessAccount(_nextAccountId++, accountNumber, fullName, email, phoneNumber, initialBalance, branchId,
                                                  additionalInfo?["CompanyName"] ?? "", additionalInfo?["TaxId"] ?? ""),
                _ => throw new ArgumentException($"Unknown account type: {accountType}")
            };

            branch.AddAccount(account);
            return account;
        }

        public IAccount FindAccount(string accountNumber)
        {
            foreach (var branch in Branches)
            {
                var account = branch.FindAccount(accountNumber);
                if (account != null)
                    return account;
            }
            return null;
        }

        public void DisplayAllAccounts()
        {
            Console.WriteLine($"\n=== All Accounts in {Name} ===");
            if (Branches.Count == 0)
            {
                Console.WriteLine("No branches found");
            }
            else
            {
                foreach (var branch in Branches)
                {
                    branch.DisplayAllAccounts();
                }
            }
            Console.WriteLine("==========================\n");
        }

        public void DisplayBankSummary()
        {
            Console.WriteLine($"\n{"=".PadRight(50, '=')}");
            Console.WriteLine($"Bank: {Name}");
            Console.WriteLine($"Total Branches: {TotalBranches}");
            Console.WriteLine($"Total Accounts: {TotalAccounts}");
            Console.WriteLine($"Total Bank Balance: {TotalBankBalance:C}");
            Console.WriteLine($"{"=".PadRight(50, '=')}\n");
        }

        // Statistics
        public Dictionary<string, int> GetAccountTypeStatistics()
        {
            var stats = new Dictionary<string, int>();
            foreach (var branch in Branches)
            {
                foreach (var account in branch.Accounts)
                {
                    if (stats.ContainsKey(account.AccountType))
                        stats[account.AccountType]++;
                    else
                        stats[account.AccountType] = 1;
                }
            }
            return stats;
        }
    }
}

