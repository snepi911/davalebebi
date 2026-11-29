using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class CurrentAccount : Account
    {
        private decimal _overdraftLimit;


        public decimal OverdraftLimit
        {
            get { return _overdraftLimit; }
            set
            {
                if (value >= 0)
                {
                    _overdraftLimit = value;
                }
                else
                {
                    throw new ArgumentException("Overdraft limit cannot be negative");
                }
            }

        }
    }
}
