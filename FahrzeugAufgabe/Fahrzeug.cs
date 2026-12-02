using System.Globalization;

namespace FahrzeugAufgabe;

public class Fahrzeug
{
    public string Marke { get; }
    
    public int Kilomenter { get; protected set; } = 0;
    
    public string Farbe { get; set; } = "Silber";
    
    public void Fahre(int km)
    {
        Kilomenter += km;
    }

    public virtual void Hupen()
    {
        Console.WriteLine("Möp!");
    }
    
    public override string ToString()
    {
        return Marke + " " + Kilomenter;
    }
    
    //Konstruktor
    public Fahrzeug(string marke)
    {
        Marke = marke;
    }
}