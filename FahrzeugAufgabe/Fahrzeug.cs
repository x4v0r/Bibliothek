namespace FahrzeugAufgabe;

public class Fahrzeug
{
    
    public string Marke { get; }
    public int Kilomenter { get; private set; } = 0;


    public virtual string Beschreibung()
    {
        return Marke +  " "  + Kilomenter;
    }
    
    
    //Konstruktor
    public Fahrzeug(string marke)
    {
        Marke = marke;
    }

    public void Fahre(int km)
    {
        Kilomenter += km;
    }
}