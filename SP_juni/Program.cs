// Maak een recept aan en toon de gegevens in de console
var mijnRecept = new Recept(
    naam: "Pannenkoeken",
    moeilijkheidsgraad: "Makkelijk",
    bereidingstijd: 20,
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
