// See https://aka.ms/new-console-template for more information
using System;

class Quadrato
{
    public float lato;

    public float Superficie()
    {
        return lato * lato;
    }
}

class Program
{
    static void Main()
    {
        Quadrato l = new Quadrato();
        float valore;
        while (!float.TryParse(Console.ReadLine(), out valore))
        {
            Console.WriteLine("Errore");
        }

        l.lato = valore;
        float superficie = l.Superficie();
        Console.WriteLine($"{superficie}");


    }
}