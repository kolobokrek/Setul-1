using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        // Numerele negative nu sunt palindrom
        if (n < 0)
        {
            Console.WriteLine($"Numarul {n} NU este palindrom.");
            return;
        }

        // 1. Calculam puterea lui 10 necesara pentru a extrage prima cifra

        int putere = 1;
        while (n / putere >= 10)
        {
            putere *= 10;
        }

        bool estePalindrom = true;
        int BackupNR = n;

        // 2. Comparam cifrele dinspre margini spre mijloc
        while (BackupNR > 0)
        {
            int primaCifra = BackupNR / putere;
            int ultimaCifra = BackupNR % 10;

            if (primaCifra != ultimaCifra)
            {
                estePalindrom = false;
                break; // Am gasit cifre diferite, oprim verificarea
            }

            // Eliminam prima cifra (cu % putere) si ultima cifra (cu / 10)
            BackupNR = (BackupNR % putere) / 10;

            // Deoarece am eliminat 2 cifre, reducem puterea lui 10 de 100 de ori
            putere /= 100;
        }

        if (estePalindrom)
        {
            Console.WriteLine($"Numarul {n} ESTE palindrom.");
        }
        else
        {
            Console.WriteLine($"Numarul {n} NU este palindrom.");
        }
    }
}
