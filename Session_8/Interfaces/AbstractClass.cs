using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Interfaces
{
    // abstract class
    public abstract class AbsVechicles
    {
        // In abstract we can create both fields and properities
        public int MyProperty; // YES
        public abstract void PrintCarInfo(string str1, string str2);
        // Abstract Class allow declaration and implementation 
        // We use it, when we have many server share same function 
        public void PrintCarInfo(String insuranceCap) // declaring
        {
            Console.WriteLine(insuranceCap); // Implementing
        }
    }
}
