namespace FahrzeugAufgabe;

public class Auto : Fahrzeug
{
    public int AnzahlTueren { get; }
    
    public override void Hupen()
    {
        base.Hupen();
    }

    public override string ToString()
    {
        return $"Ich bin ein Auto der Marke {Marke} mit {AnzahlTueren} Türen und bin {Kilomenter} gefahren";
    }
    
    //Konstruktor
    public Auto(string marke, int anzahlTueren) : base(marke)
    {
        AnzahlTueren = anzahlTueren;
    }
}