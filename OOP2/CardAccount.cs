using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    internal class CardAccount : Account
    {
        private string _cardNumber;
        
        public string CardNumber
        {
            get { return _cardNumber;}
            set {
                if (!string.IsNullOrEmpty(value) && value.Length <= 16 && value.All(char.IsDigit)){
                    _cardNumber = value;

                }
                else
                {
                    throw new ArgumentException("Card number must contain 1-16 digits");
                }
            }
        }

        public DateTime ExpirationDate { get; set; }
    }
}
