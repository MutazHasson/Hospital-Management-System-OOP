using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Employee_Mangement_System
{
    public class DeveloperC : AEmployeeBase
    {
        // Creating a constructor 
        public DeveloperC() : base("Developer")
        {
        }
        // Implementing the abstract method from base class
        public override void ExecuteEmployeeDetail(int id, string name, decimal baseSalary)
        {
            Console.WriteLine($"Executing Developer Details for ID={id}, Name={name}, Base Salary={baseSalary}");
        }
    }
}
