using ConsoleApp1;

public class Program
{
    public static void Main() //entry point of the app
    {
        
        Employee emp = new Employee(); //app root

        emp.ID = 87678;
        emp.Name = "Rohit";
        emp.Department="IT";
        emp.Salary = 68000;

        //emp.DisplayDetails();

        Calculator c=new Calculator();
        c.a = 50;
        c.b = 10;
        /*c.Add(c.a,c.b);
        c.Subtract(c.a, c.b);
        c.Multiply(c.a, c.b);
        c.Division(c.a, c.b);
        */

        Student s1=new Student();
        s1.StudentId = 1;
        s1.Name = "Riya";
        s1.Marks1 = 30;
        s1.Marks2 = 29;
        s1.Marks3 = 30;
        /*s1.CalculateTotal();
        s1.CalculateAverage();
        s1.DisplayDetails();
        */

        Student s2 = new Student();
        s2.StudentId = 2;
        s2.Name = "Tanya";
        s2.Marks1 = 28;
        s2.Marks2 = 28;
        s2.Marks3 = 28;
        /*
        s2.CalculateTotal();
        s2.CalculateAverage();
        s2.DisplayDetails();
        */

        Rectangle r1 = new Rectangle();
   
        r1.Length = 10;
        r1.Width = 20;
   

        /*
        r1.CalculateArea();
     
        r1.CalculatePerimeter();
        */

        Rectangle r2 = new Rectangle();
        r2.Length = 20;
        r2.Width = 30;

        /*
        r2.CalculateArea();
        r2.CalculatePerimeter();
        */
        Vehicle v1 = new Vehicle();

        v1.RegistrationNumber = 12345;
        v1.Brand = "Hyundai";
        v1.Model = "i20";
        v1.Speed = 40;

        /*v1.Accelerate(20);
        v1.Brake(10);
        v1.DisplayDetails();*/

        Vehicle v2 = new Vehicle();

        v2.RegistrationNumber = 56789;
        v2.Brand = "BMW";
        v2.Model = "X1";
        v2.Speed = 60;

        /*v2.Accelerate(30);
        v2.Brake(20);
        v2.DisplayDetails(); */

        /*
        Book b1 = new Book();
        b1.BookId = 101;
        b1.Title = "Wings of Fire";
        b1.Author = "A.P.J. Abdul Kalam";
        b1.IsAvailable = true;

        Book b2 = new Book();
        b2.BookId = 102;
        b2.Title = "Percy Jackson";
        b2.Author = "Rick Riordan";
        b2.IsAvailable = true;

        Book b3 = new Book();
        b3.BookId = 103;
        b3.Title = "The Kite Runner";
        b3.Author = "Khaled Hosseini";
        b3.IsAvailable = true;

        
        // Display initial details
        b1.DisplayDetails();
        b2.DisplayDetails();
        b3.DisplayDetails();

        // Borrow books
        b1.BorrowBook();
        b2.BorrowBook();

        // Try borrowing the same book again
        b1.BorrowBook();

        // Return a book
        b1.ReturnBook();
        */


        HotelRoom ro1 = new HotelRoom();

        ro1.RoomNumber = 101;
        ro1.RoomType = "Deluxe";
        ro1.PricePerNight = 2500;
        ro1.IsOccupied = false;

        HotelRoom ro2 = new HotelRoom();

        ro2.RoomNumber = 102;
        ro2.RoomType = "Suite";
        ro2.PricePerNight = 4000;
        ro2.IsOccupied = false;

        
        Console.WriteLine("Initial Room Details:");
        ro1.DisplayDetails();
        ro2.DisplayDetails();

        // Check-in
        ro1.CheckIn();
        ro2.CheckIn();

        // Calculate bills
        Console.WriteLine("\nBill Details:");
        Console.WriteLine($"Room 101 Bill: Rs. {ro1.CalculateBill(3)}");
        Console.WriteLine($"Room 102 Bill: Rs. {ro2.CalculateBill(2)}");

        // Check-out
        Console.WriteLine("\nCheck-out:");
        ro1.CheckOut();
        ro2.CheckOut();


    }



}