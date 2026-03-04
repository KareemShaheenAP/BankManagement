using System;
using System.Collections.Generic;
using System.Linq;

namespace BankManagement
{
    // Encapsulation: BankBranch class with private fields and public properties
    public class BankBranch
    {
        private int _id;
        private string _name;
        private string _address;
        private string _phoneNumber;
        private string _managerName;
        private List<IAccount> _accounts;

        // Properties with Encapsulation
        public int Id
        {
            get { return _id; }
            set
            {
                if (value > 0)
                    _id = value;
                else
                    throw new ArgumentException("Branch ID must be greater than 0");
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
                else
                    throw new ArgumentException("Branch Name cannot be empty");
            }
        }

        public string Address
        {
            get { return _address; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _address = value;
                else
                    throw new ArgumentException("Address cannot be empty");
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value;
                else
                    throw new ArgumentException("Phone Number cannot be empty");
            }
        }

        public string ManagerName
        {
            get { return _managerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _managerName = value;
                else
                    throw new ArgumentException("Manager Name cannot be empty");
            }
        }

        public List<IAccount> Accounts
        {
            get { return _accounts ??= new List<IAccount>(); }
        }

        public int TotalAccounts => Accounts.Count;
        public double TotalBalance => Accounts.Sum(acc => acc.Balance);

        // Constructor
        public BankBranch(int id, string name, string address, string phoneNumber, string managerName)
        {
            Id = id;
            Name = name;
            Address = address;
            PhoneNumber = phoneNumber;
            ManagerName = managerName;
            _accounts = new List<IAccount>();
        }

        public BankBranch()
        {
            _accounts = new List<IAccount>();
        }

        // Methods
        public void AddAccount(IAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            if (account.BranchId != Id)
                throw new ArgumentException("Account branch ID does not match this branch");

            if (Accounts.Any(a => a.AccountNumber == account.AccountNumber))
                throw new ArgumentException("Account number already exists");

            Accounts.Add(account);
            Console.WriteLine($"Account {account.AccountNumber} added to branch {Name}");
        }

        public bool RemoveAccount(string accountNumber)
        {
            var account = Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (account != null)
            {
                Accounts.Remove(account);
                Console.WriteLine($"Account {accountNumber} removed from branch {Name}");
                return true;
            }
            return false;
        }

        public IAccount FindAccount(string accountNumber)
        {
            return Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        }

        public List<IAccount> GetAccountsByType(string accountType)
        {
            return Accounts.Where(a => a.AccountType == accountType).ToList();
        }

        public void DisplayBranchInfo()
        {
            Console.WriteLine($"\n=== Branch Information ===");
            Console.WriteLine($"Branch ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Manager: {ManagerName}");
            Console.WriteLine($"Total Accounts: {TotalAccounts}");
            Console.WriteLine($"Total Balance: {TotalBalance:C}");
            Console.WriteLine("==========================\n");
        }

        public void DisplayAllAccounts()
        {
            Console.WriteLine($"\n=== Accounts in {Name} Branch ===");
            if (Accounts.Count == 0)
            {
                Console.WriteLine("No accounts in this branch");
            }
            else
            {
                foreach (var account in Accounts)
                {
                    account.DisplayAccount();
                    Console.WriteLine("---");
                }
            }
            Console.WriteLine("==========================\n");
        }
    }
}

