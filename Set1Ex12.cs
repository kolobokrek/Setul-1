using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");

        if (n == 0)
        {
            Console.WriteLine("Nu se poate verifica divizibilitatea cu 0.");
            return;
        }

        // Ne asigurăm că a este capătul din stânga al intervalului si daca nu, le inversăm
        if (a > b)
        {
            (a, b) = (b, a);
        }

        int contor = 0;
        for (int i = a; i <= b; i++)
        {
            if (i % n == 0)
            {
                contor++;
            }
        }

        Console.WriteLine($"In intervalul [{a}, {b}] sunt {contor} numere divizibile cu {n}.");
    }
}
