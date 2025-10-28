/* Assignment 10.2.4
4. Write a program in C# Sharp to create a list of numbers and display numbers greater than 80.
Test Data :
The members of the list are :
55 200 740 76 230 482 95
Expected Output :
The numbers greater than 80 are :
200
740
230
482
95
*/
namespace Assignment_10._2._4
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Program
    {
        public static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 55, 200, 740, 76, 230, 482, 95 };

            var filteredNumbers = from num in numbers
                                  where num > 80
                                  select num;

            Console.WriteLine("The numbers greater than 80 are:");
            foreach (var number in filteredNumbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}