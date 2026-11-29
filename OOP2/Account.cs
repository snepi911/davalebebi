using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class Account
    {
        private string _accountNumber;
        private decimal _balance;

        public string AccountNumber
        {
            get { return _accountNumber; }

            set
            {
                if(value != null && value.Length == 22)
                {
                    _accountNumber = value;
                }
                else
                {
                    throw new ArgumentException("Account number must have 22 characters");
                }
            }
        }

        public decimal Balance
        {
            get { return _balance; }

            set
            {
                if (value >= 0)
                {
                    _balance = value;
                }
                else
                {
                    throw new ArgumentException("Balance cannot be negative");
                }
            }
        }

    }
}
