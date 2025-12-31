using Session_8.EMS.Abstracts;
using Session_8.EMS.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.EMS.Classes
{
    public class Developer: Employee, IBonusServices
    {
        public int OverTimeHours { get; set; }// Property for overtime hours 

        // Constructor to initialize properties including base class properties
        public Developer(int id, string name, decimal basicSalary, int overTimeHours)
            : base(id, name, basicSalary)
        {
            OverTimeHours = overTimeHours;
        }

        // overriding the abstract method to calculate salary
        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + (OverTimeHours * 10) + CalculateBonus();
            return result;
            //decimal overtimeRate = 20; // Assuming a fixed overtime rate
            //decimal overtimePay = OverTimeHours * overtimeRate;
            //return BasicSalary + overtimePay;
        }

        // Bonus: Method  add to developer
        public decimal CalculateBonus()
        {
            //decimal result;
            //result = Convert.ToDecimal(CalculateSalary) + 200;
            return 200; // Fixed bonus for developers
            // This is case, we have to make an interface for bonus calculation, so when we call
            // developer class, we can call bonus method from interface
        }

        // Create method to display developer details
        public override string DisplayEmployeeDetails()
        {
            // We use base keyword to call the method from base class IMPORTANT
            return base.DisplayEmployeeDetails() + $"\nOver Time Hours: {OverTimeHours}\nBonus: {CalculateBonus()}\n";

        }
    }
}
