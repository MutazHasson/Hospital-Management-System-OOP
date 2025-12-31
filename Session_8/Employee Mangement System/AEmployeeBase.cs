using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Employee_Mangement_System
{
    public abstract class AEmployeeBase : IEmployeeMSystem
    {

        //Field
        public string EmployeeType;
        // Constructor
        public AEmployeeBase(string employeeType)
        {
            EmployeeType = employeeType;
        }
        // Implementing the interface method in abstract class
        // This method name should be same as in interface
        public void EmployeeDetails(int id, string name, decimal baseSalary)
        {
            //Console.WriteLine("Employee Details");
            ValidateEmployeeData(id, name, baseSalary); // Calling validate method to validate data first 
            if (EmployeeType == "Manager" || EmployeeType == "Developer")
            {
                ExecuteEmployeeDetail(id, name, baseSalary); // Calling excute method to excute employee details 
            } else {
                Console.WriteLine("New Employee type");
                LogEmployeeData(id, name, baseSalary);
            }

             
        }

        // Creating validate method
        // I will use here virtual keyword, cause I may need to override it in derived class
        protected void ValidateEmployeeData(int id, string name, decimal baseSalary)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Employee ID should be greater than 0");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Employee name cannot be empty");
            }
            if (baseSalary < 233)
            {
                throw new ArgumentException("Amount should be greater than 0");
            }
            else
            {
                Console.WriteLine("Employee Data is Valid");
            }
        }

        // Excute method
        public abstract void ExecuteEmployeeDetail(int id, string name, decimal baseSalary);
       

        // Creating log method
        protected virtual void LogEmployeeData(int id, string name, decimal baseSalary)
        {
            Console.WriteLine($"\nEmployee type: {EmployeeType}\nEmployee ID: {id}\nName: {name}\nTotal Salary: {baseSalary}\n");
        }

    }

}
