using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanySystem;

namespace CompanySystem
{
    public class Manager : Employee
    {
        public double Bonus; 

        public override void CalculateSalary()
        {
            double baseSalary = SalaryPerHour * Hours;
            double total = baseSalary + (baseSalary * Bonus / 100);
            Console.WriteLine($"{this} (Manager) maaşı (bonusla birlikdə): {total} AZN");
        }
    }
}
