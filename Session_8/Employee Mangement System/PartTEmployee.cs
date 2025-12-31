using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Employee_Mangement_System
{
    // New class for part-time employee for Testing purpose
    public class PartTEmployee: AEmployeeBase
    {
        // Creating a constructor 
        public PartTEmployee() : base("PartTimeEmployee")
        {
        }
        // Implementing the abstract method from base class
        public override void ExecuteEmployeeDetail(int id, string name, decimal baseSalary)
        {
            Console.WriteLine($"Executing Part-Time Employee Details for ID={id}, Name={name}, Base Salary={baseSalary}");
        }
    }
}
