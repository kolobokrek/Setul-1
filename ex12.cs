using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = Convert.ToInt32(Console.ReadLine());

        Console.Write("a = ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.Write("b = ");
        int b = Convert.ToInt32(Console.ReadLine());

        int contor = 0;
        for (int i = a; i <= b; i++)
        {
            if (i % n == 0)
            {
                contor++;
            }
        }

        Console.WriteLine("Numere divizibile cu " + n + ": " + contor);
    }
}
