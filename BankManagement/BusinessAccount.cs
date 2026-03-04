using System;

namespace BankManagement
{
    // Inheritance: BusinessAccount inherits from AccountBase
    // Polymorphism: Overrides virtual methods
    public class BusinessAccount : AccountBase
    {
        private const double MINIMUM_BALANCE = 5000;
        private const double TRANSACTION_FEE = 2.5;
        private string _companyName;
        private string _taxId;

        public override string AccountType => "Business";

        public string CompanyName
        {
            get { return _companyName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _companyName = value;
                else
                    throw new ArgumentException("Company Name cannot be empty");
            }
        }

        public string TaxId
        {
            get { return _taxId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _taxId = value;
                else
                    throw new ArgumentException("Tax ID cannot be empty");
            }
        }

        // Constructor
        public BusinessAccount(int id, string accountNumber, string fullName, string email,
                              string phoneNumber, double initialBalance, int branchId,
                              string companyName, string taxId)
            : base(id, accountNumber, fullName, email, phoneNumber, initialBalance, branchId)
        {
            CompanyName = companyName;
            TaxId = taxId;

            if (initialBalance < MINIMUM_BALANCE)
            {
                throw new ArgumentException($"Business account requires minimum balance of {MINIMUM_BALANCE:C}");
            }
        }

        public BusinessAccount() : base() { }

        // Polymorphism: Override Deposit to apply transaction fee
        public override void Deposit(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than 0");
            }

            double netAmount = amount - TRANSACTION_FEE;
            if (netAmount <= 0)
            {
                throw new ArgumentException($"Deposit amount must be greater than transaction fee ({TRANSACTION_FEE:C})");
            }

            Balance += netAmount;
            AddTransaction("Deposit", amount);
            AddTransaction("Transaction Fee", -TRANSACTION_FEE);
            Console.WriteLine($"Deposit of {amount:C} successful (Fee: {TRANSACTION_FEE:C}). New Balance: {Balance:C}");
        }

        // Polymorphism: Override Withdraw to apply transaction fee
        public override bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than 0");
                return false;
            }

            double totalAmount = amount + TRANSACTION_FEE;

            if (Balance >= totalAmount)
            {
                Balance -= totalAmount;
                AddTransaction("Withdrawal", amount);
                AddTransaction("Transaction Fee", -TRANSACTION_FEE);
                Console.WriteLine($"Withdrawal of {amount:C} successful (Fee: {TRANSACTION_FEE:C}). New Balance: {Balance:C}");
                return true;
            }
            else
            {
                Console.WriteLine($"Insufficient balance. Required: {totalAmount:C} (Amount: {amount:C} + Fee: {TRANSACTION_FEE:C})");
                return false;
            }
        }

        public override void DisplayAccount()
        {
            base.DisplayAccount();
            Console.WriteLine($"Company: {CompanyName} | Tax ID: {TaxId} | Minimum Balance: {MINIMUM_BALANCE:C} | Transaction Fee: {TRANSACTION_FEE:C}");
        }

        public override string GetAccountDetails()
        {
            return base.GetAccountDetails() + $"\nCompany Name: {CompanyName}\nTax ID: {TaxId}";
        }
    }
}

