using System;
using System.Collections.Generic;

namespace BankManagement
{
    // Abstract Base Class for Inheritance and Abstraction
    public abstract class AccountBase : IAccount
    {
        // Encapsulation: Private fields with public properties
        private int _id;
        private string _accountNumber;
        private string _fullName;
        private string _email;
        private string _phoneNumber;
        private double _balance;
        private int _branchId;
        private List<AccountTransaction> _transactions;

        // Properties with Encapsulation
        public int Id
        {
            get { return _id; }
            set
            {
                if (value > 0)
                    _id = value;
                else
                    throw new ArgumentException("ID must be greater than 0");
            }
        }

        public string AccountNumber
        {
            get { return _accountNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _accountNumber = value;
                else
                    throw new ArgumentException("Account Number cannot be empty");
            }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value;
                else
                    throw new ArgumentException("Full Name cannot be empty");
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Contains("@"))
                    _email = value;
                else
                    throw new ArgumentException("Invalid Email format");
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

        public double Balance
        {
            get { return _balance; }
            protected set
            {
                if (value >= 0)
                    _balance = value;
                else
                    throw new ArgumentException("Balance cannot be negative");
            }
        }

        public int BranchId
        {
            get { return _branchId; }
            set
            {
                if (value > 0)
                    _branchId = value;
                else
                    throw new ArgumentException("Branch ID must be greater than 0");
            }
        }

        public List<AccountTransaction> Transactions
        {
            get { return _transactions ??= new List<AccountTransaction>(); }
        }

        // Abstract property - must be implemented by derived classes (Polymorphism)
        public abstract string AccountType { get; }

        // Constructor
        protected AccountBase(int id, string accountNumber, string fullName, string email, string phoneNumber, double initialBalance, int branchId)
        {
            Id = id;
            AccountNumber = accountNumber;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            Balance = initialBalance;
            BranchId = branchId;
            _transactions = new List<AccountTransaction>();
        }

        protected AccountBase()
        {
            _transactions = new List<AccountTransaction>();
        }

        // Virtual method for Polymorphism - can be overridden
        public virtual void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                AddTransaction("Deposit", amount);
                Console.WriteLine($"Deposit of {amount:C} successful. New Balance: {Balance:C}");
            }
            else
            {
                throw new ArgumentException("Deposit amount must be greater than 0");
            }
        }

        // Virtual method - can be overridden by derived classes
        public virtual bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than 0");
                return false;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
                AddTransaction("Withdrawal", amount);
                Console.WriteLine($"Withdrawal of {amount:C} successful. New Balance: {Balance:C}");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient balance");
                return false;
            }
        }

        public virtual bool Transfer(IAccount destinationAccount, double amount)
        {
            if (destinationAccount == null)
            {
                Console.WriteLine("Destination account cannot be null");
                return false;
            }

            if (this == destinationAccount)
            {
                Console.WriteLine("Cannot transfer to the same account");
                return false;
            }

            if (Withdraw(amount))
            {
                destinationAccount.Deposit(amount);
                AddTransaction($"Transfer to {destinationAccount.AccountNumber}", amount);
                Console.WriteLine($"Transfer of {amount:C} to {destinationAccount.AccountNumber} successful");
                return true;
            }

            return false;
        }

        public virtual void DisplayAccount()
        {
            Console.WriteLine($"ID: {Id} | Type: {AccountType} | Name: {FullName} | " +
                            $"Account No: {AccountNumber} | Balance: {Balance:C} | " +
                            $"Email: {Email} | Phone: {PhoneNumber} | Branch ID: {BranchId}");
        }

        public virtual string GetAccountDetails()
        {
            return $"Account Type: {AccountType}\n" +
                   $"ID: {Id}\n" +
                   $"Account Number: {AccountNumber}\n" +
                   $"Full Name: {FullName}\n" +
                   $"Email: {Email}\n" +
                   $"Phone: {PhoneNumber}\n" +
                   $"Balance: {Balance:C}\n" +
                   $"Branch ID: {BranchId}\n" +
                   $"Total Transactions: {Transactions.Count}";
        }

        protected void AddTransaction(string type, double amount)
        {
            var transaction = new AccountTransaction
            {
                Id = Transactions.Count + 1,
                Type = type,
                Amount = amount,
                TransactionDate = DateTime.Now
            };
            Transactions.Add(transaction);
        }
    }
}

