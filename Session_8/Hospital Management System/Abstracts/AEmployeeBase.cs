using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Hospital_Management_System.Abstracts
{
    public abstract class AEmployeeBase
    {
        // This is a base class for employee in hospital management system
        // We can add common properties and methods for all employee types here
        public string Name { get; set; }
        public int Id { get; set; }
        public decimal BasicSalary { get; set; }

        // Constructor to initialize properties
        // We can use this constructor in derived classes to set common properties
        public AEmployeeBase(int id, string name, decimal basicSalary)
        {
            Id = id;
            Name = name;
            BasicSalary = basicSalary;
        }
        // method to display employee details
        public virtual string DisplayEmployeeDetails()
        {
            return $"Employee ID: {Id}\nName: {Name}\nBasic Salary: {BasicSalary}";
        }

        //Abstract method to calculate salary - must be implemented by derived classes
        // Here we provide a default implementation, but derived classes can override it
        // This allows flexibility for different employee types to have their own salary calculation logic
        // Making it virtual instead of abstract to provide a default implementation
        // Derived classes can override this method if needed // We can let it like this public abstract decimal CalculateSalary();
        public virtual decimal CalculateSalary()
        {
            return BasicSalary;
        }
    }
}

// Explanation: My Plan for this project is to create a Hospital Management System
// I started by creating an abstract class AEmployeeBase that will serve as a base class for all employee types in the hospital
// This class contains common properties like Name, Id, and BasicSalary
// It also has a method to display employee details and a virtual method to calculate salary
// Next, I will create derived classes for specific employee types like Doctor, Nurse, and Administrator
// Each derived class will inherit from AEmployeeBase and implement its own logic for calculating salary
// For example, the Doctor class might have additional properties like Specialty and ConsultationFee
// and override the CalculateSalary method to include these factors in the salary calculation   
// Similarly, the Nurse class might have properties like ShiftHours and OvertimePay
// and the Administrator class might have properties like Department and ManagementAllowance
// This structure allows for code reuse and flexibility in managing different employee types in the hospital management system
// I will also consider implementing interfaces for additional functionalities like bonus calculation if needed in the future
// I will create interfaces like FixedShiftHours and FixedAmountShift for nure class to enforce specific behaviors across different nurse types