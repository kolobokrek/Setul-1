using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        // Excepția explicită pentru 1 (și numere mai mici decât 1)
        if (n == 1)
        {
            Console.WriteLine("Numarul 1 NU este prim (este o exceptie: are un singur divizor).");
            return; // Oprim execuția programului aici
        }
        else if (n < 1)
        {
            Console.WriteLine($"Numarul {n} NU este prim (numerele prime sunt naturale, mai mari ca 1).");
            return;
        }

        bool estePrim = true;
        double radical = Math.Sqrt(n);

        // Căutăm divizori de la 2 până la radical din n
        for (int d = 2; d <= radical; d++)
        {
            if (n % d == 0)
            {
                estePrim = false;
                break;
            }
        }

        if (estePrim)
        {
            Console.WriteLine($"Numarul {n} ESTE prim.");
        }
        else
        {
            Console.WriteLine($"Numarul {n} NU este prim.");
        }
    }
}
