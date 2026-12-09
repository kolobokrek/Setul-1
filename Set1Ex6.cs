using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti latura a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti latura b: ");
        double b = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti latura c: ");
        double c = double.Parse(Console.ReadLine() ?? "0");

        // Verificam ca toate laturile sa fie strict pozitive si sa suma a doua laturi sa fie mai mare decat a treia latura
        if (a > 0 && b > 0 && c > 0 && (a + b > c) && (a + c > b) && (b + c > a))
        {
            Console.WriteLine("Cele trei numere POT fi lungimile laturilor unui triunghi.");
        }
        else
        {
            Console.WriteLine("Cele trei numere NU pot fi lungimile laturilor unui triunghi.");
        }
    }
}
