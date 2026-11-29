using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_HW___ENUM
{
    internal class Nurse:Employee
    {
        public string Department { get; set; }
        public int CompletedShifts { get; set; }

        public override void PerformDuty()
        {
            Console.WriteLine("Nurse is assisting a patient");
        }

        public override double CalculateBonus()
        {
            return CompletedShifts * 50;
        }
    }
}
