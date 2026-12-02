namespace LohnlisteAufgabe;

public class Azubi : Mitarbeiter
{
    public int Lehrjahr { get;}
    public override string Art
    {
        get
        {
            return $"Azubi ({Lehrjahr}. Jahr)";
        }
        
    }
    public override decimal Monatslohn()
    {
        return 950m + (100m * Lehrjahr);
    }
    
    //Konstruktor
    public Azubi(string name, int lehrjahr) : base(name)
    {
        if (lehrjahr < 1 || lehrjahr > 4)
        {
            throw new ArgumentException("Gültiges Lehrjahr eingeben!");
        }
       Lehrjahr = lehrjahr;
    }
}