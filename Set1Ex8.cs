using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Introduceti b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        // Inversare fără variabilă suplimentară
        a = a + b;
        b = a - b;
        a = a - b;

        Console.WriteLine($"Dupa inversare: a = {a}, b = {b}");
    }
}
