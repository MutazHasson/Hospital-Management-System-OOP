using Session_8.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Classes
{
    // This class make inheritance from abstract class PaymentServiceBase
    public class VisaPayment : PaymentServiceBase
    {
        public VisaPayment(): base("Visa") { }
        public override void ExcutePayment(decimal amount)
        {
            // through base we can access all members in parents class, just functions
            base.Log(amount);// with base we can access functions of parent class
            Console.WriteLine($"Paid {amount} using Visa");
        }
        // What is override keyword?
        // The override keyword is used to extend or modify a virtual/abstract method, property,
        // indexer, or event of a base class in derived class.
        // Here we are overriding Validate function of parent class
        // so we need to use override keyword
        // Also in parent class we need to use virtual keyword before function definition
        // to allow derived classes to override it. 
        // If we do not use virtual in parent class, we cannot override it in derived class
        // Overriding means providing a new implementation of a function in derived class, in another
        // word changing the behavior of function in derived class.  or ignore the implementation
        // of parent class and provide our own implementation
        protected override void Validate(decimal amount) // Now we change the function using override and virtual
        {
            if (amount < 10)
            {
                // here we are throwing an exception if amount is less than 10
                //base.Validate(amount); // we can also call parent class implementation using base
                // but in this case we dont need to call it because we are changing the behavior    
                throw new Exception("Invalid Amount");
            }
        }
    }
}
