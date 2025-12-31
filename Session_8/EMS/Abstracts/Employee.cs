using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.EMS.Abstracts
{

    // He started first with abstract class Employee NOT interface
    // Abstract class
    public abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal BasicSalary { get; set; }


        // Constructor, SO I CAN INITIALIZE PROPERTIES WHILE CREATING OBJECT
        public Employee(int id, string name, decimal basicSalary)
        {
            Id = id;
            Name = name;
            BasicSalary = basicSalary;
        }


        // Function to print employee details
        public  virtual string DisplayEmployeeDetails()
        {
            return $"Employee ID: {Id}\nName: {Name}\nBasic: {BasicSalary}";
        
        }

        // Abstract method to calculate salary - must be implemented by derived classes
        // Abstract method 
        public abstract decimal CalculateSalary();
    }

}
