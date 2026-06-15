// Maak een recept aan en toon de gegevens in de console
var mijnRecept = new Recept(
    naam: "Pannenkoeken",
    moeilijkheidsgraad: "Makkelijk",
    ingredienten: new List<string>
    {
        "Bloem",
        "Melk",
        "Eieren",
        "Zout",
        "Boter"
    }
);

mijnRecept.ToonInfo();
