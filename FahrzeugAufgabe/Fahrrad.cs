namespace FahrzeugAufgabe;

public class Fahrrad : Fahrzeug
{
    public int RadGroesse { get; }

    public override void Hupen()
    {
        Console.WriteLine("Klingelingeling!");
    }

    public void KilometerReset()
    {
        Kilomenter = 0;
    }

    public void FahrradUmlackieren(string neueFarbe)
    {
        Farbe = neueFarbe;
    }
    
    public override string ToString()
    {
        return $"Ich bin ein Fahrrad der Marke {Marke} mit {RadGroesse} Zoll Felgen und bin {Kilomenter} gefahren und habe die Farbe {Farbe}";
    }
    
    //Konstruktor
    public Fahrrad(string marke, int radGroesse) : base(marke)
    {
        RadGroesse = radGroesse;
    }
}