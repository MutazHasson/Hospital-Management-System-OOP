using Session_8.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Abstraction
{
    public abstract class PaymentServiceBase : IPaymentServices
    {

        // filed 
        public string ProviderName;
        // When we create an object, first excuation will be through Constructor PaymentServiceBase
        // Here it determines through providerName, which payment method will be used
        public PaymentServiceBase(string providerName)
        {
            ProviderName = providerName;
        }
        // Pay function
        public void Pay(decimal amount)
        {
            Validate(amount);  // First: Check amount IsValid
            ExcutePayment(amount);// Second: Choose which method of payment Cash or Visa
            Log(amount); // Print the Infos or what happens at the end
        }

        // Validation function, make sure that we have valid data 
        // I will make private function, cause i will them just here
        protected virtual void Validate(decimal amount) 
        { 
            if (amount < 0)
            {
                throw new ArgumentException("Amount should be greater than 0");           
            }
        }
        // Creating abstact function WHY, cause I have 2 ways of payments Cash and Visa
        // Cause Cash and Visa dont have the same implementation
        // I can put it privat, cause I will use it out side the class
        public abstract void ExcutePayment(decimal amount);
        // Logo function
        protected void Log(decimal amount)// change to protected cause i want access it through only inherinted class
        {
            Console.WriteLine($"{ProviderName} payment of {amount}");
        }
    }
}


// Explanation about abstract class and abstract method
// An abstract class is a class that cannot be instantiated on its own and is meant to be inherited by other classes.
// It can contain abstract methods, which are methods without implementation that must be implemented by derived classes.
// In this example, PaymentServiceBase is an abstract class that implements the IPaymentServices interface.
// It contains an abstract method ExcutePayment that (must be implemented by any class that inherits from PaymentServiceBase) important point.
// The Pay method in the abstract class provides a common implementation for all payment services, while the specific payment logic is defined in the derived classes (like CashPaymentServices and VisaPayment).
// Abstract classes are useful when you want to (provide a common base class with shared functionality), while allowing derived classes to provide specific implementations for certain methods.
// Abstract methods are declared using the abstract keyword and do not have a body.
// They must be overridden in derived classes using the override keyword.
// Example of abstract class and abstract method usage is shown in the CashPaymentServices and VisaPayment classes.
