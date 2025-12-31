using Session_8.EMS.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.EMS.Classes
{
    public class Manager: Employee
    {
        
     

        // we dont have to make inheritance from IBonusServices interface, cause manager dont
        // have bonus method
        public int TeamSize { get; set; } // Property for team size
        // overriding the abstract method to calculate salary

        // Constructor to initialize properties including base class properties
        public Manager(int id, string name, decimal basicSalary, int teamSize)
            : base(id, name, basicSalary)
        {
            TeamSize = teamSize;
        }
        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + (TeamSize * 15);
            return result;
            //decimal teamAllowance = 30; // Assuming a fixed allowance per team member
            //decimal teamPay = TeamSize * teamAllowance;
            //return BasicSalary + teamPay;
        }

        // 
        public decimal CalculateSalary(decimal extraBounuas)
        {
            //decimal result;
            return CalculateSalary() + extraBounuas;
            //return result;
        }

        // Create method to display manager details
        public override string DisplayEmployeeDetails() {
            // We use base keyword to call the method from base class IMPORTANT
            return base.DisplayEmployeeDetails() + $"\nTeamSize: {TeamSize}";

        }
    }
}
