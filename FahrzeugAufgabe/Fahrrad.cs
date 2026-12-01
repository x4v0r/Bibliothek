namespace FahrzeugAufgabe;

public class Fahrrad : Fahrzeug
{
    public int RadGroesse { get; }
    

    public void Klingeln()
    {
        Console.WriteLine("Klingeling");
    }
    
    public override string Beschreibung()
    {
        return $"Ich bin ein Fahrrad der Marke {Marke} mit {RadGroesse} Zoll Felgen und bin {Kilomenter} gefahren";
    }
    
    //Konstruktor
    public Fahrrad(string marke, int radGroesse) : base(marke)
    {
        RadGroesse = radGroesse;
    }
}