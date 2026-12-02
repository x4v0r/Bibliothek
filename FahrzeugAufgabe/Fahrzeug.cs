namespace FahrzeugAufgabe;

public abstract class Fahrzeug
{
    public string Marke { get; }
    
    public int Kilomenter { get; protected set; } = 0;
    
    public virtual string Farbe { get; set; } = "Silber";
    
    public void Fahre(int km)
    {
        Kilomenter += km;
    }

    public abstract void Hupen();
    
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