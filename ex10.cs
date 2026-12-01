using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = Convert.ToInt32(Console.ReadLine());

        bool estePrim = true;

        if (n < 2)
        {
            estePrim = false;
        }
        else
        {
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    estePrim = false;
                    break;
                }
            }
        }

        if (estePrim)
        {
            Console.WriteLine(n + " este numar prim");
        }
        else
        {
            Console.WriteLine(n + " nu este numar prim");
        }
    }
}
