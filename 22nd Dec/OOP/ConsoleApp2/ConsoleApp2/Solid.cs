using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Solid
    {
    }
    class SalaryService
    {
        public void CalculateSalary()
        {
            Console.WriteLine("Calculating salary");
        }
    }

    class EmployeeRepository
    {
        public void Save()
        {
            Console.WriteLine("Saving employee to database");
        }

        // Update, Delete data
        // Execute a stored procedure
        // Execute a function
    }

    class EmailService
    {
        public void SendEmail()
        {
            Console.WriteLine("Sending email");
        }

        // Draft Email
        // Get Email Approval
    }


    // OCP - Open/Closed Principle

    class ReportService
    {
        public void Generate(string reportType)
        {
            if (reportType == "PDF")
            {
                Console.WriteLine("Generating PDF report");
            }
            else if (reportType == "Excel")
            {
                Console.WriteLine("Generating Excel report");
            }
            // Adding new functionality by modifying existing code
            // breaks the OCP
            else if (reportType == "CSV")
            {
                Console.WriteLine("Generating CSV report");
            }
        }
    }
}