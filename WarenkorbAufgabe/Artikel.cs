namespace WarenkorbAufgabe;

public class Artikel
{
    
    public string Name { get; }
    public decimal Preis
    {
        get;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Preis muss positiv sein!");
            }
            field = value;
        }
    }
    
    //Konstruktor
    public Artikel(string name, decimal preis)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name darf nicht leer sein!");
        }
        Preis = preis;
        Name = name;
    }
}