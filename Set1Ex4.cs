using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti anul y: ");
        int y = int.Parse(Console.ReadLine() ?? "0");

        // Conditia pentru an bisect :este divizibil cu 4,
        //  cu excepția anilor seculari (divizibili cu 100), care sunt bisecți doar dacă se divid și cu 400
        if ((y % 4 == 0 && y % 100 != 0) || (y % 400 == 0))
        {
            Console.WriteLine($"Anul {y} este an bisect.");
        }
        else
        {
            Console.WriteLine($"Anul {y} NU este an bisect.");
        }
    }
}
