namespace FahrzeugAufgabe;

public class Cabrio : Auto
{
    public bool VerdeckOffen { get; private set; }
    
    public void VerdeckOeffnen()
    {
        VerdeckOffen = true;
    }
    
    public void VerdeckSchliessen()
    {
        VerdeckOffen = false;
    }
    
    public override void Hupen()
    {
        base.Hupen();
    }
    
    public override string ToString()
    {
        return $"Ich bin ein Auto der Marke {Marke} mit {AnzahlTueren} Türen und bin {Kilomenter} gefahren. Verdeck offen? {VerdeckOffen}";
    }
    
    //Konstruktor
    public Cabrio(string marke, int anzahlTueren, bool verdeckOffen = false) : base(marke, anzahlTueren)
    {
        VerdeckOffen = verdeckOffen;
    }
}