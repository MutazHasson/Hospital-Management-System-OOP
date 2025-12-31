using Session_8.Hospital_Management_System.Abstracts;
using Session_8.Hospital_Management_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Hospital_Management_System.Classes
{
    public class Nurse: AEmployeeBase, IHEmployeeServices
    {
        // Additional properties specific to Nurse can be added here
        //int FixedHours { get; set; }// No need to add property for fixed hours, cause its method from interface
        // Constructor to initialize properties
        public Nurse(int id, string name, decimal basicSalary)
            : base(id, name, basicSalary) { }

        // Implementing FixedShiftHours method from IHEmployeeServices interface
        public int FixedShiftHours()
        {
            // Assuming a standard fixed shift hours for nurses
            return 8; // Example: 8 hours shift
        }
        // Implementing FixedAmountShift property from IHEmployeeServices interface
        public decimal FixedAmountShift()
        {
            // Assuming a standard fixed amount for each shift
            return 150.00m; // Example: $150 per shift

        }

        // Overriding the CalculateSalary method to include fixed shift amount
        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + FixedAmountShift();
            return result;
        }


    }
}
