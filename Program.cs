using System;
using System.Collections.Generic;

class Program
{
    static List<Recept> recepten = new List<Recept>
    {
        new Recept(
            "Spaghetti Bolognese",
            "Een klassieke pasta met gehakt, tomatensaus en Italiaanse kruiden.",
            new List<string>
            {
                "100 g spaghetti",
                "100 g rundergehakt",
                "150 g tomatenblokjes",
                "1/2 ui",
                "1 teen knoflook",
                "1 eetlepel olijfolie",
                "1/2 theelepel Italiaanse kruiden",
                "Peper en zout"
            },
            new List<string>
            {
                "Snipper de ui en hak de knoflook fijn.",
                "Verhit de olijfolie in een pan en bak de ui en knoflook.",
                "Voeg het gehakt toe en bak dit rul.",
                "Voeg de tomatenblokjes en Italiaanse kruiden toe.",
                "Laat de saus ongeveer 15 minuten zachtjes koken.",
                "Kook ondertussen de spaghetti volgens de verpakking.",
                "Giet de spaghetti af en serveer met de Bolognesesaus."
            }
        ),

        new Recept(
            "Pannenkoeken",
            "Luchtige pannenkoeken die eenvoudig te bereiden zijn.",
            new List<string>
            {
                "100 g bloem",
                "1 ei",
                "250 ml melk",
                "Snufje zout",
                "1/2 eetlepel boter",
                "1 eetlepel stroop"
            },
            new List<string>
            {
                "Doe de bloem en het zout in een kom.",
                "Voeg het ei en een deel van de melk toe.",
                "Klop het beslag glad en voeg de rest van de melk toe.",
                "Verhit een beetje boter in een koekenpan.",
                "Giet een dun laagje beslag in de pan.",
                "Bak de pannenkoek aan beide kanten goudbruin.",
                "Serveer de pannenkoek met stroop."
            }
        ),

        new Recept(
            "Kip Curry",
            "Een romige curry met kip, groenten en milde kerriekruiden.",
            new List<string>
            {
                "150 g kipfilet",
                "75 g rijst",
                "1/2 paprika",
                "1/2 ui",
                "100 ml kokosmelk",
                "1 eetlepel kerriepoeder",
                "1 eetlepel olijfolie",
                "Peper en zout"
            },
            new List<string>
            {
                "Snijd de kipfilet en paprika in kleine stukjes.",
                "Snipper de ui.",
                "Verhit de olijfolie in een pan.",
                "Bak de kip rondom gaar.",
                "Voeg de ui en paprika toe en bak enkele minuten.",
                "Voeg het kerriepoeder en de kokosmelk toe.",
                "Laat de curry ongeveer 10 minuten zachtjes koken.",
                "Kook ondertussen de rijst volgens de verpakking.",
                "Serveer de curry met de rijst."
            }
        )
    };

    static void Main()
    {
        bool actief = true;

        while (actief)
        {
            Console.Clear();
            Console.WriteLine("RECEPTEN BOEK");

            Console.WriteLine();
            Console.WriteLine("1. Alle recepten bekijken");
            Console.WriteLine("2. Recept zoeken");
            Console.WriteLine("3. Afsluiten");

            Console.WriteLine();
            Console.Write("Maak een keuze: ");

            string keuze = Console.ReadLine();

            switch (keuze)
            {
                case "1":
                    ToonAlleRecepten();
                    break;

                case "2":
                    ZoekRecept();
                    break;

                case "3":
                    actief = false;
                    Console.WriteLine();
                    Console.WriteLine("Bedankt en tot ziens!");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Ongeldige keuze.");
                    Pauzeer();
                    break;
            }
        }
    }

    static void ToonAlleRecepten()
    {
        Console.Clear();

        Console.WriteLine("ALLE RECEPTEN");

        Console.WriteLine();

        for (int i = 0; i < recepten.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {recepten[i].Naam}");
        }

        Console.WriteLine();
        Console.Write("Kies een receptnummer: ");

        string invoer = Console.ReadLine();

        if (int.TryParse(invoer, out int nummer))
        {
            if (nummer >= 1 && nummer <= recepten.Count)
            {
                recepten[nummer - 1].ToonRecept();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Dit receptnummer bestaat niet.");
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Voer een geldig nummer in.");
        }

        Pauzeer();
    }

    static void ZoekRecept()
    {
        Console.Clear();

        Console.WriteLine("RECEPT ZOEKEN");

        Console.WriteLine();
        Console.Write("Zoek op receptnaam of ingrediënt: ");

        string zoekterm = Console.ReadLine();

        bool gevonden = false;

        foreach (Recept recept in recepten)
        {
            // Zoeken in de naam
            bool naamGevonden = recept.Naam.Contains(
                zoekterm,
                StringComparison.OrdinalIgnoreCase
            );

            // Zoeken in de ingrediënten
            bool ingredientGevonden = false;

            foreach (string ingredient in recept.Ingredienten)
            {
                if (ingredient.Contains(
                    zoekterm,
                    StringComparison.OrdinalIgnoreCase))
                {
                    ingredientGevonden = true;
                    break;
                }
            }

            // Recept tonen als naam OF ingrediënt overeenkomt
            if (naamGevonden || ingredientGevonden)
            {
                recept.ToonRecept();
                gevonden = true;
            }
        }

        // REQ-07
        if (!gevonden)
        {
            Console.WriteLine();
            Console.WriteLine($"Geen recept gevonden voor '{zoekterm}'.");
        }

        Pauzeer();
    }

    static void Pauzeer()
    {
        Console.WriteLine();
        Console.WriteLine("Druk op Enter om verder te gaan...");
        Console.ReadLine();
    }
}