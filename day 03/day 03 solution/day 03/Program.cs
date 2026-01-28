using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace day_03
{
    class Person
    {
        public string Name;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem 01
            //Console.Write("Enter a number: ");
            //string input = Console.ReadLine();

            //try
            //{
            //    int result1 = Convert.ToInt32(input);
            //    Console.WriteLine($"Convert.ToInt32: {result1}");

            //    int result2 = int.Parse(input);
            //    Console.WriteLine($"int.Parse: {result2}");
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Error: Invalid format.");
            //}
            //catch (OverflowException)
            //{
            //    Console.WriteLine("Error: Number out of range.");
            //}
            //catch (ArgumentNullException)
            //{
            //    Console.WriteLine("Error: Input is null.");
            //}
            #endregion

            #region Question1:
            //int.Parse throws an ArgumentNullException when receiving null,
            //whereas Convert.ToInt32 returns 0 without throwing an error 
            #endregion

            #region problem 02
            //Console.Write("Enter a number: ");
            //string input = Console.ReadLine();

            //if (int.TryParse(input, out int result))
            //{
            //    Console.WriteLine($"Valid number: {result}");
            //}
            //else
            //{
            //    Console.WriteLine("Error: Invalid input.");
            //}
            #endregion

            #region Question2:

            //TryParse is recommended because it handles invalid input
            //by returning false instead of crashing the program with an exception,
            //making it much more efficient and user-friendly.

            #endregion

            #region problem 03
            //object variable;

            //variable = 42;
            //Console.WriteLine($"Int HashCode: {variable.GetHashCode()}");

            //variable = "Hello World";
            //Console.WriteLine($"String HashCode: {variable.GetHashCode()}");

            //variable = 99.99;
            //Console.WriteLine($"Double HashCode: {variable.GetHashCode()}");

            #endregion

            #region Question3:
            //The real purpose of GetHashCode() is to provide a numeric
            //value(hash code) that allows objects to be grouped and found quickly
            //in hash - based collections like Dictionary or HashSet. 
            #endregion

            #region problem 04
            //Person person1 = new Person();
            //person1.Name = "Original";

            //Person person2 = person1;

            //person1.Name = "Modified";

            //Console.WriteLine($"Value using person2: {person2.Name}");
            #endregion

            #region Question 4:
            //Reference equality signifies that two variables point to the
            //exact same memory address on the heap, ensuring they are the same
            //instance ather than just two different objects with matching data. 
            #endregion-----------

            #region problem 05
            //string text = "Hello";
            //Console.WriteLine($"Before - Value: {text}, HashCode: {text.GetHashCode()}");

            //text += " Hi Willy";
            //Console.WriteLine($"After  - Value: {text}, HashCode: {text.GetHashCode()}");
            #endregion

            #region Question5:
            //String is immutable to ensure thread safety, enhance
            //security by preventing unauthorized changes to sensitive data like file
            //paths, and optimize memory through string pooling where multiple
            //variables share the same memory address. 
            #endregion

            #region problem 06
            //StringBuilder sb = new StringBuilder("Hi Willy");
            //Console.WriteLine($"Before - Value: {sb}, HashCode: {sb.GetHashCode()}");

            //sb.Append(" - Welcome to C#");
            //Console.WriteLine($"After  - Value: {sb}, HashCode: {sb.GetHashCode()}");
            #endregion

            #region Question 6: 
            //StringBuilder addresses inefficiencies by using a mutable
            //internal buffer(character array) that allows text to be modified inplace,
            //preventing the constant memory allocation and copying required
            //by string immutability. 
            #endregion

            #region Question 7 :
            //StringBuilder is faster because it performs modifications on
            //a single memory block instead of creating a new object for every
            //change, significantly reducing the workload on the Garbage Collector. 
            #endregion

            #region problem 07
            //Console.Write("Enter first number: ");
            //int input1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //int input2 = int.Parse(Console.ReadLine());

            //int sum = input1 + input2;

            //Console.WriteLine("Concatenation: Sum is " + input1 + "+" + input2 + " = " + sum);

            //Console.WriteLine(string.Format("Composite Formatting: Sum is {0}+{1} = {2}", input1, input2, sum));

            //Console.WriteLine($"String Interpolation: Sum is {input1}+{input2} = {sum}");
            #endregion

            #region Question 8: 
            //String Interpolation(the $ syntax) is the most used method
            //because it is highly readable, allows writing variables directly inside the
            //string, and is checked by the compiler for better performance and
            //fewer errors. 
            #endregion

            #region problem 08
            //StringBuilder sb = new StringBuilder("Hello");

            //sb.Append(" World");
            //Console.WriteLine(sb);

            //sb.Replace("World", "C#");
            //Console.WriteLine(sb);

            //sb.Insert(6, "Awesome ");
            //Console.WriteLine(sb);

            //sb.Remove(0, 6);
            //Console.WriteLine(sb);
            #endregion

            #region Question 9:
            //StringBuilder uses a dynamic internal buffer(a character
            //array) that allows characters to be added or changed directly in
            //memory without creating new objects until the buffer's capacity is
            //reached.Unlike strings, which create a new copy in the heap for every
            //single change, StringBuilder simply expands its existing array, making it
            //much more memory-efficient for high-frequency updates. 
            #endregion
        }




    }
}
