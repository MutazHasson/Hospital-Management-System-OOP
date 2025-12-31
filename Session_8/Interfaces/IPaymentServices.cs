using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Interfaces
{
    public interface IPaymentServices
    {
        // First thing create Interface class, then abstract class
        // Declaring value in interfaces
        // We can not create constructor in interface
        public void Pay(decimal amount);
    }
}


//what is interface? and why we need it?
// An interface is a contract that defines a set of methods and properties that a class must implement.
// Interfaces are used to achieve abstraction and multiple inheritance in C#.
// We need interfaces for several reasons:
// 1. Abstraction: Interfaces allow us to define a contract without specifying the implementation details.
// 2. Multiple Inheritance: C# does not support multiple inheritance for classes, but a class can implement multiple interfaces.
// 3. Loose Coupling: Interfaces help in reducing the dependency between classes, making the code more flexible and maintainable.
// 4. Polymorphism: Interfaces enable polymorphic behavior, allowing different classes to be treated uniformly based on the interface they implement.
// Example of interface usage:
public interface IPaymentService
{
    void Pay(decimal amount);
}




// Another example with implementation
// and two classes implementing the interface
public class PayPalPayment : IPaymentService
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} using PayPal");
    }
}
public class CreditCardPayment : IPaymentService
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} using Credit Card");
    }
}
// In this example, both PayPalPayment and CreditCardPayment classes implement the IPaymentService interface,
// providing their own implementation of the Pay method. This allows us to use different payment methods interchangeably
// through the IPaymentService interface, promoting flexibility and maintainability in the code.
// Note: Interfaces can also contain properties, events, and indexers, but they cannot contain fields or constructors.
// Also, all members of an interface are public by default, and we do not need to specify the access modifier.
// Interfaces cannot have any implementation, they only define the signature of methods and properties.
// In C# 8.0 and later, interfaces can have default implementations for methods using the 'default interface methods' feature.
// However, this feature should be used judiciously to avoid confusion and maintain clarity in the code.
// Example of interface with property and event
public interface ILogger
{
    string LogLevel { get; set; }
    event EventHandler<LogEventArgs> LogWritten;
    void Log(string message);
}
// Example of LogEventArgs class
public class LogEventArgs
{
}
// In this example, the ILogger interface defines a property LogLevel, an event LogWritten,
// and a method Log. Any class that implements the ILogger interface must provide implementations for these members.
// Interfaces are a powerful feature in C# that promote good design principles and help in building robust and maintainable applications.

