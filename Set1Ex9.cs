using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write($"Divizorii lui {n} sunt:= 1 ");

        // Căutăm divizorii doar de la 2 până la jumătatea lui n
        for (int d = 2; d <= n / 2; d++)
        {
            if (n % d == 0)
            {
                Console.Write(d + " ");
            }
        }

        // La final îl afișăm și pe n (dacă este diferit de 1, ca să nu îl afișăm de două ori)
        if (n > 1)
        {
            Console.Write(n);
        }
    }
}
