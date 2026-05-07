namespace _246Inter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Light light = new Light("Мои фары");
            Camera camera = new Camera("Камера", "1920*1080");
            Multimedia multimedia = new Multimedia("Манитафон", 50);
            Whatcher whatcher = new Whatcher("Погодный трекер");


            List<IDevice> devices = new List<IDevice>();
            devices.Add(camera);
            devices.Add(multimedia);
            devices.Add(whatcher);
            devices.Add(light);

            List<IConnect> connects = new List<IConnect>();
            connects.Add(camera);
            connects.Add(multimedia);
            connects.Add(whatcher);


            Console.WriteLine("Включаем все....");
            foreach (var d  in devices)
            {
                d.TurnOn();
            }


            Console.WriteLine("Конектить все....");
            foreach (var d in connects)
            {
                if (d.Connect())
                    Console.WriteLine("Устройсво подключено...");
                else
                    Console.WriteLine("Подключиться не удалось...");
            }

            Console.WriteLine("Выключаем все....");
            foreach (var d in devices)
            {
                d.TurnOff();
            }


        }
    }
}
