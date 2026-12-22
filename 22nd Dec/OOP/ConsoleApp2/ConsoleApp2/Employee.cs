using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public decimal Salary { get; set; }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Salary: {Salary}");
        }
        public virtual void Work()
        {
            Console.WriteLine("Employee is Working");
        }
    }

    internal class Employee1
    {
        public int ID;
        public string Name;
        public string Department;
        public int Salary;
        public Employee1(int id, string name, string department, int salary)
        {
            ID = id;
            Name = name;
            Department = department;
            Salary = salary;
        }
    }

    internal class Employee2
    {
        private decimal salary;
        public decimal Salary
        {
            get
            {
                return salary;
            }
            set
            {
                if (value >= 0)
                {
                    salary = value;
                }
                else
                {
                    Console.Write("Invalid Salary\n");
                }
            }
        }
    }

    internal class Employee3
    {
        public string Name { get; set; }
        public Employee3(string name)
        {
            Name = name;
            Console.WriteLine("Employee constructor " + Name);

        }
    }

    abstract class Report
    {
        public string Title { get; set; } = "";

        public abstract void Generate();

        public void DisplayTitle()
        {
            Console.WriteLine($"Report: {Title}");
        }
    }

    class PdfReport : Report // Take the data and generate pdf
    {
        public override void Generate()
        {
            Console.WriteLine("Generating PDF report");
        }
    }

    class ExcelReport : Report // // Take the data and generate Excel
    {
        public override void Generate()
        {
            Console.WriteLine("Generating Excel report");
        }
    }


    class CsvReport : Report // Take the data and generate Csv
    {
        public override void Generate()
        {
            Console.WriteLine("Generating CSV report");
        }
    }





    // class with Payment method -- abstract class

    // GPAY class -- Payment method

    // Phonepe class -- Payment method

    // Amazonpay class -- Payment method

    // UI -- radio buttons -- phonepe -- dynamically -- 

    class Employee4
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }

    class Employee5 // Breaking SRP Principle
    {
        public void CalculateSalary()
        {
            Console.WriteLine("Calculating salary");
        }

        public void SaveToDatabase()
        {
            Console.WriteLine("Saving employee to database");
        }

        public void SendEmail()
        {
            Console.WriteLine("Sending email");
        }
    }

}
