
using Exercise;

class Program
{
    public static void Main(string[] args)
    {
        //Class1 obj = new Class1();
        /*

        Console.WriteLine("Products above 5000:");
        obj.DisplayExpensiveProducts();

        Console.WriteLine("\nProduct names:");
        obj.DisplayProductNames();

        Console.WriteLine("\nSorted by price:");
        obj.SortByPrice();

        Console.WriteLine("\nTop 3 expensive products:");
        obj.TopThreeProducts();

        Console.WriteLine("\nProducts grouped by category:");
        obj.GroupByCategory();

        Console.WriteLine("\nAverage price:");
        obj.AveragePrice();

        Console.WriteLine("\nTotal inventory value:");
        obj.TotalInventoryValue();

        Console.WriteLine("\nLow stock products:");
        obj.LowStockProducts();
        */

        //obj.DisplayCharges();
        /*
        TemperatureSensor sensor = new TemperatureSensor();

        // Subscribe both methods to the event
        sensor.TemperatureExceeded += sensor.SendAlert;
        sensor.TemperatureExceeded += sensor.LogTemperature;

        // Test temperatures
        sensor.UpdateTemperature(30);
        sensor.UpdateTemperature(38);
        sensor.UpdateTemperature(42);
        sensor.UpdateTemperature(45);

        // Unsubscribe SendAlert
        sensor.TemperatureExceeded -= sensor.SendAlert;

        Console.WriteLine("After unsubscribing SendAlert:");

        // Update temperature again
        sensor.UpdateTemperature(50);
        */

        Class1 obj = new Class1();

        // Exercise 4
        Console.WriteLine("INNER JOIN");
        obj.InnerJoin();

        Console.WriteLine("\nLEFT JOIN");
        obj.LeftJoin();

        Console.WriteLine("\nGROUP STUDENTS");
        obj.GroupStudents();

        // Exercise 5
        Console.WriteLine("\nSTRING EXTENSIONS");
        obj.TestStringExtensions();

        // Exercise 6
        Console.WriteLine("\nTICKET CLASSIFICATION");
        obj.DisplayTickets();

        Console.WriteLine("\nCRITICAL TICKETS");
        obj.DisplayCriticalTickets();

        Console.WriteLine("\nNULL CHECK");
        obj.CheckTicket(null);

        // Exercise 7
        Console.WriteLine("\nORDER PROCESSING");

        for (int i = 1; i <= 5; i++)
        {
            obj.ProcessOrder();
            Console.WriteLine();
        }

    }
}