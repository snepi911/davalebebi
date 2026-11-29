using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_HW___ENUM
{
    internal class Doctor:Employee
    {
        public string Specialization { get; set; }
        public int ExaminedPatients { get; set; }

        public override void PerformDuty()
        {
            Console.WriteLine("Doctor is examining a patient");
        }

        public override double CalculateBonus()
        {
            return ExaminedPatients * 20;
        }
    }
}
