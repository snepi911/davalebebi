using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_HW___ENUM
{
    internal class Employee
    {
        private string _fullName;
        private double _salary;

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _fullName = value;
                }
                else
                {
                    throw new ArgumentException("Invalid Name.");
                }
            }
        }

        public double Salary
        {
            get { return _salary; }
            set
            {
                if(value >= 0)
                {
                    _salary = value;
                }
                else
                {
                    throw new ArgumentException("Invalid Salary");
                }
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine("Name: " + FullName);
            Console.WriteLine("Salary: " + Salary);


        }

        public virtual void PerformDuty()
        {
            Console.WriteLine("Employee is working");
        }

        public virtual double CalculateBonus()
        {
            return 0;
        }
    }
}
