using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    internal class BankAccount
    {
        //properties  Variables
        public int Id;
        public string AccountNumber;
        public string Email;
        public string PhoneNumber;
        public double Balance;
        public string FullName;
        public List<AccountTransaction> Transactions=new List<AccountTransaction>();


        //Constructor
        public BankAccount(int accid, string accno, string email, string phonenumber, double balance, string fullname)
        {
            Id = accid;
            AccountNumber = accno;
            Email = email;
            PhoneNumber = phonenumber;
            Balance = balance;
            FullName = fullname;

        }
        public BankAccount() { }

        //behavior Methods


        public void DisplayAccount()
        {
            Console.WriteLine($"ID : {Id} -- Name : {FullName} -- AccNo : {AccountNumber} -- Balance : {Balance} -- Email : {Email} -- PhoneNumber : {PhoneNumber}");

        }

        public void Withdrawal(double Amount)
        {
            Balance = Balance - Amount;

            Console.WriteLine($"Withdrawal by {Amount} Transaction Successfully , Your New Balance = {Balance}");
           DisplayAccount();
            //Balance-=Amount;
        }

        public void Deposit(double Amount)
        {
            Balance = Balance + Amount;
            Console.WriteLine($"Deposied by {Amount} Transaction Successfully , Your New Balance = {Balance}");
            DisplayAccount();
            //Balance+=Amount;
        }

    }
}
