using System;

class Program
{
    static void Main(string[] args)
    {
        Vehicle car = new Car();
        Vehicle bike = new Bike();

        Console.WriteLine("=== Car Output ===");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine("\n=== Bike Output ===");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
