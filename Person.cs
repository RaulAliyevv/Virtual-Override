using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;

namespace CompanySystem
{
    public class Person
    {
        public string Name;
        public string Surname;

        public override string ToString()
        {
            return $"{Name} {Surname}";
        }
    }
}
