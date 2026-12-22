using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Calculator
    {
        public int Add(int a ,int b)
        {
            return a + b;
        }

        public int Add(int a, int b,int c)
        {
            return a + b + c;
        }

        public double Add(double a, double b)
        {
            return a + b;
        }
        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }
        public double Multiply(int a, int b)
        {
            return a * b;
        }

        public int Division(int a,int b)
        {
            return (a / b);
        }

        public double Division(double a, double b)
        {
            return (a / b);
        }
    }

}
