using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _246Inter
{
    internal class Light : IDevice
    {

        public string Name { get; set; }


        public Light(string Name)
        {
            this.Name = Name;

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
