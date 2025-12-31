using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Classes
{
    // In C# 13.0 we can create static class using 'static' keyword (Helper class)
    // Static class cannot be instantiated and can only contain static members
    // Static classes are useful for grouping related utility functions or constants
    // Example: Math class in System namespace
    // Static class cannot have instance constructors
    // Static class is sealed by default
    // Static class cannot inherit from other classes or be inherited because they are sealed
    // Static class members are accessed using the class name
    // Example: Helper.PrintMessage("World");   
    // Static class itself an instance of static type or see it as one big object or instance that contains only static members
    // We can create static methods inside non-static class as well, however, static class can only contain static members
    // What is extension method??:
    // Extension methods are static methods that allow you to add new methods to existing types
    // without modifying their source code or creating a new derived type
    // Extension methods are defined in static classes and are called as if they were instance methods on the extended type
    // Example: public static class StringExtensions { public static bool IsNullOrEmpty(this string str) { return string.IsNullOrEmpty(str); } }
    // Usage: string myString = null; bool isEmpty = myString.IsNullOrEmpty();
    // Extension methods are a powerful feature in C# that enhance code readability and maintainability
    // what is difference between static class and extension method??
    // Static class is a class that can only contain static members, while extension methods are static methods that extend existing types
    // what is difference between null and empty string??
    // Null string means the string variable does not reference any object, while an empty string is a valid string object with no characters
    // Example: string nullString = null; string emptyString = "";
   
    public static class Helper
    {
        public static void PrintMessage(string message)
        {
            Console.WriteLine($"Hello, {message}");
            
        }
        // A static method to add two numbers
        public static int Add(int a, int b)
        {
            return a + b;
        }
        // A static method to generate a random ID
        public static void AutoId()
        {
            Random random = new Random();
            int id = random.Next(10000, 99999);
            Console.WriteLine($"Generated ID: {id}");
        }
    }

    // Example of an extension method
    public static class StringExtensions
    {
        // Extension method to check if a string is null or empty
        public static bool IsNullOrEmpty(this string str)
        {
            return string.IsNullOrEmpty(str);
        }
    }

    // What are optional parameters??
    // Optional parameters allow you to define default values for method parameters
    // This means that when calling the method, you can omit arguments for those parameters
    public static class OptionalParametersExample
    {
        // Method with optional parameters
        // 'name' is a required parameter, while 'greeting', 'punctuation', and 'country' are optional
        // Default values are provided for the optional parameters
        // If the caller does not provide values for these parameters, the default values will be used
        // 'country' is a nullable string parameter, allowing it to accept null values
        // We have to put optional parameters after required parameters
        public static void Greet(string name, string greeting = "Hello", string punctuation = "!", string? country = null)
        {
            Console.WriteLine($"{greeting}, {name}{punctuation}\nCountry: {country}");
        }
    }
}
