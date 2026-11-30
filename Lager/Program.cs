using System.ComponentModel;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Lager Lager1 = new Lager();
        Lager1.Anlegen(new Artikel("Wasser", 5.0m,12));
        foreach (var artikel in Lager1.ArtikelListe)
        {
            Console.WriteLine($"Name:{Artikel.Name} Preis:{artikel1.Preis}€ Bestand:{artikel1.Bestand}");
        }
        
        Lager1.Verkaufen("Wasser", 5);
        
        foreach (var artikel in Lager1.ArtikelListe)
        {
            Console.WriteLine($"Name:{artikel1.Name} Preis:{artikel1.Preis}€ Bestand:{artikel1.Bestand}");
        }
        Console.WriteLine($"{Lager1.GesamtWert}€");
    }
}