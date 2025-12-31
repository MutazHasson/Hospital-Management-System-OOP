using Session_8.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Classes
{
    public class CashPaymentServices : PaymentServiceBase
    {
        //public CashPaymentServices(string providerName) : base(providerName)
        //{
        //}

        public CashPaymentServices( ) : base("Cash") { }

        // we have to use override in abstract function
        public override void ExcutePayment(decimal amount)
        {
            Console.WriteLine($"Cash payment {amount} JOD");
        }

        // we can create Constructor Just like overload: example
        //public CashPaymentServices() { }

        // Constuctor with parameter We call it argumental constructor
        // Constructor should be same as name of class
        // We can create constructor in abstract class
        //public CashPaymentServices(decimal amount) { }

        // Constructor with 2 parameter 
        //public CashPaymentServices(string currencyCode, string country) { }

        // and so on
        //public CashPaymentServices(int num2, int num3) { }
    }
}

// Override are not used only in abstract methods, we can also use it in virtual methods among classes 
// between parent and child classes 
