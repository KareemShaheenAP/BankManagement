using System;

namespace BankManagement
{
    // Inheritance: SavingsAccount inherits from AccountBase
    // Polymorphism: Overrides virtual methods
    public class SavingsAccount : AccountBase
    {
        private const double MINIMUM_BALANCE = 100;
        private const double INTEREST_RATE = 0.05; // 5% annual interest

        public override string AccountType => "Savings";

        public double InterestRate => INTEREST_RATE;

        // Constructor
        public SavingsAccount(int id, string accountNumber, string fullName, string email, 
                            string phoneNumber, double initialBalance, int branchId)
            : base(id, accountNumber, fullName, email, phoneNumber, initialBalance, branchId)
        {
            if (initialBalance < MINIMUM_BALANCE)
            {
                throw new ArgumentException($"Savings account requires minimum balance of {MINIMUM_BALANCE:C}");
            }
        }

        public SavingsAccount() : base() { }

        // Polymorphism: Override Withdraw method with additional logic
        public override bool Withdraw(double amount)
        {
            if (Balance - amount < MINIMUM_BALANCE)
            {
                Console.WriteLine($"Cannot withdraw. Minimum balance of {MINIMUM_BALANCE:C} must be maintained");
                return false;
            }

            return base.Withdraw(amount);
        }

        // Additional method specific to Savings Account
        public double CalculateInterest(int months)
        {
            return Balance * INTEREST_RATE * (months / 12.0);
        }

        public void ApplyInterest(int months)
        {
            double interest = CalculateInterest(months);
            Balance += interest;
            AddTransaction($"Interest ({months} months)", interest);
            Console.WriteLine($"Interest of {interest:C} applied to account");
        }

        public override void DisplayAccount()
        {
            base.DisplayAccount();
            Console.WriteLine($"Interest Rate: {INTEREST_RATE:P} | Minimum Balance: {MINIMUM_BALANCE:C}");
        }
    }
}

