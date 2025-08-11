using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanySystem;

namespace CompanySystem
{
    public class Employee : Person
    {
        public string Company;
        public double SalaryPerHour;
        public int Hours;
        public int Experience;

        public virtual void CalculateSalary()
        {
            double total = SalaryPerHour * Hours;
            Console.WriteLine($"{this} maaşı: {total} AZN");
        }
    }
}

