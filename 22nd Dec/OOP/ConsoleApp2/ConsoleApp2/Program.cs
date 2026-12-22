using ConsoleApp2;
using System.Xml.Linq;
public class Program
{
    public static void Main()
    {
        //Employee1 emp1 = new Employee1(101, "Viraj", "IT", 50000);

        /*
        Console.WriteLine(emp1.ID);
        Console.WriteLine(emp1.Name);
        Console.WriteLine(emp1.Department);
        Console.WriteLine(emp1.Salary);
        */
        Employee2 emp2 = new Employee2(); ;
        emp2.Salary = 50000;
        // Console.WriteLine(emp2.Salary);

        //testing invalid salary
        emp2.Salary = -20000;
        //Console.WriteLine(emp2.Salary);

        //ENCAPSULATION

        EncapsulationLibrary l1 = new EncapsulationLibrary();
        /*
        Console.WriteLine(l1.AvailableBooks);
        l1.AddBooks(10);
        Console.WriteLine(l1.AvailableBooks);
        l1.BorrowBooks(20);
        Console.WriteLine(l1.AvailableBooks);
        l1.BorrowBooks(100);
        */


        //INHERITANCE

        Developer dev =new Developer();

        dev.Id = 101;
        dev.Name = "Rahul";
        dev.Salary = 60000;
        dev.ProgrammingLanguage = "C#";

        //dev.DisplayDetails();
        //dev.WriteCode();

        Console.WriteLine();

        Manager mgr = new Manager();

        mgr.Id = 102;
        mgr.Name = "Priya";
        mgr.Salary = 90000;
        mgr.TeamSize = 10;

        //mgr.DisplayDetails();
        //mgr.ManageTeam();



        Developer2 dev2 = new Developer2("Rahul");
        Console.WriteLine(dev2.Name);

        //METHOD OVERLOADING ( compile time polymorphism)

        Calculator c = new Calculator();
        /*
        Console.WriteLine(c.Add(3, 4, 5));
        Console.WriteLine(c.Add(10,20));
        Console.WriteLine(c.Add(10.5,20.5));

        Console.WriteLine(c.Subtract(30, 20));
        Console.WriteLine(c.Subtract(30.5, 20.0));

        Console.WriteLine(c.Multiply(3, 20));
        Console.WriteLine(c.Multiply(3.5, 2.0));

        Console.WriteLine(c.Division(30, 2));
        Console.WriteLine(c.Division(25, 2.5));
        */

        /*
        Employee emp = new Developer();
        emp.Work();

        Employee emp1 = new Manager();
        emp1.Work();
        */
        /*

        Report report1 = new PdfReport();
        report1.Title = " Employee report";

        report1.DisplayTitle();
        report1.Generate();

        Report report2 = new ExcelReport();
        report2.Title = "Attendance report";

        report2.DisplayTitle();
        report2.Generate();

        Report report3 = new CsvReport();
        report3.Title = "Invebtory report";

        report3.DisplayTitle();
        report3.Generate();


        INotification notification;

        notification = new EmailNotification();
        notification.Send("Welcome to the application");

        notification = new SmsNotification();
        notification.Send("Welcome to the application");

        notification = new WhatsAppNotification();
        notification.Send("Welcome to the application");
        */

        Patient p1 = new Patient(101, "Rahul", 25, 5, 2000);

        Patient p2 = new Patient(102, "Priya", 35, 3, 1500);

        Patient p3 = new Patient(103, "Arjun", 45, 7, 2500);
        /*
        p1.DisplayDetails();
        p2.DisplayDetails();
        p3.DisplayDetails();
        */

        //EXERCISE
        /*
        Inventory item = new Inventory(101, "Laptop", 50);

        // Initial stock
        item.DisplayStock();

        item.AddStock(20);
        item.DisplayStock();

       
        item.RemoveStock(10);
        item.DisplayStock();

     
        item.RemoveStock(-5);

        item.RemoveStock(100);

        item.DisplayStock();

        Vehicle[] vehicles =
        {
        new Car("TS01", "Hyundai", "i20", 4),
        new Bike("TS02", "Honda", "Activa", 110),
        new Bus("TS03", "Tata", "Starbus", 50)
        };

        foreach (Vehicle v in vehicles)
        {
            Console.WriteLine(v.VehicleNumber);
            Console.WriteLine(v.Brand);
            Console.WriteLine(v.Model);

            v.Start();

            Console.WriteLine();
        }

        // Shape s = new Shape(); 
        Shape[] shapes =
        {
            new Rectangle(10, 5),
            new Circle(7),
            new Square(4)
        };

        foreach (Shape s in shapes)
        {
            Console.WriteLine("Area: " + s.CalculateArea());
            Console.WriteLine("Perimeter: " + s.CalculatePerimeter());
        }

        IFileStorage local = new LocalFileStorage();
        IFileStorage azure = new AzureFileStorage();
        IFileStorage aws = new AwsFileStorage();

        FileManager manager = new FileManager();

        manager.Upload(local, "Resume.pdf");

        Console.WriteLine();
        string[] files = { "Report.pdf", "Image.png", "Notes.docx" };

        manager.Upload(azure, files);

        Console.WriteLine();
        manager.Upload(aws, "Project.zip");

 
        aws.Delete("Project.zip");
        */

        /*
        Car1 car1 = new Car1();
        car1.StartCar();
        car1.StopCar();
        */

        //SOLID PRINCIPLES
        SalaryService salary = new SalaryService();
        salary.CalculateSalary();

        EmployeeRepository employee = new EmployeeRepository();
        employee.Save();

        EmailService email = new EmailService();
        email.SendEmail();

        // OCP - Open/Closed Principle

        ReportService report = new ReportService();

        report.Generate("PDF");
        report.Generate("Excel");
        report.Generate("CSV");


    }



}