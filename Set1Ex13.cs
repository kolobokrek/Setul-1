using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti primul an : ");
        int Anul1 = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introduceti al doilea an : ");
        int Anul2 = int.Parse(Console.ReadLine() ?? "0");

        // Ne asiguram ca Anul1 este mai mic sau egal cu Anul2
        if (Anul1 > Anul2)
        {
            (Anul1, Anul2) = (Anul2, Anul1); // Interschimbam valorile daca Anul1 este mai mare decat Anul2        
        }

        int NrAnBisect = 0;

        for (int an = Anul1; an <= Anul2; an++)
        {
            if ((an % 4 == 0 && an % 100 != 0) || (an % 400 == 0))
            {
                NrAnBisect++;
            }
        }

        Console.WriteLine($"Intre {Anul1} si {Anul2} sunt {NrAnBisect} ani bisecti.");
    }
}

