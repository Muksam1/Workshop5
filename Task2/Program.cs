class Program
{
    static void Main()
    {
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 150;
        car.Seats = 5;

        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 120;
        bike.Type = "Sports";

        // Base class methods reused
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}
