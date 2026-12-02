namespace LohnlisteAufgabe;

public class Werkstudent : Stundenkraft
{
    public override string Art
    {
        get
        {
            return $"Werkstudent";
        }
        
    }
    
    //Konstruktor
    public Werkstudent(string name, decimal stundensatz, int stunden) : base(name, stundensatz, stunden)
    {
        if (stunden < 0 || stunden > 80)
        {
            throw new ArgumentException("Werkstudenten arbeiten höchstens 80 Stunde im Monat.");
        }
    }
}