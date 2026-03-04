using System;

namespace BankManagement
{
    // Inheritance: CheckingAccount inherits from AccountBase
    // Polymorphism: Overrides virtual methods
    public class CheckingAccount : AccountBase
    {
        private const double OVERDRAFT_LIMIT = 1000;
        private double _overdraftUsed;

        public override string AccountType => "Checking";

        public double OverdraftLimit => OVERDRAFT_LIMIT;
        public double OverdraftUsed => _overdraftUsed;
        public double AvailableOverdraft => OVERDRAFT_LIMIT - _overdraftUsed;

        // Constructor
        public CheckingAccount(int id, string accountNumber, string fullName, string email,
                              string phoneNumber, double initialBalance, int branchId)
            : base(id, accountNumber, fullName, email, phoneNumber, initialBalance, branchId)
        {
            _overdraftUsed = 0;
        }

        public CheckingAccount() : base() { }

        // Polymorphism: Override Withdraw to allow overdraft
        public override bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than 0");
                return false;
            }

            double availableBalance = Balance + AvailableOverdraft;

            if (amount <= availableBalance)
            {
                if (Balance >= amount)
                {
                    // Normal withdrawal
                    Balance -= amount;
                }
                else
                {
                    // Using overdraft
                    double overdraftNeeded = amount - Balance;
                    _overdraftUsed += overdraftNeeded;
                    Balance = 0;
                    Console.WriteLine($"Using overdraft: {overdraftNeeded:C}");
                }

                AddTransaction("Withdrawal", amount);
                Console.WriteLine($"Withdrawal of {amount:C} successful. Balance: {Balance:C}, Overdraft Used: {_overdraftUsed:C}");
                return true;
            }
            else
            {
                Console.WriteLine($"Insufficient balance and overdraft limit. Available: {availableBalance:C}");
                return false;
            }
        }

        // Override Deposit to pay off overdraft first
        public override void Deposit(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than 0");
            }

            if (_overdraftUsed > 0)
            {
                if (amount >= _overdraftUsed)
                {
                    // Pay off overdraft and add remaining to balance
                    double remaining = amount - _overdraftUsed;
                    _overdraftUsed = 0;
                    Balance += remaining;
                    Console.WriteLine($"Overdraft paid off. Remaining {remaining:C} added to balance");
                }
                else
                {
                    // Partially pay off overdraft
                    _overdraftUsed -= amount;
                    Console.WriteLine($"Overdraft partially paid. Remaining overdraft: {_overdraftUsed:C}");
                }
            }
            else
            {
                Balance += amount;
            }

            AddTransaction("Deposit", amount);
            Console.WriteLine($"Deposit of {amount:C} successful. Balance: {Balance:C}");
        }

        public override void DisplayAccount()
        {
            base.DisplayAccount();
            Console.WriteLine($"Overdraft Limit: {OVERDRAFT_LIMIT:C} | Overdraft Used: {_overdraftUsed:C} | Available Overdraft: {AvailableOverdraft:C}");
        }
    }
}

