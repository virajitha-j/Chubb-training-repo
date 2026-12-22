using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; } = " ";
        public void WriteCode()
        {
            Console.WriteLine(
                $"{Name} is writing {ProgrammingLanguage} code."
             );
        }


        public override void Work()
        {
            Console.WriteLine("Developer is Writing code");
        }

    }
    internal class Manager : Employee
    {
        public int TeamSize { get; set; }

        public void ManageTeam()
        {
            Console.WriteLine(
                $"{Name} manages a team of size {TeamSize}. "

             );
        }
        public override void Work()
        {
            Console.WriteLine("Manager is managing the team");
        }

    }
    class Tester : Employee
    {
        public override void Work()
        {
            Console.WriteLine("tester is testing the application");
        }

    }

    internal class Developer2 : Employee3
    {
        public Developer2(string name) : base(name)
        {
            Console.WriteLine("Developer Constructor");
        }
    }
}
