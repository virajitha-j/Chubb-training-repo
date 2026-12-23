using System;
using System.Collections.Generic;

namespace ConsoleApp1.Exercises
{
    internal class Class1
    {
        /*
        List<Product> products = new List<Product>
        {
            new Product { Id=101, Name="Laptop", Price=55000, Quantity=10 },
            new Product { Id=102, Name="Mouse", Price=800, Quantity=25 },
            new Product { Id=103, Name="Keyboard", Price=1500, Quantity=15 },
            new Product { Id=104, Name="Monitor", Price=12000, Quantity=3 },
            new Product { Id=105, Name="Webcam", Price=3000, Quantity=2 }
        };

        //1. Add a new product, ensuring the ID is unique.
        public void AddProduct(int id, string name, double price, int quantity)
        {
            if (!products.Exists(p => p.Id == id))
            {
                products.Add(new Product
                {
                    Id = id,
                    Name = name,
                    Price = price,
                    Quantity = quantity
                });
                Console.WriteLine("Product added successfully");
            }
            else
            {
                Console.WriteLine("Product ID already exists");
            }
        }

        //2. Search for a product by ID.
        public void SearchProduct(int id)
        {
            Product result = products.Find(p => p.Id == id);

            if (result != null)
            {
                Console.WriteLine($"ID: {result.Id},Name: {result.Name},Price: {result.Price}, Quantity: {result.Quantity}");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }
        // 3.Update the quantity of a product.
        public void UpdateQuantity(int id, int quantity)
        {
            Product result = products.Find(p => p.Id == id);

            if (result != null)
            {
                result.Quantity = quantity;
                Console.WriteLine("Quantity updated successfully");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }

        // 4. Remove a product by ID.
        public void RemoveProduct(int id)
        {
            Product result = products.Find(p => p.Id == id);

            if (result != null)
            {
                products.Remove(result);
                Console.WriteLine("Product removed successfully");
            }
            else
            {
                Console.WriteLine("Product not found");
            }
        }

        // 5. Display products with quantity below 5.
        public void DisplayLowStock()
        {
            var result = products.Where(p => p.Quantity < 5);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - Quantity: {p.Quantity}");
            }
        }

        // 6. Calculate the total inventory value.
        public void CalculateInventoryValue()
        {
            double total = products.Sum(p => p.Price * p.Quantity);

            Console.WriteLine($"Total inventory value: {total}");
        }

        // 7. Display the most expensive product.
        public void DisplayMostExpensive()
        {
            Product result = products.OrderByDescending(p => p.Price).FirstOrDefault();

            if (result != null)
            {
                Console.WriteLine($"Name: {result.Name}, Price: {result.Price}");
            }
        }
        */

        //EXERCISE 2

        /*
        Dictionary<string, List<Employee>> departments = new Dictionary<string, List<Employee>>()
        {
            ["IT"] = new List<Employee>
            {
                new Employee { Id=101, Name="Rahul", Designation="Developer" },
                new Employee { Id=102, Name="Priya", Designation="Tester" },
                new Employee { Id=103, Name="Arjun", Designation="Developer" }
            },

            ["HR"] = new List<Employee>
            {
                new Employee { Id=104, Name="Sneha", Designation="HR Executive" },
                new Employee { Id=105, Name="Kiran", Designation="Manager" }
            },

            ["Operations"] = new List<Employee>
            {
                new Employee { Id=106, Name="Amit", Designation="Analyst" },
                new Employee { Id=107, Name="Neha", Designation="Coordinator" }
            }
        };

        // 1. Add a new department
        public void AddDepartment(string name)
        {
            if (!departments.ContainsKey(name))
            {
                departments.Add(name, new List<Employee>());
                Console.WriteLine("Department added");
            }
            else
            {
                Console.WriteLine("Department already exists");
            }
        }

        // 2. Add employee
        public void AddEmployee(string department, Employee emp)
        {
            if (departments.ContainsKey(department))
            {
                departments[department].Add(emp);
                Console.WriteLine("Employee added");
            }
            else
            {
                Console.WriteLine("Department not found");
            }
        }

        // 3. Search employee by ID
        public void SearchEmployee(int id)
        {
            foreach (var dept in departments)
            {
                Employee emp = dept.Value.Find(e => e.Id == id);

                if (emp != null)
                {
                    Console.WriteLine($"{emp.Name} - {dept.Key} - {emp.Designation}");
                    return;
                }
            }

            Console.WriteLine("Employee not found");
        }

        // 4. Transfer employee
        public void TransferEmployee(int id, string from, string to)
        {
            if (departments.ContainsKey(from) && departments.ContainsKey(to))
            {
                Employee emp = departments[from].Find(e => e.Id == id);

                if (emp != null)
                {
                    departments[from].Remove(emp);
                    departments[to].Add(emp);
                    Console.WriteLine("Employee transferred");
                }
                else
                {
                    Console.WriteLine("Employee not found");
                }
            }
            else
            {
                Console.WriteLine("Department not found");
            }
        }

        // 5. Display employee count
        public void DisplayCount()
        {
            foreach (var dept in departments)
            {
                Console.WriteLine($"{dept.Key}: {dept.Value.Count}");
            }
        }

        // 6. Department with highest employee count
        public void HighestCount()
        {
            var result = departments.OrderByDescending(d => d.Value.Count).FirstOrDefault();

            Console.WriteLine($"{result.Key}: {result.Value.Count} employees");
        }

        // 7. Total employees
        public void TotalEmployees()
        {
            int total = departments.Sum(d => d.Value.Count);

            Console.WriteLine("Total employees: " + total);
        }
        */

        //EXERCISE 3

        /*
        Queue<Ticket> pending = new Queue<Ticket>();
        Stack<Ticket> resolved = new Stack<Ticket>();
        public Class1()
        {
            pending.Enqueue(new Ticket { TicketId = 101, Description = "Password reset", Status = "Pending" });
            pending.Enqueue(new Ticket { TicketId = 102, Description = "Network issue", Status = "Pending" });
            pending.Enqueue(new Ticket { TicketId = 103, Description = "Software installation", Status = "Pending" });
            pending.Enqueue(new Ticket { TicketId = 104, Description = "Printer issue", Status = "Pending" });
            pending.Enqueue(new Ticket { TicketId = 105, Description = "Email configuration", Status = "Pending" });
        }
        // 1. Add a new ticket
        public void AddTicket(int id, string description)
        {
            pending.Enqueue(new Ticket
            {
                TicketId = id,
                Description = description,
                Status = "Pending"
            });

            Console.WriteLine("Ticket added");
        }

        // 2, 3 and 4. Process ticket, resolve it and move to stack
        public void ProcessTicket()
        {
            if (pending.Count > 0)
            {
                Ticket ticket = pending.Dequeue();
                ticket.Status = "Resolved";
                resolved.Push(ticket);

                Console.WriteLine($"Ticket {ticket.TicketId} resolved");
            }
            else
            {
                Console.WriteLine("No pending tickets");
            }
        }

        // 5. Display pending tickets
        public void DisplayPending()
        {
            foreach (var ticket in pending)
            {
                Console.WriteLine($"{ticket.TicketId} - {ticket.Description} - {ticket.Status}");
            }
        }

        // 6. Display most recently resolved ticket
        public void DisplayRecentResolved()
        {
            if (resolved.Count > 0)
            {
                Ticket ticket = resolved.Peek();

                Console.WriteLine($"{ticket.TicketId} - {ticket.Description} - {ticket.Status}");
            }
            else
            {
                Console.WriteLine("No resolved tickets");
            }
        }

        // 7. Reopen the most recently resolved ticket
        public void ReopenTicket()
        {
            if (resolved.Count > 0)
            {
                Ticket ticket = resolved.Pop();
                ticket.Status = "Pending";
                pending.Enqueue(ticket);

                Console.WriteLine("Ticket reopened");
            }
            else
            {
                Console.WriteLine("No resolved tickets to reopen");
            }
        }

        // 8. Display pending and resolved counts
        public void DisplayCount()
        {
            Console.WriteLine("Pending tickets: " + pending.Count);
            Console.WriteLine("Resolved tickets: " + resolved.Count);
        }
        */

        //EXERCISE 4

        Dictionary<string, HashSet<string>> courses = new Dictionary<string, HashSet<string>>()
        {
            ["C#"] = new HashSet<string> { "Rahul", "Priya", "Amit" },
            ["Angular"] = new HashSet<string> { "Priya", "Sneha", "Rahul" },
            ["SQL"] = new HashSet<string> { "Amit", "Kiran", "Sneha" }
        };

        // 1 and 2. Register participant and prevent duplicates
        public void RegisterParticipant(string course, string name)
        {
            if (courses.ContainsKey(course))
            {
                if (courses[course].Add(name))
                {
                    Console.WriteLine("Participant registered successfully");
                }
                else
                {
                    Console.WriteLine("Participant already registered");
                }
            }
            else
            {
                Console.WriteLine("Course not found");
            }
        }

        // 3. Remove a participant from a course
        public void RemoveParticipant(string course, string name)
        {
            if (courses.ContainsKey(course))
            {
                if (courses[course].Remove(name))
                {
                    Console.WriteLine("Participant removed successfully");
                }
                else
                {
                    Console.WriteLine("Participant not found in this course");
                }
            }
            else
            {
                Console.WriteLine("Course not found");
            }
        }
        // 4. Display all unique participants
        public void DisplayUniqueParticipants()
        {
            HashSet<string> participants = new HashSet<string>();

            foreach (var course in courses)
            {
                foreach (var name in course.Value)
                {
                    participants.Add(name);
                }
            }

            Console.WriteLine("Unique participants:");

            foreach (var name in participants)
            {
                Console.WriteLine(name);
            }
        }

        // 5. Participants attending both C# and Angular
        public void DisplayCommonParticipants()
        {
            if (courses.ContainsKey("C#") && courses.ContainsKey("Angular"))
            {
                Console.WriteLine("Participants attending both C# and Angular:");

                foreach (var name in courses["C#"])
                {
                    if (courses["Angular"].Contains(name))
                    {
                        Console.WriteLine(name);
                    }
                }
            }
        }

        // 6. Participants attending all three courses
        public void DisplayAllCoursesParticipants()
        {
            Console.WriteLine("Participants attending all three courses:");

            foreach (var name in courses["C#"])
            {
                if (courses["Angular"].Contains(name) && courses["SQL"].Contains(name))
                {
                    Console.WriteLine(name);
                }
            }
        }
        // 7. Display course-wise participant count
        public void DisplayCourseCount()
        {
            foreach (var course in courses)
            {
                Console.WriteLine($"{course.Key}: {course.Value.Count}");
            }
        }

        // 8. Total number of unique participants
        public void TotalParticipants()
        {
            HashSet<string> participants = new HashSet<string>();

            foreach (var course in courses)
            {
                foreach (var name in course.Value)
                {
                    participants.Add(name);
                }
            }

            Console.WriteLine("Total unique participants: " + participants.Count);
        }
    }

} 