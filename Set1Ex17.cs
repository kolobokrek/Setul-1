using System;

class Program
{
    static void Main()
    {
        // Citim cele 5 numere 
        Console.Write("Introduceti a: ");
        int a = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Introduceti b: ");
        int b = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Introduceti c: ");
        int c = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Introduceti d: ");
        int d = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Introduceti e: ");
        int e = int.Parse(Console.ReadLine() ?? "0");
        int aux;

        // Pasul 1: Aducem cel mai mic număr în variabila a
        if (a > b) { aux = a; a = b; b = aux; }
        if (a > c) { aux = a; a = c; c = aux; }
        if (a > d) { aux = a; a = d; d = aux; }
        if (a > e) { aux = a; a = e; e = aux; }

        // Pasul 2: Aducem al doilea cel mai mic număr în variabila b
        if (b > c) { aux = b; b = c; c = aux; }
        if (b > d) { aux = b; b = d; d = aux; }
        if (b > e) { aux = b; b = e; e = aux; }

        // Pasul 3: Aducem al treilea cel mai mic număr în variabila c
        if (c > d) { aux = c; c = d; d = aux; }
        if (c > e) { aux = c; c = e; e = aux; }

        // Pasul 4: Ordonăm ultimele două variabile (d și e)
        if (d > e) { aux = d; d = e; e = aux; }

        // Afișăm numerele în ordine crescătoare
        Console.WriteLine($"{a} {b} {c} {d} {e}");
    }
}
