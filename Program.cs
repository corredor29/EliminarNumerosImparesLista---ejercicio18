using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> Numeros = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Ingrese el número " + (i + 1) + ": ");
            int Numero = int.Parse(Console.ReadLine()??"");
            Numeros.Add(Numero);
        }

        List<int> Pares = new List<int>();

        foreach (int Numero in Numeros)
        {
            if (Numero % 2 == 0)
            {
                Pares.Add(Numero);
            }
        }

        Console.WriteLine("\nNúmeros pares:");
        foreach (int Numero in Pares)
        {
            Console.WriteLine(Numero);
        }
    }
}