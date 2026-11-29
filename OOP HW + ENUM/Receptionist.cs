using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_HW___ENUM
{
    internal class Receptionist : Employee
    {
        public int RegisteredPatients { get; set; }

        public override void PerformDuty()
        {
            Console.WriteLine("Receptionist is registering a patient");
        }

        public override double CalculateBonus()
        {
            return RegisteredPatients * 5;
        }
    }
}
