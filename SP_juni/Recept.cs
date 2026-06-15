using System.Collections.Generic;

public class Recept
{
    public string Naam { get; set; }
    public string Moeilijkheidsgraad { get; set; }
    public int Bereidingstijd { get; set; }
    public List<string> Ingredienten { get; set; }

    public Recept(string naam, string moeilijkheidsgraad, int bereidingstijd, List<string> ingredienten)
    {
        Naam = naam;
        Moeilijkheidsgraad = moeilijkheidsgraad;
        Bereidingstijd = bereidingstijd;
        Ingredienten = ingredienten;
    }

    public void ToonInfo()
    {
        Console.WriteLine($"Recept: {Naam}");
        Console.WriteLine($"Moeilijkheidsgraad: {Moeilijkheidsgraad}");
        Console.WriteLine($"Bereidingstijd: {Bereidingstijd} minuten");
        Console.WriteLine("Ingrediënten:");
        foreach (var ingrediënt in Ingredienten)
        {
            Console.WriteLine($"- {ingrediënt}");
        }
    }
}
