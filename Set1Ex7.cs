using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        // Metoda clasică cu variabilă auxiliară
        int aux = a;
        a = b;
        b = aux;

        Console.WriteLine($"Dupa inversare: a = {a}, b = {b}");
    }
}
