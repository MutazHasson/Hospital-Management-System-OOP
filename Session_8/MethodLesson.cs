using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8
{
    public class MethodLesson
    {
        static void Main(string[] args)
        {
            //CountToTen();
            Console.WriteLine("I am going to go into a method");
            DoSomethingGreat();
            Console.WriteLine("I am returnedfrom the method.");
            //GetNumberFromUser();
            //CalculatePlayerScore();
            MultiplyNumber(4, 5);
        }




        // Void keyword means a method doesnt return anything
        static void CountToTen()
        {
            for (int index = 1; index <= 10; index++)
            {
                Console.WriteLine(index);
            }
        }
        static void DoSomethingGreat()
        {
            Console.WriteLine("I am in the method, doing something great!");
          }

        // Returning method (int, float, bool, string ..etc) method will return a result of specific type
       //static int GetNumberFromUser()
       // {
       //     int usersNumber = 0;
       //     while (usersNumber < 1 || usersNumber > 10)
       //     {
       //         Console.WriteLine("Enter a number between 1 and 10: ");
       //         String userResponse = Console.ReadLine();
       //         usersNumber = Convert.ToInt32(userResponse);
       //     }
       //     return usersNumber;
       // }

        //static int CalculatePlayerScore()
        //{
        //    int livesLeft = 5;
        //    int underlingsDestroyed = 10;
        //    int minionsDestroyed = 8;
        //    int bossesDestroyed = 2;
        //    //If the player loses all their lives, they also lose all their points
        //    if(livesLeft == 0)
        //    {
        //        return 0;
        //    }
        //    return underlingsDestroyed * 10 + minionsDestroyed * 150 + bossesDestroyed * 1500;
        //}

        // Method multiply the number 
        public static int MultiplyNumber(int a, int b)
        {
            return a * b;
        }

        //WriteText method just like writeline
        public static string WriteText(string text)
        {
            return text + "\n";
        }
    }
}


