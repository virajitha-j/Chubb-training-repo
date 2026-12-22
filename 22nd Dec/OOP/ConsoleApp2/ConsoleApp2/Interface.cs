using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Interface
    { }
    interface INotification
    {
        void Send(string message); // gmaps(lat,long)
    }

    class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }

    class WhatsAppNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"WhatsApp sent: {message}");
        }
    }
}
