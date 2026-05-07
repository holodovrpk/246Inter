using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace _246Inter
{
    internal class Multimedia : IDevice, IConnect
    {
        public string Name { get; set; }
        public int Volume { get; set; }


        public Multimedia(string Name, int Volume)
        {
            this.Name = Name;
            this.Volume = Volume;
        }


        public bool Connect()
        {
            Ping ping = new Ping();
            PingReply reply = ping.Send("music.yandex.ru");
            Console.WriteLine($"Подключение мультимедийного устройства");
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
