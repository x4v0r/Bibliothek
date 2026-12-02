namespace LohnlisteAufgabe;

public class Angestellter : Mitarbeiter
{
    public decimal Gehalt { get;}
    public override string Art
    {
        get
        {
            return "Angestellt";
        }
        
    }
    public override decimal Monatslohn()
    {
        return Gehalt;
    }
    
    //Konstruktor
    public Angestellter(string name, decimal gehalt) : base(name)
    {
        if (gehalt <= 0)
        {
            throw new ArgumentException("Gehalt muss größer 0 sein!");
        }
        Gehalt = gehalt;
    }
}