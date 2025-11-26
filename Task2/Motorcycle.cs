public class Motorcycle : Vehicle
{
    public string Type { get; set; }  // unique field, ex: "Sports / Cruiser"

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Type: {Type}");
    }
}
