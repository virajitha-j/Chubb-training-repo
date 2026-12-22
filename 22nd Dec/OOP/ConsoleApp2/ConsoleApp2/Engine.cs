using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Engine
    {
        public void Start()
        {
            Console.WriteLine("Engine started");
        }
        public void Stop() {
            Console.WriteLine("Engine stopped");
        }
    }
    class Car1
    {
        private Engine engine = new Engine();
        public void StartCar()
        {
            engine.Start();
            Console.WriteLine("car started");
        }
        public void StopCar()
        {
            engine.Stop();
            Console.WriteLine("car stopped");
        }
    }

}
