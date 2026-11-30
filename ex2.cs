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

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    Console.WriteLine("O infinitate de solutii");
                }
                else
                {
                    Console.WriteLine("Nu sunt solutii");
                }
            }
            else
            {
                double x = -c / b;
                Console.WriteLine("Ecuatie de gradul 1, x = " + x);
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                Console.WriteLine("Nu exista solutii");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine("x1 = x2 = " + x);
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine("x1 = " + x1);
                Console.WriteLine("x2 = " + x2);
            }
        }
    }
}
