using Session_8.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Classes
{
    // we can create multi inheritance through interface, now we can add ElectricCar, UserInt etc
    // Fields are not allowed in interface (Properties YES, Fields No)
    public class Vehicles: IVehicles
    {
        //pubblic int Myproperty;
        public string Id { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        // Encapsulation 
        private string _Brand {  get; set; }
        public string Brand {
            get  // Get value backa after modification
            {
                return _Brand;
            }
            set  // modify value for validation
            {
                if (value != "tesla" && value != "hunda" && value != "jeeb")
                {
                    throw new InvalidOperationException("This model not supported");
                } else
                {
                    _Brand = value;
                }
                
            }
        }
        



        // Methods or functions using over load concept
        // PrintCarInfo No Parameter
        public void PrintCarInfo()
        {
            Console.WriteLine($"Car ID: {Id}\nCar Model: {Model}\nCar Brand: {Brand}\nColor: {Color}\n");
        }

        // PrintCarInfo with string
        public void PrintCarInfo(string name)
        {
            Console.WriteLine($"Hello {name}");
        }

        // PrintCarInfo with int
        public void PrintCarInfo(int price)
        {
            Console.WriteLine($"Car Price {price}");
        }

        // PrintCarInfo with 2 Parameter / string 
        public void PrintCarInfo(string str1, string str2)
        {
            Console.WriteLine($"First string {str1}\n Second string {str2}");
        }
    }
}
