using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("b = ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("c = ");
        double c = Convert.ToDouble(Console.ReadLine());

        if (a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a)
        {
            Console.WriteLine("Pot fi laturile unui triunghi");
        }
        else
        {
            Console.WriteLine("Nu pot fi laturile unui triunghi");
        }
    }
}
