using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Student
    {
        public int StudentId;

        public string Name;
        public int Marks1, Marks2, Marks3;
        public int CalculateTotal()
        {
            return Marks1 + Marks2 + Marks3;
        }

        public double CalculateAverage()
        {
            return CalculateTotal()/3.0;
        }

        public void DisplayDetails()
        {

            Console.WriteLine($"StudentID : {StudentId}");
            Console.WriteLine($"Name : {Name}");
            Console.WriteLine($"Total Marks:{CalculateTotal()}");
            Console.WriteLine($"Average: {CalculateAverage()}");
        }

    }

    internal class Rectangle
    {
        public int Length;
        public int Width;

        public void CalculateArea()
        {
            Console.WriteLine($"Area is:{Length * Width}");
        }
        public void CalculatePerimeter()
        {
            Console.WriteLine($"Perimeter is:{2 * (Length + Width)}");
        }
    }

    internal class Vehicle
    {
        public int RegistrationNumber;
        public string Brand;
        public string Model;
        public int Speed;

        public void Accelerate(int value)
        {
            Speed = Speed + value;
            Console.WriteLine($"New Speed after Accelerate:{Speed}");
        }

        public void Brake(int value)
        {
            Speed = Speed-value;
            Console.WriteLine($"New speed after Brake:{Speed}");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Registration Number:{RegistrationNumber}");
            Console.WriteLine($"Brand :{Brand}");
            Console.WriteLine($"Model:{Model}");
            Console.WriteLine($"Speed:{Speed}");
        }
    } 
    internal class Book
    {
        public int BookId;
        public string Title;
        public string Author;
        public bool IsAvailable;

        public void BorrowBook()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"{Title} has been borrowed.");
            }
            else
            {
                Console.WriteLine($"{Title} is currently unavailable.");
            }
        }

        public void ReturnBook()
        {
            IsAvailable = true;
            Console.WriteLine($"{Title} has been returned.");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Book ID: {BookId}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Available: {IsAvailable}");
        }
    }

    internal class HotelRoom
    {
        public int RoomNumber;
        public string RoomType;
        public double PricePerNight;
        public bool IsOccupied;

        public void CheckIn()
        {
            if (!IsOccupied)
            {
                IsOccupied = true;
                Console.WriteLine($"Room {RoomNumber} checked in successfully.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already occupied.");
            }
        }

        public void CheckOut()
        {
            if (IsOccupied)
            {
                IsOccupied = false;
                Console.WriteLine($"Room {RoomNumber} checked out successfully.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already available.");
            }
        }

        public double CalculateBill(int nights)
        {
            return PricePerNight * nights;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Room Number: {RoomNumber}");
            Console.WriteLine($"Room Type: {RoomType}");
            Console.WriteLine($"Price Per Night: Rs. {PricePerNight}");
            Console.WriteLine($"Is Occupied: {IsOccupied}");
      
        }
    }
}
