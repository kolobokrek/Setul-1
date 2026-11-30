using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = Convert.ToInt32(Console.ReadLine());

        Console.Write("k = ");
        int k = Convert.ToInt32(Console.ReadLine());

        if (k == 0)
        {
            Console.WriteLine("Nu se poate imparti la 0");
        }
        else if (n % k == 0)
        {
            Console.WriteLine(n + " se divide cu " + k);
        }
        else
        {
            Console.WriteLine(n + " nu se divide cu " + k);
        }
    }
}
