public class Car : Vehicle
{
    public int Seats { get; set; }  // unique field

    public override void DisplayInfo()
    {
        base.DisplayInfo();  // reuse base class code
        Console.WriteLine($"Seats: {Seats}");
    }
}
