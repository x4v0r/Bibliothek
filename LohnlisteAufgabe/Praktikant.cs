namespace LohnlisteAufgabe;

public class Praktikant : Mitarbeiter
{
    public decimal Pauschale = 600m;
    public override string Art
    {
        get
        {
            return "Praktikum";
        }
        
    }
    public override decimal Monatslohn()
    {
        return Pauschale;
    }
    
    //Konstruktor
    public Praktikant(string name) : base(name)
    {
    }
}
