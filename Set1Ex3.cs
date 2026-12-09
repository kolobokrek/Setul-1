using System;

class Program
{
    static void Main()
    {
        // Citirea datelor de intrare de la tastatură
        Console.Write("Introduceti n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti k: ");
        int k = int.Parse(Console.ReadLine() ?? "0");

        // Verificăm mai întâi dacă k este 0 (împărțirea la 0 nu are sens)
        if (k == 0)
        {
            Console.WriteLine("UN NUMAR NU SE DIVIDE CU 0.");
        }
        else if (n % k == 0)
        {
            Console.WriteLine($"{n} se divide cu {k}.");
        }
        else
        {
            Console.WriteLine($"{n} NU se divide cu {k}.");
        }
    }
}
