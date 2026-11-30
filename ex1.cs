using System;

class Program
{
    static void Main()
    {
        Console.Write("scrie numarul  a: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("scrie numarul  b: ");
        double b = Convert.ToDouble(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
            {
                Console.WriteLine("nu folosi 0 :)");
            }
            else
            {
                Console.WriteLine("Nu sunt solutii");
            }
        }
        else
        {
            double x = -b / a;
            Console.WriteLine("x = " + x);
        }
    }
}
