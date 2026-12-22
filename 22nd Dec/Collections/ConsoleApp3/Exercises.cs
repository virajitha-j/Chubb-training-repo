using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Exercises
    {
        public void StudentNames()
        {
            List<string> students = new List<string>()
            {
                "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
            };

            // 1. Add two students
            students.Add("Prabhs");
            students.Add("Deepika");

            // 2. Insert at index 2
            students.Insert(2, "Varun");

            // 3. Remove Arjun
            students.Remove("Arjun");

            // 4. Replace Priya with Anjali
            int index = students.IndexOf("Priya");

            if (index != -1)
            {
                students[index] = "Anjali";
            }

            // 5. Check Sneha
            Console.WriteLine("Does Sneha existt?"+students.Contains("Sneha"));

            // 6. Sort alphabetically
            students.Sort();

            // 7. Display students
            Console.WriteLine("Student Names:");

            foreach (string name in students)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("Total Students:" + students.Count);
        }
    }

}
