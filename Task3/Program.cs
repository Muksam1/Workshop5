using System;

class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        p.Print("Hello World");
        p.Print(100);
        p.Print("Repeated Message", 3);

        Console.WriteLine("-------------------------------");

        Teacher t1 = new NepaliTeacher();
        Teacher t2 = new EnglishTeacher();

        Console.WriteLine("Nepali Teacher Output:");
        t1.Teaching();
        t1.SalaryInfo();

        Console.WriteLine("\nEnglish Teacher Output:");
        t2.Teaching();
        t2.SalaryInfo();
    }
}
