namespace FahrzeugAufgabe;

public class Auto : Fahrzeug
{
    public int AnzahlTueren { get; }
    

    public Auto(string marke, int anzahlTueren) : base(marke)
    {
        AnzahlTueren = anzahlTueren;
    }
    
    public override string Beschreibung()
    {
        return $"Ich bin ein Auto der Marke {Marke} habe {AnzahlTueren} Türen und bin {Kilomenter} gefahren";
    }
    
}