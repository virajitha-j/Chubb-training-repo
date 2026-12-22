using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Patient
    {
        private int patientId;
        private string name="";
        private int age;
        public int NumberOfDays;

        public int ChargePerDay;

        public int PatientId {  get { return patientId; } set { patientId = value; } }
        public int Age { get { return age; } set {
                if (value >= 0 && value <= 120)
                {
                    age = value;
                }
                else
                {
                    Console.WriteLine("Invalid Age");
                }
            } }

        public string Name { get { return name; } set { name = value; } }

        public Patient()
        {
            Console.WriteLine("Parameterless constructor");
        }
        public Patient(int id, string name, int age, int days, int charge)
        {
            PatientId = id;
            Name = name;
            Age = age;
            NumberOfDays = days;
            ChargePerDay = charge;
        }
        public int CalculateBill()
        {
            return NumberOfDays * ChargePerDay;
        }

        // Display patient details
        public void DisplayDetails()
        {
            Console.WriteLine("Patient Details");
            Console.WriteLine($"Patient ID: {PatientId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Number of Days: {NumberOfDays}");
            Console.WriteLine($"Charge Per Day: {ChargePerDay}");
            Console.WriteLine($"Total Bill: {CalculateBill()}");
        }
    }
    public class Inventory
    {
        private int availableQuantity;

        public int ItemId { get; set; }
        public string ItemName { get; set; } = "";

        public int AvailableQuantity
        {
            get { return availableQuantity; }
        }

        // Constructor
        public Inventory(int id, string name, int quantity)
        {
            ItemId = id;
            ItemName = name;

            if (quantity >= 0)
            {
                availableQuantity = quantity;
            }
            else
            {
                Console.WriteLine("Invalid initial quantity");
            }
        }
        public void AddStock(int quantity)
        {
            if (quantity > 0)
            {
                availableQuantity += quantity;
                Console.WriteLine("Stock added successfully");
            }
            else
            {
                Console.WriteLine("Invalid quantity");
            }
        }
        public void RemoveStock(int quantity)
        {
            if (quantity > 0 && quantity <= availableQuantity)
            {
                availableQuantity -= quantity;
                Console.WriteLine("Stock removed successfully");
            }
            else
            {
                Console.WriteLine("Invalid quantity or insufficient stock");
            }
        }
        public void DisplayStock()
        {
            Console.WriteLine("Inventory Details");
            Console.WriteLine($"Item ID: {ItemId}");
            Console.WriteLine($"Item Name: {ItemName}");
            Console.WriteLine($"Available Quantity: {AvailableQuantity}");
        }
    }
    internal class Vehicle
    {
        public string VehicleNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public Vehicle(string number, string brand, string model)
        {
            VehicleNumber = number;
            Brand = brand;
            Model = model;
        }

        public virtual void Start()
        {
            Console.WriteLine("Vehicle started");
        }
    }
    internal class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        public Car(string number, string brand, string model, int doors)
            : base(number, brand, model)
        {
            NumberOfDoors = doors;
        }

        public override void Start()
        {
            Console.WriteLine("Car engine started");
        }
    }
        internal class Bike : Vehicle
        {
            public int EngineCapacity { get; set; }

            public Bike(string number, string brand, string model, int capacity)
                : base(number, brand, model)
            {
                EngineCapacity = capacity;
            }

            public override void Start()
            {
                Console.WriteLine("Bike engine started");
            }
        }
        internal class Bus : Vehicle
        {
        public int SeatingCapacity { get; set; }

        public Bus(string number, string brand, string model, int seats)
            : base(number, brand, model)
        {
            SeatingCapacity = seats;
        }

        public override void Start()
        {
            Console.WriteLine("Bus engine started");
        }
    }

    internal abstract class Shape
    {
        public abstract double CalculateArea();

        public abstract double CalculatePerimeter();
    }

    internal class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        public override double CalculateArea()
        {
            return Length * Width;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Length + Width);
        }
    }
    internal class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return 3.14 * Radius * Radius;
        }

        public override double CalculatePerimeter()
        {
            return 2*3.14*Radius;
        }
    }
    internal class Square : Shape
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }

        public override double CalculateArea()
        {
            return Side * Side;
        }

        public override double CalculatePerimeter()
        {
            return 4 * Side;
        }
    }

    internal interface IFileStorage
    {
        void Save(string fileName);

        void Delete(string fileName);
    }

    internal class LocalFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Local Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Local Storage");
        }
    }
    internal class AzureFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Azure Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Azure Storage");
        }
    }
    internal class AwsFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in AWS Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from AWS Storage");
        }
    }
    internal class FileManager
    {
        public void Upload(IFileStorage storage, string fileName)
        {
            storage.Save(fileName);
        }
        public void Upload(IFileStorage storage, string[] fileNames)
        {
            foreach (string file in fileNames)
            {
                storage.Save(file);
            }
        }
    }
}
