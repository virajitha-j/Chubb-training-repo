using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class EncapsulationLibrary
    {
        private int availableBooks = 50;

        public int AvailableBooks
        {
            get { return availableBooks;}
        }

        public void AddBooks(int quantity)
        {
            if (quantity > 0)
            {
                availableBooks += quantity;
            }
            
            {
                Console.WriteLine("Invalid quantity\n");
            }

        }

        public void BorrowBooks(int quantity)
        {
            if(quantity>0 && quantity <= availableBooks)
            {
                availableBooks -= quantity;
            }
            else
            {
                Console.WriteLine("Invalid quantity or insufficient books\n");

            }
        }
    }
}
