using System;
using System.Collections;
using ConsoleApp1.Exercises;

/*
class OrderService
{
    public delegate void OrderHandler(string orderId);

    public event OrderHandler? OrderPlaced;

    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}*/

class Program
{
    /*
    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }

    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse notified: " + orderId);
    }*/
    public delegate int Operation(int a, int b);
    public static void Main(string[] args)

    {
        /*
         OrderService service = new OrderService();

        // Subscribe to the event
        service.OrderPlaced += SendEmail;
        service.OrderPlaced += SendSMS;
        service.OrderPlaced += NotifyWarehouse;

        service.PlaceOrder("ORD101");

        // Unsubscribe from the event
        service.OrderPlaced -= SendSMS;

        Console.WriteLine();

        service.PlaceOrder("ORD102");
        */
        //HASHTABLE
        /*
        Hashtable employees= new Hashtable();

        //1. Add elements
        employees.Add(101, "John");
        employees.Add(102, "Steve");
        employees.Add(103, "Bill");

        //2. Add different data types
        employees.Add("Department","IT");
        employees.Add("Active",true);

        //3.Access a value with casting
        string name = (string)employees[101];
        Console.WriteLine(name);

        //4.Update a value
        employees[102] = "Anjali";

        //5. Remove an element
        employees.Remove(103);
        // 6. Check if a key exists
        Console.WriteLine(employees.ContainsKey(101));

        // 7. Check if a value exists
        Console.WriteLine(employees.ContainsValue("Rahul"));

        // 8. Safely add an element
        if (!employees.ContainsKey(104))
        {
            employees.Add(104, "Sneha");
        }

        // 9. Display all keys
        foreach (var key in employees.Keys)
        {
            Console.WriteLine(key);
        }

        // 10. Display all values
        foreach (var value in employees.Values)
        {
            Console.WriteLine(value);
        }

        // 11. Display key-value pairs
        foreach (DictionaryEntry emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 12. Count elements
        Console.WriteLine(employees.Count);

        // 13. Clear all elements
        employees.Clear();

        HashSet<int> numbers = new HashSet<int>()
        {
            10, 20, 30, 40
        };

        // Add
        numbers.Add(50);

        // Add duplicate - returns False
        Console.WriteLine(numbers.Add(20));

        // Remove
        numbers.Remove(30);

        // Search
        Console.WriteLine(numbers.Contains(40));

        // Count
        Console.WriteLine(numbers.Count);

        // Display
        foreach (int n in numbers)
        {
            Console.WriteLine(n);
        }

        // Union
        HashSet<int> other = new HashSet<int>()
        {
            40, 50, 60, 70
        };

        numbers.UnionWith(other);

        numbers.IntersectWith(other);

        numbers.ExceptWith(other);

        Console.WriteLine(string.Join(", ", numbers));

        //STACK

        Stack<int> number = new Stack<int>();

        number.Push(10);
        number.Push(20);
        number.Push(30);
        number.Push(40);

        Console.WriteLine("Stack: " + string.Join(", ", number));

        Console.WriteLine("Peek: " + number.Peek()); // 40 -- read the element

        Console.WriteLine("After Peek: " + string.Join(", ", number));

        Console.WriteLine("Popped: " + number.Pop()); // 40 -- read the element and remove

        Console.WriteLine("After Pop: " + string.Join(", ", number));

        Console.WriteLine("Contains 20: " + number.Contains(20));

        Console.WriteLine("Count: " + number.Count);

        number.Push(50);

        Console.WriteLine("After Push: " + string.Join(", ", number));

        number.Clear();

        Console.WriteLine("After Clear - Count: " + number.Count);

        */
        /*
        Queue<int> numbers = new Queue<int>();

        // Add elements
        numbers.Enqueue(10);
        numbers.Enqueue(20);
        numbers.Enqueue(30);
        numbers.Enqueue(40);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Read first element
        Console.WriteLine("Peek: " + numbers.Peek());

        // Remove first element
        Console.WriteLine("Removed: " + numbers.Dequeue());

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Search
        Console.WriteLine("Contains 20: " + numbers.Contains(20));

        // Count
        Console.WriteLine("Count: " + numbers.Count);

        // Add another element
        numbers.Enqueue(50);

        Console.WriteLine("Queue: " + string.Join(", ", numbers));

        // Clear
        numbers.Clear();

        Console.WriteLine("Count: " + numbers.Count);
        SortedDictionary<int, string> employees =
              new SortedDictionary<int, string>();

        // 1. Add elements in random order
        employees.Add(104, "Sneha");
        employees.Add(102, "Priya");
        employees.Add(105, "Kiran");
        employees.Add(101, "Rahul");
        employees.Add(103, "Arjun");

        // 2. Display all elements
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 3. Access by key
        Console.WriteLine("Employee: " + employees[102]);

        // 4. Update a value
        employees[102] = "Anjali";

        // 5. Remove an element
        employees.Remove(103);

        // 6. Search by key
        Console.WriteLine("Key exists: " + employees.ContainsKey(101));

        // 7. Search by value
        Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

        // 8. Safely retrieve an element
        if (employees.TryGetValue(104, out string? name))
        {
            Console.WriteLine("Found: " + name);
        }

        // 9. Count elements
        Console.WriteLine("Count: " + employees.Count);

        // 10. Display updated collection
        Console.WriteLine("Updated collection:");

        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp.Key} - {emp.Value}");
        }

        // 11. Clear collection
        employees.Clear();
        */

        //EXERCISES

        //exercise 1 : Products
        /*
        Class1 obj = new Class1();

        obj.AddProduct(106, "Printer", 8000, 5);
        obj.SearchProduct(103);
        obj.UpdateQuantity(104, 10);
        obj.RemoveProduct(105);
        obj.DisplayLowStock();
        obj.CalculateInventoryValue();
        obj.DisplayMostExpensive();


        //exercise 2 : Employees

        obj.AddDepartment("Marketing");

        obj.AddEmployee("IT", new Employee
        {
            Id = 108,
            Name = "Varun",
            Designation = "Developer"
        });

        obj.SearchEmployee(102);

        obj.TransferEmployee(101, "IT", "HR");

        obj.DisplayCount();

        obj.HighestCount();

        obj.TotalEmployees();
        */

        //Exercise 3 - tickets

        /*

        Class1 obj = new Class1();

        obj.AddTicket(106, "System update");

        obj.ProcessTicket();
        obj.ProcessTicket();

        obj.DisplayPending();

        obj.DisplayRecentResolved();

        obj.ReopenTicket();

        obj.DisplayCount();

        */

        //Exercise 3 - courses

        Class1 obj = new Class1();

        obj.RegisterParticipant("C#", "Neha");

        obj.RegisterParticipant("C#", "Rahul");

        obj.RemoveParticipant("SQL", "Kiran");

        obj.DisplayUniqueParticipants();

        obj.DisplayCommonParticipants();

        obj.DisplayAllCoursesParticipants();

        obj.DisplayCourseCount();

        obj.TotalParticipants();
        //DELEGATE
        /*
        Operation op = Add;
        Console.WriteLine(op(5, 2));

        op = Multiply;
        Console.WriteLine(op(5, 2));

        op= Subtract;
        Console.WriteLine(op(5, 2));
        */

        //ProcessDelivery(15, StandardDelivery);

        //ProcessDelivery(15, ExpressDelivery);

        //DELEGATE - refers to a method with same signature
        //2 integer parameters and returns an integer


        /*public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        public delegate double DeliveryCharge(double distance);

        public static double StandardDelivery(double distance)
        {
            return distance * 10;
        }

        public static double ExpressDelivery(double distance)
        {
            return distance * 20;
        }

        public static void ProcessDelivery(double distance, DeliveryCharge calculate)
        {
            double charge = calculate(distance);

            Console.WriteLine("Delivery charge: " + charge);
        }*/

        /*Operation add = (a, b) => a + b; // Lambda Expression

        Operation subtract = (a, b) => a - b;

        Operation multiply = (a, b) => a * b;

        Console.WriteLine("Addition: " + add(20, 10));

        Console.WriteLine("Subtraction: " + subtract(20, 10));

        Console.WriteLine("Multiplication: " + multiply(20, 10));

         Operation calculate = (a, b) =>
            {
                int result = a * b;
                return result;
            };
            Console.WriteLine(calculate(20, 10));
        */
        /*
        List<int> numbers = new List<int>()
        {
            10, 15, 20, 25, 30, 35, 40
        };

        // Find the first number greater than 25
        int result = numbers.Find(n => n > 25);

        Console.WriteLine("First match: " + result);

        // Find all even numbers
        List<int> even = numbers.FindAll(n => n % 2 == 0);

        Console.WriteLine("Even numbers: " + string.Join(", ", even));

        // Check whether any number is greater than 35
        bool exists = numbers.Exists(n => n > 35);

        Console.WriteLine("Exists: " + exists);

        // Remove all numbers below 25
        numbers.RemoveAll(n => n < 25);

        Console.WriteLine("Remaining: " + string.Join(", ", numbers));
        */
    }
}
 