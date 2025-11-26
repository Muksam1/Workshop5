using System;

class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 1200);
        Smartphone smartphone = new Smartphone("Samsung", 800);

        store.AddDevice(laptop);
        store.AddDevice(smartphone);

        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
