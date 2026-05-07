using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace _246Inter
{
    internal class Whatcher : IDevice, IConnect
    {
        public string Name { get; set; }

        public Whatcher(string Name)
        {
            this.Name = Name;
          
        }

        public bool Connect()
        {
            Ping ping = new Ping();
            PingReply reply = ping.Send("gismeteo.ru");
            Console.WriteLine($"Подключение погодного трекера");
            if (reply.Status == IPStatus.Success)
            {
                Console.WriteLine($"Подключение к ... {reply.Address}...");
                Console.WriteLine($"Время ответа ... {reply.RoundtripTime} мс...");
                return true;
            }

            return false;
           
        }

        public void TurnOff()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{Name} выключилось...");
            Console.ResetColor();
        }

        public void TurnOn()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{Name} включилось...");
            Console.ResetColor();   
        }
    }
}
