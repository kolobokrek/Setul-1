using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti c: ");
        int c = int.Parse(Console.ReadLine() ?? "0");

        int aux;

        // 1. Ne asiguram ca a <= b
        if (a > b)
        {
            aux = a;
            a = b;
            b = aux;
        }

        // 2. Ne asiguram ca a <= c (astfel a devine cel mai mic dintre toate trei)
        if (a > c)
        {
            aux = a;
            a = c;
            c = aux;
        }

        // 3. Ordonam ultimele doua numere (b si c)
        if (b > c)
        {
            aux = b;
            b = c;
            c = aux;
        }

        Console.WriteLine($"Numerele in ordine crescatoare: {a} {b} {c}");
    }
}
