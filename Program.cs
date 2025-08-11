

using System;
using CompanySystem;

namespace EmployeeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee
            {
                Name = "Nicat",
                Surname = "Hüseynov",
                Company = "TechSoft",
                SalaryPerHour = 10,
                Hours = 40,
                Experience = 2
            };

            Manager manager1 = new Manager
            {
                Name = "Aysel",
                Surname = "Məmmədova",
                Company = "TechSoft",
                SalaryPerHour = 15,
                Hours = 40,
                Experience = 5,
                Bonus = 20
            };

            emp1.CalculateSalary();      
            manager1.CalculateSalary();  
        }
    }
}
