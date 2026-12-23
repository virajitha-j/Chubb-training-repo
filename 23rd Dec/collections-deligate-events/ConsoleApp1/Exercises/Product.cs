using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exercises
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Designation { get; set; } = "";
    }
    internal class Ticket
    {
        public int TicketId { get; set; }
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
