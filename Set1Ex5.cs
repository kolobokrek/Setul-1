using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti pozitia k: ");
        int k = int.Parse(Console.ReadLine() ?? "0");

        // Folosim o copie a lui n pentru a nu pierde valoarea originala
        // Math.Abs asigura functionarea corecta si pentru numere negative
        int backupNR = Math.Abs(n);

        // Eliminam primele k - 1 cifre de la dreapta
        for (int i = 1; i < k; i++)
        {
            backupNR = backupNR / 10;
        }

        // Verificam daca numarul a avut cel putin k cifre
        if (k <= 0 || (backupNR == 0 && !(n == 0 && k == 1)))
        {
            Console.WriteLine($"Numarul {n} nu are {k} cifre.");
        }
        else
        {
            int cifra = backupNR % 10;
            Console.WriteLine($"A {k}-a cifra de la sfarsit este: {cifra}");
        }
    }
}
