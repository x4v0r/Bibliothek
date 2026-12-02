namespace LohnlisteAufgabe;

public class Stundenkraft : Mitarbeiter
{
    public decimal Stundensatz { get; }
    public int Stunden { get; }
    public override string Art
    {
        get
        {
            return $"Stunden ({Stunden} h)";
        }
        
    }
    public override decimal Monatslohn()
    {
        return Stundensatz * Stunden; 
    }
    
    //Konstruktor
    public Stundenkraft(string name, decimal stundensatz, int stunden) : base(name)
    {
        if (stunden < 0 || stunden > 174)
        {
            throw new ArgumentException("Gültige Arbeitszeit angeben!");
        }
        Stundensatz = stundensatz;
        Stunden = stunden;
    }
    
}