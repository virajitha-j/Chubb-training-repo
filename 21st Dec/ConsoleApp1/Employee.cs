using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public string Department { get; set; }
        public int Salary { get; set; }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Salary: {Salary}");
        }
    }

    internal class Calculator
    {
        public int a {  get; set; }
        public int b { get; set; }
        public void Add(int a,int b)
        {
           Console.WriteLine($"Sum is {a + b}");
        }

        public void Subtract(int a,int b)
        {
            Console.WriteLine($"Difference is {a - b}");
        }

        public void Multiply(int a,int b)
        {
            Console.WriteLine($"Product is {a * b}");
        }

        public void Division(int a,int b)
        {
            Console.WriteLine($"Remainder is {a / b}");
        }
    }
}
