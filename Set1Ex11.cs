using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        // Tratăm separat cazul în care n este 0
        if (n == 0)
        {
            Console.WriteLine(0);
            return;
        }

        // Dacă numărul este negativ, îl facem pozitiv pentru a-i extrage cifrele corect
        if (n < 0)
        {
            n = -n;
        }

        Console.Write("Cifrele in ordine inversa sunt: ");
        while (n > 0)
        {
            int ultimaCifra = n % 10;
            Console.Write(ultimaCifra + " ");
            n = n / 10;
        }
    }
}
