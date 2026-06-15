using System.Collections.Generic;

public class Recept
{
    public string Naam { get; set; }
    public string Moeilijkheidsgraad { get; set; }
    public List<string> Ingredienten { get; set; }

    public Recept(string naam, string moeilijkheidsgraad, List<string> ingredienten)
    {
        Naam = naam;
        Moeilijkheidsgraad = moeilijkheidsgraad;
        Ingredienten = ingredienten;
    }

    public void ToonInfo()
    {
        Console.WriteLine($"Dit recept heet {Naam}.");
        Console.WriteLine($"De moeilijkheidsgraad van dit recept is {Moeilijkheidsgraad}.");
        Console.WriteLine("De ingrediënten voor dit recept zijn:");
        foreach (var ingrediënt in Ingredienten)
        {
            Console.WriteLine($"- {ingrediënt}");
        }
    }
}
