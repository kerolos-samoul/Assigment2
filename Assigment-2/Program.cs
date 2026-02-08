using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1) Write a program that allows the user to enter a number then print it.
            //string input;
            //int Num;
            //do
            //{
            //    Console.WriteLine("Please enter an int number");
            //    input = Console.ReadLine();
            //} while (!(int.TryParse(input, out Num)));
            //Console.WriteLine($"You Entered Number {Num}");
            #endregion

            #region 2) Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen 
            //string Num = "Mariam123";
            //int result = Convert.ToInt32(Num);
            //Exception will happen due to characters
            #endregion

            #region 3) Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen
            //double a = 0.1;
            //double b = 0.2;
            //Console.WriteLine($"Sum = {a+b}");

            #endregion

            #region 4) Write C# program that Extract a substring from a given string.
            //string sentence = "Hello Mariam";
            //string subString = sentence.Substring(1, 3);
            //Console.WriteLine(subString);
            #endregion

            #region 5) Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            //int Num1 = 5;
            //int Num2 = 10;
            //Num1 = Num2;
            //Num2 = 6;
            //Console.WriteLine(Num1);
            //Console.WriteLine(Num2);

            #endregion

            #region 6) Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
            //int[] array1 = { 1, 2, 3, 4, 5 };
            //int[] array2 = array1;
            //array1[0] = 2;
            //Console.WriteLine(array1[0]);
            //Console.WriteLine(array2[0]);
            #endregion

            #region 7) Write C# program that take two string variables and print them as one variable 
            //string wordOne = "Hello";
            //string wordTwo = "Mariam";
            //Console.WriteLine($"{wordOne}{wordTwo}");

            #endregion

            #region 8) Which of the following statements is correct about the C#.NET code snippet given below?

            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            //Console.WriteLine(d);

            // a) A value 0 will be assigned to d.
            // b) A value 1 will be assigned to d.
            // c) A value -1 will be assigned to d.
            // d) The code reports an error.
            // e) The code snippet will work correctly if ! is replaced by Not.




            #endregion

            #region 9) Which of the following is the correct output for the C# code given below?

            // Console.WriteLine(13 / 2 + " " + 13 % 2);

            // a) 6.5 1
            // b)  6.5 0
            // c) 6 0
            // d)   6 1
            // e)  6.5 6.5


            #endregion

            #region 10) What will be the output of the C# code given below?

            //int num = 1, z = 5;


            //if (!(num <= 0))
            //    Console.WriteLine(++num + z++ + " " + ++z);
            //else
            //    Console.WriteLine(--num + z-- + " " + --z);

            //a) 5 6
            //b) 6 5
            //c) 6 6
            //d) 7 7

            #endregion
        }
    }
}
