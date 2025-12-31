using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Employee_Mangement_System
{
    // This is wrong: I should start with abstract class Employee first, then create interface for bonus method only 
    // then for unique method used by certain employee types create separate interfaces for them
    // NOT SURE YET, BUT THIS IS MY UNDERSTANDING SO FAR
    public interface IEmployeeMSystem
    {
        // Interface method declarations
        
       void EmployeeDetails(int id, string name, decimal baseSalary);
    }
}
