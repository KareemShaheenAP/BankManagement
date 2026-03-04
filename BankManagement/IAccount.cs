using System;
using System.Collections.Generic;

namespace BankManagement
{
    // Interface for Abstraction concept
    public interface IAccount
    {
        int Id { get; set; }
        string AccountNumber { get; set; }
        string FullName { get; set; }
        string Email { get; set; }
        string PhoneNumber { get; set; }
        double Balance { get; }
        string AccountType { get; }
        int BranchId { get; set; }
        List<AccountTransaction> Transactions { get; }

        void Deposit(double amount);
        bool Withdraw(double amount);
        bool Transfer(IAccount destinationAccount, double amount);
        void DisplayAccount();
        string GetAccountDetails();
    }
}

