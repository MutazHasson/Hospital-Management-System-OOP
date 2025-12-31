using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Interfaces
{  // In interface, we can only declare value, we cant make implimentation
    // we can not create an object from interface
    // we can put all functions here, but without implimenting them
    // first make declaration here, then do implementation inside the class
    public interface IVehicles
    { 
        public void PrintCarInfo(string str1, string str2);
        public void PrintCarInfo(int price);
        public void PrintCarInfo(string name);
        public void PrintCarInfo();
    }
}


