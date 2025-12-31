using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.EMS.Interfaces
{
    public interface IBonusServices
    {
        // Method to calculate bonus
        // No implementation here, only the signature
        // قم باستخدام هذا لاجبار Developer class على انشاء هذا الميثود 
        // Developer class يرث من IBonusServices interface this lets us force Developer class to implement this method
        // Note: no mattter how many classes implement this interface, each class must provide its own implementation of CalculateBonus method
        // اما Manager class فلا يرث من IBonusServices interface
        // لان ال Manager لا يحتاج الى Bonus
        public decimal CalculateBonus();

        // We can add more method signatures related to bonus services if needed
        //public decimal CalculateBonus(decimal amount);
        //For example, we can add another method signature that takes an amount parameter
        // In our case, we can add CalculatSalaryWithExtraBonus in Manager class directly
        //public decimal CalculateBonus(decimal amount);
    }
}



// Abstract class vs Interface
// Abstract class: Gather related properties and methods of classes into a single unit
// Interface: Define a contract that classes must follow without dictating how they should implement it
// Use abstract class when you have a base class that should provide common functionality to derived classes
// Use interface when you want to define a contract that multiple unrelated classes can implement