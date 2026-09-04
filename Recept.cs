using System;
using System.Collections.Generic;

public class Recept
{
    public string Naam { get; set; }
    public string Omschrijving { get; set; }
    public List<string> Ingredienten { get; set; }
    public List<string> Bereidingsstappen { get; set; }

    public Recept(
        string naam,
        string omschrijving,
        List<string> ingredienten,
        List<string> bereidingsstappen)
    {
        Naam = naam;
        Omschrijving = omschrijving;
        Ingredienten = ingredienten;
        Bereidingsstappen = bereidingsstappen;
    }

    public void ToonRecept()
    {
        Console.WriteLine();
        Console.WriteLine(Naam);

        Console.WriteLine();
        Console.WriteLine("Omschrijving:");
        Console.WriteLine(Omschrijving);

        Console.WriteLine();
        Console.WriteLine("Ingrediënten (1 persoon):");

        foreach (string ingredient in Ingredienten)
        {
            Console.WriteLine("- " + ingredient);
        }

        Console.WriteLine();
        Console.WriteLine("Bereidingsstappen:");

        for (int i = 0; i < Bereidingsstappen.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Bereidingsstappen[i]}");
        }

        Console.WriteLine();
    }
}