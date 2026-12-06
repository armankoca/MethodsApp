using System;
using System.Collections.Generic;
using System.Text;

namespace Methods
{
    public class ConsoleMessages
    {
        public static void SayHi(string name)
        {
            Console.WriteLine($"Hello, {name}!");
            Console.WriteLine("I hope you are having a good day.");
        }

        public static void SayBye(string name)
        {
            Console.WriteLine($"Goodbye, {name}!");
            Console.WriteLine("I hope you have a good day.");
        }

        public static string GetUsersName()
        {
            Console.Write("What is your name?");
            string name = Console.ReadLine();
            return name;
        }

        public static (string firstName, string lastName) GetFullName()
        {
            Console.Write("What is your first name?");
            string firstName = Console.ReadLine();
            Console.Write("What is your last name?");
            string lastName = Console.ReadLine();
            return (firstName, lastName);
        }
    }
}
