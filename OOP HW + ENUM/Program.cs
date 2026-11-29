namespace OOP_HW___ENUM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor = new Doctor();

            doctor.FullName = "Giorgi";
            doctor.Salary = 3000;
            doctor.Specialization = "Cardiology";
            doctor.ExaminedPatients = 15;

            Nurse nurse = new Nurse();

            nurse.FullName = "Nino";
            nurse.Salary = 1500;
            nurse.Department = "Emergency";
            nurse.CompletedShifts = 10;

            Receptionist receptionist = new Receptionist();

            receptionist.FullName = "Ana";
            receptionist.Salary = 1000;
            receptionist.RegisteredPatients = 40;

            Employee[] employees = { doctor, nurse, receptionist };

            foreach (Employee employee in employees)
            {
                employee.ShowInfo();
                employee.PerformDuty();

                Console.WriteLine("Bonus: " +
                                  employee.CalculateBonus());

                Console.WriteLine();
            }
        }
    }
}
