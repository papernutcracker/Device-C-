using System;

class Program
{
   static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== Interactive Device Controller ===");
            Console.WriteLine("1. Kettle");
            Console.WriteLine("2. Microwave");
            Console.WriteLine("3. Car");
            Console.WriteLine("4. Steamboat");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect a device to test: ");

            string choice = Console.ReadLine();
            Device selectedDevice = null;

            switch (choice)
            {
                case "1":
                    selectedDevice = new Kettle("Tefal Whistle", "Rapid boil, 1.5L");
                    break;
                case "2":
                    selectedDevice = new Microwave("Panasonic Inverter", "1000W, Turbo Defrost");
                    break;
                case "3":
                    selectedDevice = new Car("Ford Mustang", "V8 Engine, 450hp");
                    break;
                case "4":
                    selectedDevice = new Steamboat("Mississippi Queen", "Paddle wheeler, Wood-fired");
                    break;
                case "0":
                    running = false;
                    continue;
                default:
                    Console.WriteLine("\nInvalid input! Press any key to try again...");
                    Console.ReadKey();
                    continue;
            }

            if (selectedDevice != null)
            {
                Console.WriteLine("\n--- Result ---");
                selectedDevice.Show();
                selectedDevice.Desc();
                selectedDevice.Sound();

                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("Program closed. Goodbye!");
    }
}
abstract class Device
{
    public string Name { get; set; }
    public string Characteristics { get; set; }
    protected Device(string name, string characteristics)
    {
        Name = name;
        Characteristics = characteristics;
    }

    public void Show() => Console.WriteLine($"Device Name: {Name}");
    public void Desc() => Console.WriteLine($"Description: {Characteristics}");
    public abstract void Sound();
}
class Kettle : Device
{
    public Kettle(string name, string charact) : base(name, charact) { }
    public override void Sound() => Console.WriteLine("Sound: *Whistles loudly* SHHHH-IIIIII!");
}

class Microwave : Device
{
    public Microwave(string name, string charact) : base(name, charact) { }
    public override void Sound() => Console.WriteLine("Sound: *Buzzing* ... BEEP-BEEP!");
}

class Car : Device
{
    public Car(string name, string charact) : base(name, charact) { }
    public override void Sound() => Console.WriteLine("Sound: *Engine roars* VROOOOM!");
}
class Steamboat : Device
{
    public Steamboat(string name, string charact) : base(name, charact) { }
    public override void Sound() => Console.WriteLine("Sound: *Deep horn* BOOOO-UMMM!");
}
