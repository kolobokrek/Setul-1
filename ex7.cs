using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.Write("b = ");
        int b = Convert.ToInt32(Console.ReadLine());

        int aux = a;
        a = b;
        b = aux;

        Console.WriteLine("Dupa inversare: a = " + a + ", b = " + b);
    }
}
