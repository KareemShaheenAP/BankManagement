using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement
{
    // Encapsulation: Improved AccountTransaction with properties
    public class AccountTransaction
    {
        private int _id;
        private DateTime _transactionDate;
        private string _type;
        private double _amount;

        public int Id
        {
            get { return _id; }
            set
            {
                if (value > 0)
                    _id = value;
                else
                    throw new ArgumentException("Transaction ID must be greater than 0");
            }
        }

        public DateTime TransactionDate
        {
            get { return _transactionDate; }
            set { _transactionDate = value; }
        }

        public string Type
        {
            get { return _type; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _type = value;
                else
                    throw new ArgumentException("Transaction Type cannot be empty");
            }
        }

        public double Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public AccountTransaction()
        {
            TransactionDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Date: {TransactionDate:yyyy-MM-dd HH:mm:ss} | Type: {Type} | Amount: {Amount:C}";
        }
    }
}
