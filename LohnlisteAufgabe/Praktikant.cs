namespace LohnlisteAufgabe;

public class Praktikant : Mitarbeiter
{
    public decimal Gehalt = 600m;
    public override string Art
    {
        get
        {
            return "Praktikum";
        }
        
    }
    public override decimal Monatslohn()
    {
        return Gehalt;
    }
    
    //Konstruktor
    public Praktikant(string name) : base(name)
    {
        if (Gehalt !=600)
        {
            throw new ArgumentException("Gehalt muss 600 sein!");
        }
    }
}
