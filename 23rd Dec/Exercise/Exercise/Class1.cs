using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
    internal class TemperatureSensor
    {
        public double Temperature { get; set; }

        // Event declaration
        public event Action TemperatureExceeded;

        // Update temperature
        public void UpdateTemperature(double temperature)
        {
            Temperature = temperature;
            Console.WriteLine($"\nTemperature: {Temperature}C");

            if (Temperature > 40)
            {
                TemperatureExceeded?.Invoke();
            }
        }

        // Subscriber 1
        public void SendAlert()
        {
            Console.WriteLine("Alert.Temperature exceeded 40C.");
        }

        // Subscriber 2
        public void LogTemperature()
        {
            Console.WriteLine($"Temperature {Temperature}C recorded in log.");
        }
    }
    internal class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public int CourseId { get; set; }
    }

    internal class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
    }

    internal static class StringExtensions
    {
        // Count words
        public static int WordCount(this string text)
        {
            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        // Reverse a string
        public static string ReverseText(this string text)
        {
            char[] chars = text.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        // Check palindrome
        public static bool IsPalindrome(this string text)
        {
            string reversed = text.ReverseText();
            return text.Equals(reversed, StringComparison.OrdinalIgnoreCase);
        }

        // Remove spaces
        public static string RemoveSpaces(this string text)
        {
            return text.Replace(" ", "");
        }
    }
    internal class SupportTicket
    {
        public int TicketId { get; set; }
        public string Description { get; set; } = "";
        public int Priority { get; set; }
        public string Status { get; set; } = "";
    }
    internal class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message)
        {
        }
    }
    internal class Class1
    {
        //EXERCISE 1
        /*
        List<Product> products = new List<Product>()
        {
            new Product { Id=101, Name="Laptop", Category="Electronics", Price=55000, Quantity=10 },
            new Product { Id=102, Name="Mouse", Category="Accessories", Price=800, Quantity=20 },
            new Product { Id=103, Name="Keyboard", Category="Accessories", Price=1500, Quantity=15 },
            new Product { Id=104, Name="Monitor", Category="Electronics", Price=12000, Quantity=5 },
            new Product { Id=105, Name="Webcam", Category="Accessories", Price=3000, Quantity=3 },
            new Product { Id=106, Name="Tablet", Category="Electronics", Price=25000, Quantity=8 }
        };

        // 1. Products priced above 5000
        public void DisplayExpensiveProducts()
        {
            var result = products.Where(p => p.Price > 5000);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
        }

        // 2. Display only product names
        public void DisplayProductNames()
        {
            var names = products.Select(p => p.Name);

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }

        // 3. Sort by price in descending order
        public void SortByPrice()
        {
            var result = products.OrderByDescending(p => p.Price);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
        }

        // 4. Display three most expensive products
        public void TopThreeProducts()
        {
            var result = products.OrderByDescending(p => p.Price).Take(3);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
        }

        // 5. Group products by category
        public void GroupByCategory()
        {
            var groups = products.GroupBy(p => p.Category);

            foreach (var group in groups)
            {
                Console.WriteLine(group.Key);

                foreach (var p in group)
                {
                    Console.WriteLine(p.Name);
                }
            }
        }

        // 6. Average product price
        public void AveragePrice()
        {
            Console.WriteLine("Average price: " + products.Average(p => p.Price));
        }

        // 7. Total inventory value
        public void TotalInventoryValue()
        {
            decimal total = products.Sum(p => p.Price * p.Quantity);

            Console.WriteLine("Total inventory value: " + total);
        }

        // 8. Products with quantity below 5
        public void LowStockProducts()
        {
            var result = products.Where(p => p.Quantity < 5);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - Quantity: {p.Quantity}");
            }
        }
        */

        //EXERCISE 2

        /*
        public delegate double DeliveryCharge(double distance);

        // 1. Calculate delivery charge using the delegate
        public void CalculateDelivery(double distance, DeliveryCharge charge, string type)
        {
            double cost = charge(distance);
            Console.WriteLine($"{type} Delivery Charge: {cost}");
        }

        public void DisplayCharges()
        {
            double distance = 25;

            // 2. Calculate charges using lambda expressions
            DeliveryCharge standard = distance => distance * 10;
            DeliveryCharge express = distance => distance * 20;
            DeliveryCharge premium = distance => distance * 30;

            // 3. Display delivery type and charge
            CalculateDelivery(distance, standard, "Standard");
            CalculateDelivery(distance, express, "Express");
            CalculateDelivery(distance, premium, "Premium");
        }
            */

        //EXERCISE 3

        /*
        public void TestTemperature()
        {
            TemperatureSensor sensor = new TemperatureSensor();

            // Subscribe both methods
            sensor.TemperatureExceeded += sensor.SendAlert;
            sensor.TemperatureExceeded += sensor.LogTemperature;

            // Test temperatures
            sensor.UpdateTemperature(30);
            sensor.UpdateTemperature(38);
            sensor.UpdateTemperature(42);
            sensor.UpdateTemperature(45);

            // Unsubscribe SendAlert
            sensor.TemperatureExceeded -= sensor.SendAlert;

            Console.WriteLine("\nAfter unsubscribing SendAlert:");

            sensor.UpdateTemperature(50);
        }
        */
        // EXERCISE 4

        List<Student> students = new List<Student>()
        {
            new Student { StudentId=101, Name="Rahul", CourseId=1 },
            new Student { StudentId=102, Name="Priya", CourseId=2 },
            new Student { StudentId=103, Name="Amit", CourseId=1 },
            new Student { StudentId=104, Name="Sneha", CourseId=3 },
            new Student { StudentId=105, Name="Kiran", CourseId=5 }
        };

            List<Course> courses = new List<Course>()
            {
                new Course { CourseId=1, CourseName="C#" },
                new Course { CourseId=2, CourseName="Angular" },
                new Course { CourseId=3, CourseName="SQL" },
                new Course { CourseId=4, CourseName="Python" }
            };

            // 1. Inner join
            public void InnerJoin()
            {
                var result = from s in students
                             join c in courses
                             on s.CourseId equals c.CourseId
                             select new { s.Name, c.CourseName };

                foreach (var item in result)
                {
                    Console.WriteLine($"{item.Name} - {item.CourseName}");
                }
            }

            // 2 and 3. Left join
            public void LeftJoin()
            {
                var result = from s in students
                             join c in courses
                             on s.CourseId equals c.CourseId into courseGroup
                             from c in courseGroup.DefaultIfEmpty()
                             select new
                             {
                                 s.Name,
                                 CourseName = c == null ? "Not Assigned" : c.CourseName
                             };

                foreach (var item in result)
                {
                    Console.WriteLine($"{item.Name} - {item.CourseName}");
                }
            }

            // 4. Group students by CourseId
            public void GroupStudents()
            {
                var result = students.GroupBy(s => s.CourseId);

                foreach (var group in result)
                {
                    Console.WriteLine($"Course ID: {group.Key} - Student Count: {group.Count()}");
                }
            }
        // EXERCISE 5

        public void TestStringExtensions()
        {
            string text = "Welcome to C Sharp";
            string word = "madam";

            Console.WriteLine("Word Count: " + text.WordCount());
            Console.WriteLine("Reverse Text: " + text.ReverseText());
            Console.WriteLine("Is Palindrome: " + word.IsPalindrome());
            Console.WriteLine("Without Spaces: " + text.RemoveSpaces());
        }

        // EXERCISE 6

        List<SupportTicket> tickets = new List<SupportTicket>()
{
    new SupportTicket { TicketId=101, Description="Server down", Priority=1, Status="Open" },
    new SupportTicket { TicketId=102, Description="Login issue", Priority=2, Status="Closed" },
    new SupportTicket { TicketId=103, Description="Page loading slowly", Priority=3, Status="Open" },
    new SupportTicket { TicketId=104, Description="UI issue", Priority=4, Status="Closed" },
    new SupportTicket { TicketId=105, Description="Network issue", Priority=5, Status="Open" }
};

        // 1. Classify priority using switch expression
        public string GetPriority(int priority)
        {
            return priority switch
            {
                1 => "Critical",
                2 => "High",
                3 => "Medium",
                4 => "Low",
                _ => "Invalid"
            };
        }

        // 2. Property pattern matching
        public void DisplayCriticalTickets()
        {
            foreach (var ticket in tickets)
            {
                if (ticket is { Priority: 1, Status: "Open" })
                {
                    Console.WriteLine($"Critical Ticket: {ticket.TicketId} - {ticket.Description}");
                }
            }
        }

        // 3. Null pattern matching
        public void CheckTicket(SupportTicket? ticket)
        {
            if (ticket is null)
            {
                Console.WriteLine("Ticket not found.");
            }
            else
            {
                Console.WriteLine($"Ticket found: {ticket.TicketId}");
            }
        }

        // 4. Display classification of every ticket
        public void DisplayTickets()
        {
            foreach (var ticket in tickets)
            {
                Console.WriteLine($"{ticket.TicketId} - {ticket.Description} - {GetPriority(ticket.Priority)}");
            }
        }
        // EXERCISE 7

        Product product = new Product { Id = 101, Name = "Laptop", Quantity = 20 };

        // Process an order
        public void ProcessOrder()
        {
            try
            {
                Console.Write("Enter quantity to purchase: ");
                int quantity = Convert.ToInt32(Console.ReadLine());

                if (quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than zero.");
                }

                if (quantity > product.Quantity)
                {
                    throw new InsufficientStockException("Insufficient stock available.");
                }

                product.Quantity -= quantity;

                Console.WriteLine("Order placed successfully!");
                Console.WriteLine("Remaining stock: " + product.Quantity);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Order processing completed.");
            }
        }
    }
}
