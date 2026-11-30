using System;

class Program
{
    static void Main()
    {
        Console.Write("Anul y = ");
        int y = Convert.ToInt32(Console.ReadLine());

        if ((y % 4 == 0 && y % 100 != 0) || (y % 400 == 0))
        {
            Console.WriteLine(y + " este an bisect");
        }
        else
        {
            Console.WriteLine(y + " nu este an bisect");
        }
    }
}
