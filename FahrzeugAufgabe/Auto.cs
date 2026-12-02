namespace FahrzeugAufgabe;

public class Auto : Fahrzeug
{
    public int AnzahlTueren { get; }
    
    public override void Hupen()
    {
        Console.WriteLine("Möp!");
    }

    public override string Farbe
    {
        get => "grün";
    }

    public override string ToString()
    {
        return $"Ich bin ein Auto der Marke {Marke} mit {AnzahlTueren} Türen und bin {Kilomenter} gefahren und habe die Farbe {Farbe}";
    }
    
    //Konstruktor
    public Auto(string marke, int anzahlTueren) : base(marke)
    {
        AnzahlTueren = anzahlTueren;
    }
}