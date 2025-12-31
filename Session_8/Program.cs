//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//// Methods 
//static void Main(string[] args)
//{
//    CountToTen();
//}





//static void CountToTen()
//{
//    for (int index = 1; index <= 10; index++)
//    {
//        Console.WriteLine(index);
//    }
//}

using Session_8;
using Session_8.Classes;
//using Session_8.Employee_Mangement_System;
using Session_8.EMS.Abstracts;
using Session_8.EMS.Classes;
using Session_8.Hospital_Management_System.Abstracts;
using Session_8.Hospital_Management_System.Classes;
using Session_8.Interfaces;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;
using static System.Console;//I have statically importated Console type so i dont need to use it anymore
                            // I will use the method directly WriteLine, Readline ...etc

// error cause methode is private by default
//MethodLesson.CountToTen();
//MethodLesson.DoSomethingGreat();
//MethodLesson.CountToTen();
//float x = MethodLesson.GetSquare(223);
//Console.WriteLine(x);
//int m = MethodLesson.MultiplyNumber(3, 5);
////Console.WriteLine(m);
//string text1 = MethodLesson.WriteText("Hello World, this is a method");
//WriteLine(text1);

//Random random = new Random();
//int nextRandomNumber = random.Next();
//WriteLine(nextRandomNumber);

//int dieRoll = random.Next(6) + 1;
//WriteLine(dieRoll);

//// Constructors
//int seed = 5000;
//Random random1 = new Random(seed);
//int rdn = random1.Next();
//WriteLine(rdn);


//creating a list 
//int[] arr = { 1, 2, 3, 4}
//;

//int total = 0;
//for (int i = 0; i < arr.Length; i++)
//{
//    total += arr[i];
//}
//WriteLine("Sum of array is " + total);

//// Find largest number in array
//int[] array_1 = { 5, 12, 3, 9 };
//int largestNum = array_1[0];

//for (int i = 0; i < array_1.Length; i++)
//{
//    if (array_1[i] > largestNum)
//    {
//        largestNum = array_1[i];
//    }
//}
//WriteLine(largestNum);

////Count even number
//int[] arr1 = { 2, 5, 8, 11, 14 };

//int evenNumbers = arr1[0];

//for (int i = 0; i < arr1.Length; i++)
//{
//    evenNumbers = arr1[i] % 2;
//    if (evenNumbers == 0)
//    {
//        WriteLine(evenNumbers);
//    }

//}


//Vehicles tesla = new Vehicles
//{
//    Id = "38489",
//    Model = "2023",
//    Brand = "tesla",
//    Color = "White"
//};




//Vehicles jeeb = new Vehicles
//{
//    Id = "323489",
//    Model = "2022",
//    Brand = "jeeb",
//    Color = "black"
//};

//Vehicles hunda = new Vehicles
//{
//    Id = "38423",
//    Model = "2023",
//    Brand = "hunda",
//    Color = "silver"
//};


//tesla.PrintCarInfo();
//jeeb.PrintCarInfo();
//hunda.PrintCarInfo();
//tesla.PrintCarInfo(34);

//tesla.PrintCarInfo();

//IVehicles tesla2 = new IVehicles();// we cant create an instance or object form interface class

//CashPaymentServices cashPayment = new CashPaymentServices();

// Polymorphisim: We use Interface class IPayment and then obj and assign to Constructor
// Polymorphisim is creating an object with different ways for example instead of Cashpaymentserv
// we can use VisaPaymentSr
// Both of Visa and Cash inherint from base and base inherinnt from Interface IPaymentServices
// We can say Visa and Cash inherint characteristic of IPaymentServices
//IPaymentServices paymentServices = new CashPaymentServices();
//paymentServices.Pay(234.43m);

//Helper.PrintMessage("Static Class Example");

//int sum = Helper.Add(10, 20);
//WriteLine($"Sum is: {sum}");
//Helper.AutoId();

// Using extension method
//string myString = "Hello";
//bool isEmpty = myString.IsNullOrEmpty();
//WriteLine($"Is the string null or empty? {isEmpty}");


WriteLine("****************************");

//IEmployeeMSystem employee1 = new PartTEmployee();
//employee1.EmployeeDetails(533, "Nada", 1333m);

// Using Optional Parameters with Default Values and Named Arguments\name is required parameter
//OptionalParametersExample.Greet("Mustafa", "Moin", "??", "Jordan");


// Creating objects using Polymorphisim concept
//Employee emp1 = new Developer() { 
//    Id = 1, 
//    Name = "Alice", 
//    BasicSalary = 3000m, 
//    OverTimeHours = 10 
//};


// Another to create an object through constructor
// First we create the object from in base class Employee (abstract class) then we call the derived class constructor Developer
Employee emp1 = new Developer(1, "Alice", 3000m, 10);
Employee emp3 = new Manager(3, "Charlie", 3500m, 15);
WriteLine("Developer Details:");
Console.WriteLine(emp1.DisplayEmployeeDetails());
WriteLine($"Calculated Salary: {emp1.CalculateSalary()}\n"); // we can access CalculateBonus cause emp1 is from Developer class
// Casting emp1 to Developer to access CalculateBonus method
//Employee dev = emp1 as Developer; //No need casting if we use (Developer)emp1


Console.WriteLine("****************************");
WriteLine("Manager Details:");
Console.WriteLine(emp3.DisplayEmployeeDetails());
WriteLine($"Calculated Salary: {emp3.CalculateSalary()}");

// Reason for casting here, we cant access CalculateSalary with extra bonus method 
// and why cause CalcuSalaryWitExtraBonus overloaded method in Manager class NOT in base class Employee
// Make casting for manager class to access its own method
// we cant access CalculateSalary with extra bonus cause emp3 is from base class Employee
// so we need to cast it to Manager class to access its own method
// we can do it in two ways 
// First way 
//Manager mgr = emp3 as Manager;
//if (mgr != null)
//{
//    decimal totalSalaryWithBonus = mgr.CalculateSalary(500); // extra bonus 500
//    WriteLine($"Total Salary with Extra Bonus: {totalSalaryWithBonus}\n");
//}
//else
//{
//    WriteLine("Casting failed.");
//}
// Second way
// while casting we need to use (Manager) before emp3
// so we are telling the compiler that we are sure emp3 is from Manager class
// what is the second way
// Following is the second way
Manager mgr = (Manager)emp3;
decimal totalSalaryWithBonus = mgr.CalculateSalary(500); // extra bonus 500
WriteLine($"Total Salary with Extra Bonus: {totalSalaryWithBonus}\n");
WriteLine("****************************\n");
// We can create a list of employees and add different types of employees
//List<Employee> employees = new List<Employee>
//{
//    new Developer(2, "Bob", 3200m, 8),
//    new Manager(4, "Diana", 4000m, 20),
//    new Developer(5, "Eve", 2800m, 12)
//};
AEmployeeBase doctor1 = new Doctor(233, "Dr. Bob", 2340m, 3); // The reasons for previous error I have 2 folders with same abstract class name AEmployeeBase In EMS and HMS
WriteLine("Doctor Details:");
Console.WriteLine(doctor1.DisplayEmployeeDetails());
//WriteLine($"Calculated Salary: {doctor1.CalculateSalary(23)}\n");// An error, to solve it we need to make casting to Doctor class
Doctor doc = doctor1 as Doctor;
if (doc != null)
{
    decimal totalSalaryWithOvertime = doc.CalculateSalary(45); // extra bonus 50
    WriteLine($"Total Salary with Overtime: {totalSalaryWithOvertime}\n");
}
else
{
    WriteLine("Casting failed.");
}

// Creating Nurse object
AEmployeeBase nurse1 = new Nurse(344, "Nurse Alice", 1800m);
WriteLine("Nurse Details:");
Console.WriteLine(nurse1.DisplayEmployeeDetails());
WriteLine($"Calculated Salary: {nurse1.CalculateSalary()}\n");


