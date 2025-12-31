using Session_8.Hospital_Management_System.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Hospital_Management_System.Classes
{
    public class Doctor: AEmployeeBase
    {

        // Additional properties specific to Doctor
        public int OverTimeHours { get; set; } // Property for overtime hours
        //public decimal ExtraOperationsBonusAmount { get; set; } // Property for extra operations bonus amount

        public Doctor(int id, string name, decimal basicSalary, int overTimeHours) : base(id, name, basicSalary)
        {
            OverTimeHours = overTimeHours;
            //ExtraOperationsBonusAmount = extBonAmount;
        }


        // Mothods CalculateSalary
        public override decimal CalculateSalary()
        {
            decimal result;
            result = BasicSalary + (OverTimeHours * 10);
            return result;
        }

        // We can create over loaded method for CalculateSalary if needed
        public decimal CalculateSalary(decimal extBonAmount)
        {
            return CalculateSalary() + extBonAmount;
        }

        // another method Extra operations bonus
        //public decimal ExtraOperationsBonus(decimal bonusAmount)
        //{
        //    return CalculateSalary() + bonusAmount;
        //}
    }
}
