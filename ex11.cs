using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n == 0)
        {
            Console.WriteLine(0);
            return;
        }

        if (n < 0)
        {
            Console.Write("-");
            n = -n;
        }

        while (n > 0)
        {
            Console.Write(n % 10);
            n = n / 10;
        }
        Console.WriteLine();
    }
}
