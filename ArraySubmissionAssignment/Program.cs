using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ArraySubmissionAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] stringArray = new string[] { "Hello", "this", "is", "an", "array" }; // Creates a string array with 5 elements
            string hereGoes = string.Join(" ", stringArray); // Joins the elements of the array into a string
            Console.WriteLine(hereGoes); // Prints the string so the user can see the complete array
            Console.WriteLine("\nPlease select a number between 0 and 4."); // Asks the user to select a number
            int numberChoice = Convert.ToInt32(Console.ReadLine()); // Converts the user's input to an integer
            Console.ReadLine(); // Waits for the user to press enter
            do // Loops until the user enters a number between 0 and 4
            {
                if (numberChoice < 0 || numberChoice > 4)
                {
                    Console.WriteLine("\nThat won't work. Please enter a number between 0 and 4."); // Error message if the user enters an invalid number
                    numberChoice = Convert.ToInt32(Console.ReadLine()); // Updates the value of numberChoice
                }
                Console.WriteLine(stringArray[numberChoice]); // Prints the corresponding element of the array based on the user's choice
                Console.ReadLine();
            }
            while (numberChoice < 0 || numberChoice > 4); // Continues the loop until the user enters a number between 0 and 4

            int[] numArray = new int[] { 500, 300, 100 }; // Creates an integer array with 3 elements
            Console.WriteLine("\nNext, please select a number between 0 and 2 and I'll give you a random number.");
            int numChoice = Convert.ToInt32(Console.ReadLine()); // Converts the user's input to an integer
            do // Loops until the user enters a number between 0 and 2
            {
                if (numChoice < 0 || numChoice > 2) // Checks if the user's input is between 0 and 2
                {
                Console.WriteLine("\nThat won't work. Please enter a number between 0 and 2.");
                numChoice = Convert.ToInt32(Console.ReadLine()); // Updates the value of numChoice
                
                }
                Console.WriteLine(numArray[numChoice]); // Prints the corresponding element of the array
                Console.ReadLine();

            }
            while (numChoice < 0 || numChoice > 2); // Continues the loop until the user enters a number between 0 and 2

            List<string> stringList = new List<string>(); // Creates a List of strings
            stringList.Add("Hello");
            stringList.Add("this");
            stringList.Add("is");
            stringList.Add("a");
            stringList.Add("list");
            Console.WriteLine("\nFinally, choose your favorite phrase by selecting a number from 0 to 4.");
            int listChoice = Convert.ToInt32(Console.ReadLine()); // Converts the user's input to an integer
            Console.ReadLine();
            do // Loops until the user enters a number between 0 and 4
            {
                if (listChoice < 0 || listChoice > 4)
                {
                    Console.WriteLine("That won't work. Please enter a number between 0 and 4."); // Error message if the user enters an invalid number
                    listChoice = Convert.ToInt32(Console.ReadLine()); // Updates the value of listChoice
                }
                Console.WriteLine(stringList[listChoice]); // Prints the corresponding element of the list
                Console.ReadLine();
            }
            while (listChoice < 0 || listChoice > 4); // Continues the loop until the user enters a number between 0 and 4
        }
    }
}
